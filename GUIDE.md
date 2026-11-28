<div dir="rtl">

# دليل تشغيل اللابات (Web Application Development 2)

## ١. المتطلبات

- برنامج **Visual Studio** وفيه هذه الإضافات (Workloads):
  - **ASP.NET and web development**
  - **.NET Multi-platform App UI development**
  - **Data storage and processing**
- برنامج **SQL Server Express** (اسم السيرفر: `.\SQLEXPRESS`).

لو ما تعرف إذا هذه الإضافات موجودة: افتح **Visual Studio Installer** ← اضغط **Modify** ← تأكد إنها محددة ← اضغط **Modify**.

## ٢. تجهيز الملفات

1. فك الضغط عن ملف الـ ZIP في أي مكان (مثلاً سطح المكتب).
2. كل لاب له مجلد خاص، وداخله ملف ينتهي بـ `.sln`. افتح هذا الملف عشان تفتح اللاب في Visual Studio.

## ٣. إنشاء قاعدة البيانات (مرة واحدة فقط)

قاعدة بيانات وحدة اسمها **LabsDB** فيها كل الجداول اللي تحتاجها اللابات من لاب 3 إلى لاب 11.

1. افتح أي لاب في Visual Studio.
2. من القائمة العلوية اختر **View** ← **SQL Server Object Explorer**.
3. اضغط بالزر الأيمن على **SQL Server** ← **Add SQL Server...**
4. في خانة **Server Name** اكتب: `.\SQLEXPRESS` ثم اضغط **Connect**.
5. اضغط بالزر الأيمن على السيرفر الجديد `.\SQLEXPRESS` ← **New Query...**
6. افتح الملف `Database\LabsDB.sql` (بأي برنامج مثل Notepad)، انسخ كل محتواه، والصقه في نافذة الـ Query.
7. اضغط زر **Execute** (السهم الأخضر) أو `Ctrl+Shift+E`.
8. لازم تظهر رسالة **LabsDB is ready**.
9. اضغط بالزر الأيمن على **Databases** ← **Refresh**، وبتشوف قاعدة البيانات **LabsDB** وداخلها **Tables**.

تقدر تشغّل الملف مرة ثانية بدون مشاكل؛ ما يكرر شيء.

### لو ما قدر يتصل بـ `.\SQLEXPRESS`

استخدم **LocalDB** اللي يجي مع Visual Studio:

1. في الخطوة 4 اكتب بدلها: `(localdb)\MSSQLLocalDB` وكمل باقي الخطوات.
2. في كل لاب: اضغط `Ctrl+Shift+H` (نافذة **Replace in Files**).
   - في **Find** اكتب: `.\\SQLEXPRESS`
   - في **Replace** اكتب: `(localdb)\\MSSQLLocalDB`
   - في **Look in** اختر **Entire solution** ← اضغط **Replace All**.

## ٤. حسابات التجربة

| اللاب | اسم المستخدم | كلمة المرور |
|---|---|---|
| لاب 6 و 11 (زبون) | `ali` | `123` |
| لاب 6 و 11 (أدمن) | `admin` | `123` |
| لاب 10 | `ali` | `123` |

## ٥. طريقة تشغيل كل لاب

- **لابات الويب (1 إلى 7 و 11):** افتح ملف الـ `.sln` واضغط زر التشغيل الأخضر (**http** أو **IIS Express**).
- **لاب 3:** اكتب في المتصفح بعد الرابط: `/Home/InsertPhone` أو `/Home/Registration` أو `/Home/getcustomers`.
- **لاب 4:** اكتب: `/books` أو `/books/Catalogue`.
- **لاب 5:** نفس لاب 4، وزيادة: `/books/search` أو `/books/Slider` أو `/books/orderdetails`.
- **لاب 6 و 11:** يفتح على صفحة تسجيل الدخول مباشرة.
- **لاب 7:**
  - شغّل المشروع (يفتح صفحة **Swagger**).
  - الجزء الأول: افتح الملفين `insert.html` و `detail.html` (موجودة بمجلد `lab7`) بالضغط عليهم مرتين وهو شغّال.
  - الجزء الثاني: اكتب في المتصفح: `http://localhost:21950/books/SearchAll`
- **لابات MAUI:**
  - **لاب 8 ولاب 9 (التقويم):** اختر **Android Emulator** من قائمة التشغيل فوق.
  - **لاب 9 (Book Shop و Pizza Shop) ولاب 10:** هذه تتصل بقاعدة البيانات، فاختر **Windows Machine** من قائمة التشغيل (السهم الصغير جنب زر التشغيل ← **Framework** ← اختر اللي ينتهي بـ `windows`).

## ٦. التعديلات اللي انعملت (لو تبي تسويها بنفسك في نسختك)

