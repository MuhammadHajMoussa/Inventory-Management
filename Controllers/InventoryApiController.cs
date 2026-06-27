using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using invomanApp.Data;
using invomanApp.Models;

namespace invomanApp.Controllers
{
    /// <summary>
    /// API Controller للوصول إلى بيانات نظام إدارة المخزون
    /// يوفر endpoints لاستخراج البيانات بصيغة JSON
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InventoryApiController : ControllerBase
    {
        private readonly InventoryDbContext _context;

        public InventoryApiController(InventoryDbContext context)
        {
            _context = context;
        }

        #region Products Endpoints

        /// <summary>
        /// الحصول على قائمة جميع المنتجات
        /// </summary>
        [HttpGet("products")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.Supplier)
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = p.Quantity,
                    SupplierId = p.SupplierId,
                    SupplierName = p.Supplier.Name
                })
                .ToListAsync();

            return Ok(products);
        }

        /// <summary>
        /// الحصول على تفاصيل منتج معين بواسطة ID
        /// </summary>
        [HttpGet("products/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound(new { message = $"المنتج برقم {id} غير موجود" });

            return Ok(new ProductDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                SupplierId = product.SupplierId,
                SupplierName = product.Supplier.Name
            });
        }

        /// <summary>
        /// إضافة منتج جديد (Admin و Manager فقط)
        /// </summary>
        [HttpPost("products")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // تحقق من وجود المورد
            var supplier = await _context.Suppliers.FindAsync(dto.SupplierId);
            if (supplier == null)
                return BadRequest(new { message = $"المورد برقم {dto.SupplierId} غير موجود" });

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Quantity = dto.Quantity,
                SupplierId = dto.SupplierId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var productDto = new ProductDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                SupplierId = product.SupplierId,
                SupplierName = supplier.Name
            };

            return CreatedAtAction(nameof(GetProductById), new { id = product.ProductId }, productDto);
        }

        /// <summary>
        /// تحديث منتج (Admin و Manager فقط)
        /// </summary>
        [HttpPut("products/{id}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ProductDto>> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var product = await _context.Products
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound(new { message = $"المنتج برقم {id} غير موجود" });

            product.Name = dto.Name ?? product.Name;
            product.Price = dto.Price ?? product.Price;
            product.Quantity = dto.Quantity ?? product.Quantity;

            if (dto.SupplierId.HasValue && dto.SupplierId != product.SupplierId)
            {
                var newSupplier = await _context.Suppliers.FindAsync(dto.SupplierId);
                if (newSupplier == null)
                    return BadRequest(new { message = $"المورد برقم {dto.SupplierId} غير موجود" });
                product.SupplierId = dto.SupplierId.Value;
            }

            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            return Ok(new ProductDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                SupplierId = product.SupplierId,
                SupplierName = product.Supplier.Name
            });
        }

        /// <summary>
        /// حذف منتج (Admin و Manager فقط)
        /// </summary>
        [HttpDelete("products/{id}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { message = $"المنتج برقم {id} غير موجود" });

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        #endregion

        #region Suppliers Endpoints

        /// <summary>
        /// الحصول على قائمة جميع الموردين
        /// </summary>
        [HttpGet("suppliers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<SupplierDto>>> GetSuppliers()
        {
            var suppliers = await _context.Suppliers
                .Select(s => new SupplierDto
                {
                    SupplierId = s.SupplierId,
                    Name = s.Name,
                    Phone = s.Phone,
                    Address = s.Address,
                    ProductCount = s.Products.Count
                })
                .ToListAsync();

            return Ok(suppliers);
        }

        /// <summary>
        /// الحصول على تفاصيل مورد معين
        /// </summary>
        [HttpGet("suppliers/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SupplierDetailsDto>> GetSupplierById(int id)
        {
            var supplier = await _context.Suppliers
                .Include(s => s.Products)
                .FirstOrDefaultAsync(s => s.SupplierId == id);

            if (supplier == null)
                return NotFound(new { message = $"المورد برقم {id} غير موجود" });

            return Ok(new SupplierDetailsDto
            {
                SupplierId = supplier.SupplierId,
                Name = supplier.Name,
                Phone = supplier.Phone,
                Address = supplier.Address,
                Products = supplier.Products.Select(p => new ProductDetailDto { ProductId = p.ProductId, Name = p.Name, Price = p.Price, Quantity = p.Quantity }).ToList()
            });
        }

        /// <summary>
        /// إضافة مورد جديد (Admin و Manager فقط)
        /// </summary>
        [HttpPost("suppliers")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SupplierDto>> CreateSupplier([FromBody] CreateSupplierDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var supplier = new Supplier
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Address = dto.Address ?? ""
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSupplierById), new { id = supplier.SupplierId }, new SupplierDto
            {
                SupplierId = supplier.SupplierId,
                Name = supplier.Name,
                Phone = supplier.Phone,
                Address = supplier.Address,
                ProductCount = 0
            });
        }

        #endregion

        #region Stock Transactions Endpoints

        /// <summary>
        /// الحصول على قائمة حركات المخزون
        /// </summary>
        [HttpGet("transactions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<TransactionDto>>> GetTransactions([FromQuery] int? productId = null, [FromQuery] string? type = null)
        {
            var query = _context.StockTransactions
                .Include(st => st.Product)
                .AsQueryable();

            if (productId.HasValue)
                query = query.Where(st => st.ProductId == productId);

            if (!string.IsNullOrEmpty(type))
                query = query.Where(st => st.TransactionType.ToLower() == type.ToLower());

            var transactions = await query
                .OrderByDescending(st => st.TransactionDate)
                .Select(st => new TransactionDto
                {
                    TransactionId = st.TransactionId,
                    ProductId = st.ProductId,
                    ProductName = st.Product.Name,
                    TransactionType = st.TransactionType,
                    Quantity = st.Quantity,
                    TransactionDate = st.TransactionDate,
                    Notes = st.Notes
                })
                .ToListAsync();

            return Ok(transactions);
        }

        /// <summary>
        /// تسجيل حركة مخزون جديدة (Admin, Manager, Staff فقط)
        /// </summary>
        [HttpPost("transactions")]
        [Authorize(Roles = "Admin,Manager,Staff")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<TransactionDto>> CreateTransaction([FromBody] CreateTransactionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
                return BadRequest(new { message = $"المنتج برقم {dto.ProductId} غير موجود" });

            // التحقق من كفاية المخزون للسحب
            if (dto.TransactionType.ToLower() == "out" && product.Quantity < dto.Quantity)
                return BadRequest(new { message = $"المخزون غير كافي. المتوفر: {product.Quantity}، المطلوب: {dto.Quantity}" });

            var transaction = new StockTransaction
            {
                ProductId = dto.ProductId,
                TransactionType = dto.TransactionType,
                Quantity = dto.Quantity,
                TransactionDate = DateTime.Now,
                Notes = dto.Notes ?? ""
            };

            // تحديث كمية المنتج
            if (dto.TransactionType.ToLower() == "in")
                product.Quantity += dto.Quantity;
            else if (dto.TransactionType.ToLower() == "out")
                product.Quantity -= dto.Quantity;

            _context.StockTransactions.Add(transaction);
            _context.Products.Update(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTransactions), new TransactionDto
            {
                TransactionId = transaction.TransactionId,
                ProductId = transaction.ProductId,
                ProductName = product.Name,
                TransactionType = transaction.TransactionType,
                Quantity = transaction.Quantity,
                TransactionDate = transaction.TransactionDate,
                Notes = transaction.Notes
            });
        }

        #endregion

        #region Statistics Endpoints

        /// <summary>
        /// إحصائيات عامة عن المخزون
        /// </summary>
        [HttpGet("stats")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<InventoryStatsDto>> GetStatistics()
        {
            var totalProducts = await _context.Products.CountAsync();
            var totalSuppliers = await _context.Suppliers.CountAsync();
            var totalTransactions = await _context.StockTransactions.CountAsync();
            var totalInventoryValue = await _context.Products.SumAsync(p => p.Price * p.Quantity);

            return Ok(new InventoryStatsDto
            {
                TotalProducts = totalProducts,
                TotalSuppliers = totalSuppliers,
                TotalTransactions = totalTransactions,
                TotalInventoryValue = totalInventoryValue,
                GeneratedAt = DateTime.Now
            });
        }

        /// <summary>
        /// المنتجات بأقل مخزون
        /// </summary>
        [HttpGet("stats/low-stock")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<LowStockDto>>> GetLowStockProducts([FromQuery] int threshold = 10)
        {
            var products = await _context.Products
                .Where(p => p.Quantity <= threshold)
                .Select(p => new LowStockDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    CurrentQuantity = p.Quantity,
                    Price = p.Price,
                    Threshold = threshold
                })
                .ToListAsync();

            return Ok(products);
        }

        #endregion
    }

    #region DTOs

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
    }

    public class CreateProductDto
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int SupplierId { get; set; }
    }

    public class UpdateProductDto
    {
        public string? Name { get; set; }
        public decimal? Price { get; set; }
        public int? Quantity { get; set; }
        public int? SupplierId { get; set; }
    }

    public class SupplierDto
    {
        public int SupplierId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }

    public class SupplierDetailsDto
    {
        public int SupplierId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public List<ProductDetailDto> Products { get; set; } = new();
    }

    public class ProductDetailDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateSupplierDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
    }

    public class TransactionDto
    {
        public int TransactionId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string TransactionType { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime TransactionDate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    public class CreateTransactionDto
    {
        public int ProductId { get; set; }
        public string TransactionType { get; set; } = string.Empty; // "In" or "Out"
        public int Quantity { get; set; }
        public string? Notes { get; set; }
    }

    public class InventoryStatsDto
    {
        public int TotalProducts { get; set; }
        public int TotalSuppliers { get; set; }
        public int TotalTransactions { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public DateTime GeneratedAt { get; set; }
    }

    public class LowStockDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CurrentQuantity { get; set; }
        public decimal Price { get; set; }
        public int Threshold { get; set; }
    }

    #endregion
}
