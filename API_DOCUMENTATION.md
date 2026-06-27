# Inventory Management API - دليل الاستخدام

## نظرة عامة
API RESTful لنظام إدارة المخزون يسمح بالوصول إلى جميع بيانات النظام (المنتجات، الموردين، حركات المخزون) بصيغة JSON.

## معلومات الوصول
- **Base URL**: `https://localhost:59026/api/`
- **Authentication**: جميع الطلبات تحتاج مصادقة (تسجيل دخول أولاً)
- **Content-Type**: `application/json`

## المتطلبات
- تسجيل دخول صحيح والحصول على جلسة محققة
- دور مناسب للعملية المطلوبة

## Swagger/OpenAPI Documentation
- في بيئة Development: اتجه إلى `https://localhost:59026/swagger/`
- ستجد جميع الـ endpoints موثقة مع أمثلة وتفاصيل الطلب/الرد

---

## Products Endpoints

### 1. الحصول على قائمة المنتجات
```http
GET /api/inventoryapi/products
```

**الصلاحيات المطلوبة**: Authenticated (جميع الأدوار)

**مثال الرد**:
```json
[
  {
    "productId": 1,
    "name": "AA Battery",
    "price": 0.50,
    "quantity": 250,
    "supplierId": 1,
    "supplierName": "Al-Khaleej Supplies"
  },
  {
    "productId": 2,
    "name": "HDMI Cable 2m",
    "price": 5.99,
    "quantity": 120,
    "supplierId": 2,
    "supplierName": "Cairo Traders"
  }
]
```

---

### 2. الحصول على منتج معين
```http
GET /api/inventoryapi/products/{id}
```

**المتغيرات**:
- `id` (int): رقم المنتج

**مثال**:
```http
GET /api/inventoryapi/products/1
```

**مثال الرد**:
```json
{
  "productId": 1,
  "name": "AA Battery",
  "price": 0.50,
  "quantity": 250,
  "supplierId": 1,
  "supplierName": "Al-Khaleej Supplies"
}
```

---

### 3. إضافة منتج جديد
```http
POST /api/inventoryapi/products
```

**الصلاحيات المطلوبة**: Admin, Manager

**متن الطلب**:
```json
{
  "name": "USB-C Cable",
  "price": 2.50,
  "quantity": 100,
  "supplierId": 1
}
```

**مثال الرد** (201 Created):
```json
{
  "productId": 10,
  "name": "USB-C Cable",
  "price": 2.50,
  "quantity": 100,
  "supplierId": 1,
  "supplierName": "Al-Khaleej Supplies"
}
```

---

### 4. تحديث منتج
```http
PUT /api/inventoryapi/products/{id}
```

**الصلاحيات المطلوبة**: Admin, Manager

**متن الطلب** (جميع الحقول اختيارية):
```json
{
  "name": "USB-C Cable Updated",
  "price": 3.00,
  "quantity": 150,
  "supplierId": 2
}
```

---

### 5. حذف منتج
```http
DELETE /api/inventoryapi/products/{id}
```

**الصلاحيات المطلوبة**: Admin, Manager

**رد النجاح**: 204 No Content

---

## Suppliers Endpoints

### 1. الحصول على قائمة الموردين
```http
GET /api/inventoryapi/suppliers
```

**مثال الرد**:
```json
[
  {
    "supplierId": 1,
    "name": "Al-Khaleej Supplies",
    "phone": "+966500000001",
    "address": "Riyadh, Saudi Arabia",
    "productCount": 3
  },
  {
    "supplierId": 2,
    "name": "Cairo Traders",
    "phone": "+20210000001",
    "address": "Cairo, Egypt",
    "productCount": 2
  }
]
```

---

### 2. الحصول على تفاصيل مورد معين (مع منتجاته)
```http
GET /api/inventoryapi/suppliers/{id}
```

**مثال الرد**:
```json
{
  "supplierId": 1,
  "name": "Al-Khaleej Supplies",
  "phone": "+966500000001",
  "address": "Riyadh, Saudi Arabia",
  "products": [
    {
      "productId": 1,
      "name": "AA Battery",
      "price": 0.50,
      "quantity": 250
    },
    {
      "productId": 5,
      "name": "Packing Tape",
      "price": 1.20,
      "quantity": 300
    }
  ]
}
```

---

### 3. إضافة مورد جديد
```http
POST /api/inventoryapi/suppliers
```

**الصلاحيات المطلوبة**: Admin, Manager

**متن الطلب**:
```json
{
  "name": "Dubai Supply Co",
  "phone": "+97143210000",
  "address": "Dubai, UAE"
}
```

---

## Stock Transactions Endpoints

### 1. الحصول على حركات المخزون
```http
GET /api/inventoryapi/transactions
```

