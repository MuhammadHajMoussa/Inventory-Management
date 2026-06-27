# API Testing Guide - دليل اختبار الـ API

## خطوات اختبار الـ API من Swagger UI

### 1. تشغيل التطبيق
```bash
cd C:\Users\mohammad\Desktop\invomanApp
dotnet run
```

### 2. فتح Swagger UI
اتجه إلى: **https://localhost:59026/swagger/**

### 3. اختبار الـ Endpoints

#### أ) الحصول على قائمة المنتجات
1. في Swagger، ابحث عن: `GET /api/inventoryapi/products`
2. اضغط "Try it out"
3. اضغط "Execute"
4. تحقق من الاستجابة (يجب أن تحتوي على قائمة المنتجات بصيغة JSON)

#### ب) الحصول على منتج محدد
1. ابحث عن: `GET /api/inventoryapi/products/{id}`
2. أدخل `id = 1`
3. اضغط "Execute"

#### ج) إضافة منتج جديد
1. ابحث عن: `POST /api/inventoryapi/products`
2. اضغط "Try it out"
3. أدخل JSON كالآتي:
```json
{
  "name": "Test Product",
  "price": 99.99,
  "quantity": 10,
  "supplierId": 1
}
```
4. اضغط "Execute"
5. يجب أن تحصل على 201 Created

#### د) تحديث منتج
1. ابحث عن: `PUT /api/inventoryapi/products/{id}`
2. أدخل `id = 1` و JSON:
```json
{
  "name": "Updated Product Name",
  "price": 150.00
}
```
3. اضغط "Execute"

#### هـ) حذف منتج
1. ابحث عن: `DELETE /api/inventoryapi/products/{id}`
2. أدخل `id = 1`
3. اضغط "Execute"
4. يجب أن تحصل على 204 No Content

---

## اختبار باستخدام Postman

### 1. فتح Postman وإنشاء مجموعة طلبات

#### أ) الحصول على جميع المنتجات
- **Method**: GET
- **URL**: `https://localhost:59026/api/inventoryapi/products`
- **Headers**: 
  - `Accept: application/json`
- **Cookies**: يجب أن تكون جلسة مصادقة موجودة (سجّل دخول أولاً من الويب)

#### ب) إضافة منتج جديد
- **Method**: POST
- **URL**: `https://localhost:59026/api/inventoryapi/products`
- **Headers**:
  - `Content-Type: application/json`
- **Body** (raw JSON):
```json
{
  "name": "New API Product",
  "price": 49.99,
  "quantity": 25,
  "supplierId": 1
}
```

#### ج) تسجيل حركة مخزون
- **Method**: POST
- **URL**: `https://localhost:59026/api/inventoryapi/transactions`
- **Headers**:
  - `Content-Type: application/json`
- **Body**:
```json
{
  "productId": 1,
  "transactionType": "Out",
  "quantity": 5,
  "notes": "Postman test transaction"
}
```

#### د) الحصول على إحصائيات
- **Method**: GET
- **URL**: `https://localhost:59026/api/inventoryapi/stats`

#### هـ) المنتجات بأقل مخزون
- **Method**: GET
- **URL**: `https://localhost:59026/api/inventoryapi/stats/low-stock?threshold=50`

---

## اختبار باستخدام PowerShell

### 1. الحصول على المنتجات
```powershell
$uri = "https://localhost:59026/api/inventoryapi/products"
$response = Invoke-WebRequest -Uri $uri -UseBasicParsing -SkipCertificateCheck
$response.Content | ConvertFrom-Json | Format-Table -AutoSize
```

### 2. إضافة منتج
```powershell
$uri = "https://localhost:59026/api/inventoryapi/products"
$body = @{
    name = "PowerShell Test Product"
    price = 79.99
    quantity = 15
    supplierId = 1
} | ConvertTo-Json

$response = Invoke-WebRequest -Uri $uri `
    -Method Post `
    -ContentType "application/json" `
    -Body $body `
    -UseBasicParsing `
    -SkipCertificateCheck

$response.Content | ConvertFrom-Json | Format-List
```

### 3. الحصول على الإحصائيات
```powershell
$uri = "https://localhost:59026/api/inventoryapi/stats"
$response = Invoke-WebRequest -Uri $uri -UseBasicParsing -SkipCertificateCheck
$response.Content | ConvertFrom-Json | Format-List
```

---

## اختبار باستخدام cURL

### 1. الحصول على المنتجات
```bash
curl -X GET "https://localhost:59026/api/inventoryapi/products" \
  -H "Accept: application/json" \
  --insecure
```

### 2. إضافة منتج
```bash
curl -X POST "https://localhost:59026/api/inventoryapi/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "cURL Test Product",
    "price": 59.99,
    "quantity": 20,
    "supplierId": 1
  }' \
  --insecure
```

### 3. تسجيل حركة خروج
```bash
curl -X POST "https://localhost:59026/api/inventoryapi/transactions" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": 1,
    "transactionType": "Out",
    "quantity": 10,
    "notes": "API test outgoing"
  }' \
  --insecure
```

---

## حالات الخطأ وكيفية التعامل معها

### 401 Unauthorized
**السبب**: لم تسجّل دخول أو انتهت الجلسة
**الحل**: سجّل دخول من الويب أولاً: `https://localhost:59026/Account/Login`

### 403 Forbidden
**السبب**: صلاحيات غير كافية (مثلاً Viewer يحاول Create)
**الحل**: استخدم حساب بدور أعلى (Manager أو Admin)

### 404 Not Found
**السبب**: المورد (Product/Supplier/Transaction) غير موجود
**الحل**: تحقق من الرقم (ID) المستخدم

### 400 Bad Request
**السبب**: بيانات غير صحيحة في الطلب (صيغة JSON خاطئة أو قيم غير صالحة)
**الحل**: تحقق من صيغة JSON والقيم المرسلة

### 500 Internal Server Error
**السبب**: خطأ في الخادم
**الحل**: افحص سجلات Visual Studio Output واطّلع على الاستثناء

---

## نصائح مهمة

1. **المصادقة**: جميع الـ API endpoints تحتاج تسجيل دخول أولاً
2. **الصلاحيات**: تحقق من أن لديك الدور المناسب للعملية
3. **HTTPS**: استخدم `https://` في الإنتاج (ليس `http://`)
4. **Content-Type**: استخدم `application/json` للطلبات والاستجابات
5. **الأخطاء**: اقرأ رسالة الخطأ المُرجعة لفهم المشكلة

---

## الملفات ذات الصلة

- `Controllers/InventoryApiController.cs` - الكود الرئيسي للـ API
- `Program.cs` - إعدادات Swagger و API
- `API_DOCUMENTATION.md` - التوثيق الكامل للـ API