| اللاب | الملف | التعديل |
|---|---|---|
| كل اللابات | `appsettings.json` أو الكود | الاتصال صار على قاعدة بيانات وحدة: `Data Source=.\SQLEXPRESS;Initial Catalog=LabsDB;Integrated Security=True;TrustServerCertificate=True` |
| لاب 1 | `Views/Home/Index.cshtml` و `HomeController.cs` | العنوان صار **Welcome my first App**، الـ loop يطبع `Line @i` خمس مرات، و `x` و `ViewData["xx"]` و `ViewBag.yy` داخل `<h1>` (القيم 66 و 77). |
| لاب 2 | `HomeController.cs` و `adduser.cshtml` | الأكشن ياخذ `email` بدل `age`، وفيه مسافة بعد `lname`، ويستخدم `ViewData["detail"]`، والصفحة تكتب `user entered`. |
| لاب 3 | `HomeController.cs` | إضافة `[HttpPost]` فوق أكشن `Registration` الثاني (بدونها الصفحة تعطي خطأ). |
| لاب 4 | `Views/Shared/editbook.cshtml` (جديد) و `Views/books/Index.cshtml` | صفحة Edit داخل نافذة Modal، وزر **Edit** في كل سطر يفتحها. |
| لاب 4، 5، 6، 11 | `wwwroot/images` | إضافة صور الكتب `book1.jpg` إلى `book6.jpg`. |
| لاب 5 | `booksController.cs` | البحث صار على `info LIKE` بدل `title`. |
| لاب 5 | `booksController.cs` و `Views/books/Slider.cshtml` (جديد) و `_Layout1.cshtml` | إضافة صفحة **Slider** ورابطها في `_Layout1`. |
| لاب 6 | `Program.cs` | `app.UseSession();` صار بعد `app.UseRouting();`. |
| لاب 7 | `items.cs` و `BookController.cs` | الكلاس صار `items` ويستخدم جدول `items` مثل الكتيب. |
| لاب 7 | `Program.cs` | `AddControllers` صار `AddControllersWithViews` وإضافة `MapControllerRoute` عشان صفحة SearchAll. |
| لاب 7 | ملفات جديدة: `book.cs`، `MyBook.cs`، `mycata.cs`، `Controllers/booksController.cs`، `Controllers/searchController.cs`، `Views/_ViewImports.cshtml`، `Views/books/SearchAll.cshtml` | الجزء الثاني (القوائم المترابطة): تختار القسم، تنعبى قائمة العناوين عن طريق الـ API، وتضغط **Show**. |
| لاب 7 | `Properties/launchSettings.json` | البورت صار `21950` في **http** و **IIS Express** عشان ملفات الـ html تشتغل مع الاثنين. |
| لاب 8 | `MainPage.xaml.cs` | صورة الكتاب الثالث صارت `book3.png` (نفس اسم الملف الموجود). |
| لاب 9 (التقويم) | `Resources/Images/calendar.svg` (جديد) | إضافة أيقونة التقويم اللي كانت ناقصة. |
| لاب 9 (Book Shop) | `Book.cs` و `MainPage.xaml.cs` | `Book` صار `public`، قراءة `Id`، تصحيح أمر الـ UPDATE (كان يكرر الـ INSERT)، وتحويل السعر بـ `Convert.ToInt32`. |
| لاب 9 (Book Shop و Pizza) | `MainPage.xaml.cs` | التاريخ ينحفظ بصيغة `yyyy-MM-dd` عشان ما يعطي خطأ لو لغة الجهاز عربي. |
| لاب 10 | `MainPage.xaml.cs`، `Page1.xaml.cs`، `Page2.xaml.cs` | يستخدم جداول الكتيب: `usertable` للدخول، `book` للكتب، `bookorder` و `orderline` للطلبات، وأقسام الكتب الستة. |

</div>

---

# Lab Setup Guide (Web Application Development 2)

## 1. Requirements

- **Visual Studio** with these workloads:
  - **ASP.NET and web development**
  - **.NET Multi-platform App UI development**
  - **Data storage and processing**
- **SQL Server Express** (server name: `.\SQLEXPRESS`).

To check the workloads: open **Visual Studio Installer** → **Modify** → make sure they are ticked → **Modify**.

## 2. Get the files

1. Extract the ZIP anywhere (for example, the Desktop).
2. Each lab has its own folder with a `.sln` file inside. Open the `.sln` file to open the lab in Visual Studio.

## 3. Create the database (one time only)

One database called **LabsDB** has every table that Lab 3 to Lab 11 need.

1. Open any lab in Visual Studio.
2. **View** → **SQL Server Object Explorer**.
3. Right-click **SQL Server** → **Add SQL Server...**
4. In **Server Name** type `.\SQLEXPRESS` → **Connect**.
5. Right-click the new `.\SQLEXPRESS` server → **New Query...**
6. Open `Database\LabsDB.sql` (in Notepad or any editor), copy everything, and paste it into the query window.
7. Click **Execute** (green arrow) or press `Ctrl+Shift+E`.
8. You should see **LabsDB is ready**.
9. Right-click **Databases** → **Refresh**. You will see **LabsDB** and its **Tables**.

