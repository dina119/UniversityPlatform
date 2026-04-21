# 🎓 Learning Management System (LMS)

نظام إدارة محتوى تعليمي يتيح للمدرسين إنشاء كورسات، رفع ملفات، إضافة واجبات (Assignments)، ومتابعة أداء الطلاب، مع واجهة حديثة وسهلة الاستخدام.

---

##  Features

* 👨‍🏫 إدارة الكورسات (إنشاء – تعديل – حذف)
* 📂 رفع ملفات تعليمية (PDF, Word, فيديوهات…)
* 📝 نظام Assignments (واجبات)

  * رفع واجب (ملف / نص / صورة)
  * تسليم الطلاب (File / Link)
  * تصحيح + Feedback + Grade
*  تسجيل الطلاب في الكورسات
*  إحصائيات مبدئية (عدد الطلاب / الملفات)
*  نظام تسجيل دخول باستخدام Identity

---

##  Requirements

قبل تشغيل المشروع، تأكد من تثبيت الآتي:

### 1. .NET SDK

* الإصدار المطلوب: **.NET 9.0**
* تحميل من:
  https://dotnet.microsoft.com/download

للتحقق:

```bash
dotnet --version
```

---

### 2. SQL Server

يمكنك استخدام أحد الخيارات:

* SQL Server Express
* أو SQL Server Developer
* أو LocalDB (المرفق مع Visual Studio)

تحميل:
https://www.microsoft.com/en-us/sql-server/sql-server-downloads

---

### 3. Visual Studio (اختياري لكن مفضل)

* Visual Studio 2022 أو أحدث
* أثناء التثبيت تأكد من اختيار:

  * ✅ ASP.NET and Web Development

---

## ⚙️ Setup & Installation

### 1. Clone المشروع

```bash
git clone https://github.com/YOUR_USERNAME/YOUR_REPO.git
cd YOUR_REPO
```

---

### 2. استرجاع الباكدجات

```bash
dotnet restore
```

---

### 3. إعداد قاعدة البيانات

افتح ملف:

```bash
appsettings.json
```

وعدل Connection String:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=LMS_DB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

### 4. إنشاء قاعدة البيانات

```bash
dotnet ef database update
```

---

### 5. تشغيل المشروع

```bash
dotnet run
```

ثم افتح المتصفح على:

```
https://localhost:xxxx
```

---

## 🔐 Default Behavior

* يتم إنشاء المستخدمين من خلال صفحة التسجيل
* الأدوار (Teacher / Student) يتم اختيارها أثناء التسجيل

---

## 📁 Project Structure

```
/Models        → الكيانات (Course, Assignment, ...)
/Controllers   → منطق التطبيق
/Views         → الواجهات (Razor Pages)
/Data          → DbContext و إعدادات EF
/wwwroot       → الملفات الثابتة (CSS, JS, uploads)
```

---

## 🛠️ Technologies Used

* ASP.NET Core MVC (.NET 9)
* Entity Framework Core
* SQL Server
* Identity Authentication
* Razor Views

---

## 👩‍💻 Author

Developed by: Dina Mohamed Abdel-razek

---

## 📄 License

This project is for educational purposes.
