# 🚀 أوامر سريعة ومفيدة

## 📦 أوامر قاعدة البيانات

### تشغيل Migration جديد
```bash
dotnet ef migrations add [MigrationName]
dotnet ef migrations add AddNewFeature
```

### تطبيق التغييرات على قاعدة البيانات
```bash
dotnet ef database update
```

### إعادة تعيين قاعدة البيانات (حذف وإعادة إنشاء)
```bash
dotnet ef database drop
dotnet ef database update
```

### عرض Migrations السابقة
```bash
dotnet ef migrations list
```

### التراجع عن آخر Migration
```bash
dotnet ef migrations remove
```

---

## 🔨 أوامر البناء والتطوير

### بناء المشروع
```bash
dotnet build
```

### تشغيل المشروع
```bash
dotnet run
```

### تنظيف البناء
```bash
dotnet clean
```

### استعادة الحزم
```bash
dotnet restore
```

### حذف bin و obj
```bash
dotnet clean
rm -r bin obj
```

---

## 📝 أوامر نافعة

### إضافة حزمة جديدة
```bash
dotnet add package [PackageName]
dotnet add package Microsoft.AspNetCore.Identity
```

### تحديث حزمة معينة
```bash
dotnet add package [PackageName] --version [Version]
```

### عرض الإصدارات المتاحة
```bash
dotnet package search [PackageName]
```

### حذف حزمة
```bash
dotnet remove package [PackageName]
```

---

## 🐛 التشخيص والمساعدة

### عرض معلومات المشروع
```bash
dotnet --version
dotnet --info
```

### فحص الأخطاء التفصيلية
```bash
dotnet build --verbosity detailed
```

### عرض مساعدة dotnet
```bash
dotnet --help
dotnet ef --help
```

---

## 💾 أوامر مهمة للـ Identity

### إنشاء مستخدم جديد برمجياً
```csharp
var user = new ApplicationUser 
{ 
    UserName = "test", 
    Email = "test@example.com" 
};
await _userManager.CreateAsync(user, "Password123");
```

### إضافة دور لمستخدم
```csharp
await _userManager.AddToRoleAsync(user, "Admin");
```

### التحقق من دور المستخدم
```csharp
if (User.IsInRole("Admin")) { ... }
```

### الحصول على المستخدم الحالي
```csharp
var user = await _userManager.GetUserAsync(User);
```

---

## 🔐 أوامر أمان مهمة

### تغيير كلمة مرور المستخدم
```csharp
var result = await _userManager.ChangePasswordAsync(user, oldPassword, newPassword);
```

### إعادة تعيين كلمة مرور
```csharp
var token = await _userManager.GeneratePasswordResetTokenAsync(user);
var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
```

### قفل الحساب
```csharp
await _userManager.SetLockoutEnabledAsync(user, true);
```

### تحديث بيانات المستخدم
```csharp
await _userManager.UpdateAsync(user);
```

---

## 📊 استعلامات SQL مهمة

### عرض جميع المستخدمين
```sql
SELECT * FROM AspNetUsers;
```

### عرض جميع الأدوار
```sql
SELECT * FROM AspNetRoles;
```

### عرض المستخدمين بأدوارهم
```sql
SELECT u.UserName, r.Name 
FROM AspNetUsers u
JOIN AspNetUserRoles ur ON u.Id = ur.UserId
JOIN AspNetRoles r ON ur.RoleId = r.Id;
```

### عرض عدد المستخدمين
```sql
SELECT COUNT(*) as TotalUsers FROM AspNetUsers;
```

### عرض آخر 10 محاولات دخول
```sql
SELECT TOP 10 * FROM AspNetUsers 
ORDER BY Id DESC;
```

---

## 🎯 أوامر التطوير المفيدة

### مشاهدة الملفات المُعدّلة
```bash
git status
```

### عرض الفروقات
```bash
git diff
```

### حفظ التغييرات
```bash
git add .
git commit -m "message"
```

### دفع التغييرات
```bash
git push
```

---

## 🔗 رابط مفيد للتطبيق

عند التطبيق في الإنتاج:
```
https://yourapp.com/Account/Login
https://yourapp.com/Home/Index
https://yourapp.com/Products
https://yourapp.com/Suppliers
https://yourapp.com/Stock
```

---

## 📌 ملاحظات سريعة

### لتغيير منفذ التطبيق:
```bash
dotnet run --urls "https://localhost:7000"
```

### لتشغيل التطبيق في الخلفية:
```bash
dotnet run &
```

### لإيقاف التطبيق:
```bash
# على Windows
Ctrl + C
```

### لعرض السجلات:
```bash
dotnet run --verbosity debug
```

---

## 🆘 حل المشاكل الشائعة

### المشكلة: "Database does not exist"
```bash
dotnet ef database update
```

### المشكلة: "Package not found"
```bash
dotnet restore
dotnet build
```

### المشكلة: "Migration pending"
```bash
dotnet ef database update
```

### المشكلة: "Port already in use"
```bash
# اتجد المنفذ المستخدم وغيّره
dotnet run --urls "https://localhost:7001"
```

---

## 📚 مراجع مفيدة

- [ASP.NET Identity Docs](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [EF Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations)
- [Role-based Authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles)

---

**حفظ هذا الملف كمرجع سريع!** 📖