Running the file again is safe; it does not create anything twice.

### If `.\SQLEXPRESS` does not connect

Use **LocalDB**, which comes with Visual Studio:

1. In step 4 type `(localdb)\MSSQLLocalDB` instead, then continue.
2. In every lab press `Ctrl+Shift+H` (**Replace in Files**):
   - **Find:** `.\\SQLEXPRESS`
   - **Replace:** `(localdb)\\MSSQLLocalDB`
   - **Look in:** **Entire solution** → **Replace All**.

## 4. Test accounts

| Lab | Username | Password |
|---|---|---|
| Lab 6 and 11 (customer) | `ali` | `123` |
| Lab 6 and 11 (admin) | `admin` | `123` |
| Lab 10 | `ali` | `123` |

## 5. How to run each lab

- **Web labs (1 to 7 and 11):** open the `.sln` and press the green run button (**http** or **IIS Express**).
- **Lab 3:** add to the address: `/Home/InsertPhone`, `/Home/Registration`, or `/Home/getcustomers`.
- **Lab 4:** add `/books` or `/books/Catalogue`.
- **Lab 5:** same as Lab 4, plus `/books/search`, `/books/Slider`, or `/books/orderdetails`.
- **Lab 6 and 11:** start on the login page.
- **Lab 7:**
  - Run the project (it opens **Swagger**).
  - Part 1: while it runs, double-click `insert.html` and `detail.html` in the `lab7` folder.
  - Part 2: go to `http://localhost:21950/books/SearchAll`
- **MAUI labs:**
  - **Lab 8 and Lab 9 (calendar):** pick **Android Emulator** in the run menu.
  - **Lab 9 (Book Shop, Pizza Shop) and Lab 10:** these use the database, so pick **Windows Machine** (small arrow next to the run button → **Framework** → the one ending in `windows`).

## 6. What was changed (to redo it in your own copy)

| Lab | File | Change |
|---|---|---|
| All | `appsettings.json` or code | All labs use one database: `Data Source=.\SQLEXPRESS;Initial Catalog=LabsDB;Integrated Security=True;TrustServerCertificate=True` |
| Lab 1 | `Views/Home/Index.cshtml`, `HomeController.cs` | Heading **Welcome my first App**; loop prints `Line @i` 5 times; `x`, `ViewData["xx"]`, `ViewBag.yy` in one `<h1>` (values 66 and 77). |
| Lab 2 | `HomeController.cs`, `adduser.cshtml` | Action takes `email` instead of `age`, space after `lname`, uses `ViewData["detail"]`; view shows `user entered`. |
| Lab 3 | `HomeController.cs` | `[HttpPost]` added on the second `Registration` action (the page crashed without it). |
| Lab 4 | `Views/Shared/editbook.cshtml` (new), `Views/books/Index.cshtml` | Edit form in a modal; an **Edit** button on each row opens it. |
| Lab 4, 5, 6, 11 | `wwwroot/images` | Book images `book1.jpg` to `book6.jpg` added. |
| Lab 5 | `booksController.cs` | Search uses `info LIKE` instead of `title`. |
| Lab 5 | `booksController.cs`, `Views/books/Slider.cshtml` (new), `_Layout1.cshtml` | **Slider** page added with its link in `_Layout1`. |
| Lab 6 | `Program.cs` | `app.UseSession();` moved after `app.UseRouting();`. |
| Lab 7 | `items.cs`, `BookController.cs` | Class renamed to `items` and uses the `items` table, as in the manual. |
| Lab 7 | `Program.cs` | `AddControllers` → `AddControllersWithViews`, plus `MapControllerRoute` for the SearchAll page. |
| Lab 7 | New: `book.cs`, `MyBook.cs`, `mycata.cs`, `Controllers/booksController.cs`, `Controllers/searchController.cs`, `Views/_ViewImports.cshtml`, `Views/books/SearchAll.cshtml` | Part 2 (cascading lists): pick a category, the title list fills from the API, press **Show**. |
| Lab 7 | `Properties/launchSettings.json` | Port `21950` for both **http** and **IIS Express**, so the html files work with either. |
| Lab 8 | `MainPage.xaml.cs` | Third book image is `book3.png` (the real file name). |
| Lab 9 (calendar) | `Resources/Images/calendar.svg` (new) | The missing calendar icon. |
| Lab 9 (Book Shop) | `Book.cs`, `MainPage.xaml.cs` | `Book` is `public`; `Id` is read; the UPDATE now runs (it was repeating the INSERT); price uses `Convert.ToInt32`. |
| Lab 9 (Book Shop, Pizza) | `MainPage.xaml.cs` | Dates saved as `yyyy-MM-dd` so it does not fail on an Arabic-language PC. |
| Lab 10 | `MainPage.xaml.cs`, `Page1.xaml.cs`, `Page2.xaml.cs` | Uses the manual's tables: `usertable` for login, `book` for books, `bookorder` and `orderline` for orders, and the six book categories. |