**معاملات اختيارية**:
- `productId` (int): تصفية حسب منتج معين
- `type` (string): "In" أو "Out"

**أمثلة**:
```http
GET /api/inventoryapi/transactions
GET /api/inventoryapi/transactions?productId=1
GET /api/inventoryapi/transactions?type=In
```

**مثال الرد**:
```json
[
  {
    "transactionId": 1,
    "productId": 1,
    "productName": "AA Battery",
    "transactionType": "In",
    "quantity": 200,
    "transactionDate": "2026-06-19T10:30:00",
    "notes": "Initial stock"
  },
  {
    "transactionId": 2,
    "productId": 1,
    "productName": "AA Battery",
    "transactionType": "Out",
    "quantity": 20,
    "transactionDate": "2026-06-20T14:15:00",
    "notes": "Sold to customer #INV-1001"
  }
]
```

---

### 2. تسجيل حركة مخزون جديدة
```http
POST /api/inventoryapi/transactions
```

**الصلاحيات المطلوبة**: Admin, Manager, Staff

**متن الطلب**:
```json
{
  "productId": 1,
  "transactionType": "Out",
  "quantity": 50,
  "notes": "POS sale #2024001"
}
```

**ملاحظات**:
- `transactionType` يجب أن يكون "In" أو "Out"
- عند "Out" سيتم التحقق من كفاية المخزون
- الكمية تُحدَّث تلقائياً في المنتج

**مثال الرد** (201 Created):
```json
{
  "transactionId": 50,
  "productId": 1,
  "productName": "AA Battery",
  "transactionType": "Out",
  "quantity": 50,
  "transactionDate": "2026-06-21T11:45:00",
  "notes": "POS sale #2024001"
}
```

---

## Statistics Endpoints

### 1. الحصول على إحصائيات عامة
```http
GET /api/inventoryapi/stats
```

**الصلاحيات المطلوبة**: Authenticated

**مثال الرد**:
```json
{
  "totalProducts": 5,
  "totalSuppliers": 3,
  "totalTransactions": 12,
  "totalInventoryValue": 2345.67,
  "generatedAt": "2026-06-21T15:30:00"
}
```

---

### 2. الحصول على المنتجات بأقل مخزون
```http
GET /api/inventoryapi/stats/low-stock
```

**معاملات اختيارية**:
- `threshold` (int): الحد الأدنى للمخزون (الافتراضي: 10)

**أمثلة**:
```http
GET /api/inventoryapi/stats/low-stock
GET /api/inventoryapi/stats/low-stock?threshold=50
```

**مثال الرد**:
```json
[
  {
    "productId": 4,
    "name": "Barcode Scanner",
    "currentQuantity": 8,
    "price": 45.00,
    "threshold": 10
  },
  {
    "productId": 6,
    "name": "Network Cable",
    "currentQuantity": 5,
    "price": 3.50,
    "threshold": 10
  }
]
```

---

## رموز الأخطاء

| الرمز | الوصف |
|------|-------|
| 200 | نجح - عملية بحث |
| 201 | تم الإنشاء بنجاح |
| 204 | تم الحذف بنجاح (بدون محتوى) |
| 400 | طلب سيء (بيانات غير صحيحة) |
| 401 | غير مصرح (تسجيل دخول مطلوب) |
| 403 | محظور (صلاحيات غير كافية) |
| 404 | غير موجود |
| 500 | خطأ في الخادم |

---

## أمثلة استخدام cURL

### تسجيل دخول والحصول على جلسة (قبل API calls):
```bash
# 1. سجل دخول عبر الويب أولاً من: https://localhost:59026/Account/Login
# أو استخدم API للتحقق من الجلسة
```

### الحصول على المنتجات:
```bash
curl -X GET "https://localhost:59026/api/inventoryapi/products" \
  -H "Accept: application/json" \
  --insecure
```

### إضافة منتج جديد:
```bash
curl -X POST "https://localhost:59026/api/inventoryapi/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "New Product",
    "price": 9.99,
    "quantity": 50,
    "supplierId": 1
  }' \
  --insecure
```

### تسجيل حركة مخزون:
```bash
curl -X POST "https://localhost:59026/api/inventoryapi/transactions" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": 1,
    "transactionType": "Out",
    "quantity": 10,
    "notes": "Manual sale"
  }' \
  --insecure
```

---

## ملاحظات أمنية
- جميع الـ endpoints محمية بـ Authorize attribute
- يجب تسجيل الدخول أولاً (عبر الويب أو API)
- الصلاحيات تُفرض حسب دور المستخدم
- استخدم HTTPS في الإنتاج (ليس HTTP)
- تجنب تسرّب بيانات الاعتماد في الطلبات

---

## الدعم والمساعدة
للمزيد من التفاصيل، اطّلع على Swagger documentation على:
`https://localhost:59026/swagger/`
