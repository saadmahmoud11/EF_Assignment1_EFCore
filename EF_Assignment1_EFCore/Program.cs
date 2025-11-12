using EF_Assignment1_EFCore.DbContexts;
using Microsoft.EntityFrameworkCore;


#region Migration Excplain
/*
 * ما يمثله ملف الميجريشن (InitialCreate.cs):
ملف الميجريشن هو كلاس يرث من Migration يحتوي على تعليمات لإنشاء أو تعديل هيكل قاعدة البيانات بناءً على نماذج الكيانات في UniversityDbContext.
يتضمن دالتين:
Up: تحدد التغييرات المطلوب تطبيقها على قاعدة البيانات، مثل إنشاء الجداول والأعمدة.
مثال: ينشئ جدول Courses مع مفتاح أساسي ID وأعمدة مثل Name وDuration.
لـ Course_Insts وStud_Courses: ينشئ الجداول بدون مفاتيح أساسية (بسبب HasNoKey).

Down: تحدد كيفية التراجع عن التغييرات، مثل حذف الجداول.
مثال: يحذف جميع الجداول (Course_Insts, Courses, إلخ) إذا تم التراجع باستخدام dotnet ef database update --revert.



كيف يستخدم EF Core ملف الميجريشن لتعديل هيكل قاعدة البيانات:
ترجمة النماذج: EF Core يقارن نماذج الكيانات (مثل Course, Student) في UniversityDbContext مع حالة قاعدة البيانات الحالية.
إنشاء الميجريشن: عند تشغيل dotnet ef migrations add InitialCreate، يولد EF Core ملفًا يحتوي على تعليمات SQL (مثل CreateTable) بناءً على النماذج.
تطبيق التغييرات: عند تشغيل dotnet ef database update، ينفذ EF Core تعليمات Up لإنشاء الجداول والأعمدة في قاعدة البيانات (UniversityDb).
إدارة الكيانات بدون مفتاح: باستخدام HasNoKey لـ Course_Insts وStud_Courses، يعامل EF Core هذه الجداول ككيانات للقراءة فقط، مما يعني أنها لا تتطلب مفاتيح أساسية ولا يتم تتبعها للتعديلات.
التتبع والتراجع: EF Core يحتفظ بسجل الميجريشن في جدول __EFMigrationsHistory داخل قاعدة البيانات لتتبع التغييرات المطبقة، مما يتيح التراجع أو تطبيق ميجريشن جديدة.
*/
#endregion

using UniversityDbContext universityDbContext = new UniversityDbContext();

universityDbContext.Database.Migrate();
/*
 * using (var context = new UniversityDbContext()): يضمن إنشاء كائن UniversityDbContext وتخلصه تلقائيًا عند الخروج من النطاق، مما يمنع تسرب الذاكرة أو الموارد.
context.Database.Migrate(): يتحقق مما إذا كانت قاعدة البيانات موجودة. إذا لم تكن موجودة، ينشئها ويطبق جميع الميجريشن المعلقة (مثل InitialCreate). إذا كانت موجودة، يطبق أي ميجريشن جديدة لم تُطبق بعد.
*/

#region Versioning
/*
 شرح عملية الإصدار (Versioning)

كيف يمثل كل ميجريشن خطوة في تطور قاعدة البيانات:
عملية الإصدار في EF Core:
كل ميجريشن (مثل InitialCreate, AddEmailToStudent, AddCreditsToCourse) هو لقطة (Snapshot) لتغيير محدد في هيكل قاعدة البيانات.
يتم تخزين الميجريشن في ملفات منفصلة داخل مجلد Migrations، وكل ملف يحتوي على دالتي Up (لتنفيذ التغييرات) وDown (للتراجع عنها).
EF Core يسجل الميجريشن المطبقة في جدول __EFMigrationsHistory داخل قاعدة البيانات، مع اسم الميجريشن وتاريخ التطبيق.
*/
#endregion

var students = universityDbContext.Students.ToList();
foreach (var student in students)
{
    Console.WriteLine($"ID: {student.ID}, Name: {student.FName} {student.LName}, Email: {student.Email}");
}

var courses = universityDbContext.Courses.ToList();
foreach (var course in courses)
{
    Console.WriteLine($"ID: {course.ID}, Name: {course.Name}, Credits: {course.Credits}");
}
/*
 * Dapper (Database-First):
 * يعتمد على إنشاء قاعدة البيانات يدويًا (مثل الجداول في SQL Server) ثم كتابة استعلامات SQL في الكود.
خفيف وسريع لأنه مكتبة بسيطة لتعيين البيانات (ORM خفيف).
يتطلب معرفة قوية بلغة SQL وإدارة الجداول يدويًا.
لا يدعم الميجريشن أو إدارة الهيكل تلقائيًا، مما يجعل تتبع التغييرات صعبًا.
مثال: إنشاء جدول Students في SSMS ثم كتابة استعلامات SELECT/INSERT في C# باستخدام Dapper.

EF Core (Code-First):
يعتمد على تعريف النماذج (Entities) في الكود (مثل Student.cs, Course.cs)، ثم يُنشئ قاعدة البيانات تلقائيًا.
يوفر ميجريشن لإدارة تطور هيكل قاعدة البيانات (مثل إضافة أعمدة مثل Email أو Credits).
يقلل الحاجة إلى كتابة SQL يدويًا بفضل LINQ وDbContext.
أثقل من Dapper بسبب الميزات الإضافية (مثل التتبع والميجريشن)، لكنه أكثر إنتاجية للمشاريع الكبيرة.
مثال: تعريف Student مع Email في الكود، ثم إنشاء جدول Students عبر dotnet ef migrations add.


ب. كيف تسهل الميجريشن إدارة إصدارات قاعدة البيانات

الميجريشن (مثل InitialCreate, AddEmailToStudent) هي لقطات لتغييرات هيكل قاعدة البيانات.
كل ميجريشن يحتوي على Up (لإضافة تغييرات) وDown (للتراجع)، مما يسمح بتتبع التغييرات بسهولة.
EF Core يسجل الميجريشن المطبقة في جدول __EFMigrationsHistory، مما يضمن تطبيق التغييرات بالترتيب الصحيح.
يُبسط النشر عبر بيئات متعددة (تطوير، إنتاج) دون الحاجة إلى تعديلات يدوية.

ج. لماذا استدعاء Database.Migrate() مفيد لتحديثات الهيكل التلقائية

Database.Migrate() يتحقق تلقائيًا من حالة قاعدة البيانات:
إذا كانت غير موجودة، ينشئها ويطبق كل الميجريشن.
إذا كانت موجودة، يطبق الميجريشن المعلقة فقط.

يضمن التزامن بين نماذج الكود (مثل Student, Course) وهيكل قاعدة البيانات.
مثال: بعد حذف UniversityDb، استدعاء Migrate() أعاد إنشاء الجداول مع Email وCredits.

د. فوائد استخدام عبارات using لإدارة الموارد

using يضمن التخلص التلقائي من DbContext بعد انتهاء النطاق، مما يمنع تسرب الذاكرة أو الاتصالات المفتوحة.
يحسن الأداء عن طريق إغلاق اتصالات قاعدة البيانات بسرعة.
مثال: using (var context = new UniversityDbContext()) في Program.cs لاسترجاع البيانات.

هـ. النهج المفضل للمشاريع الواقعية ولماذا

التفضيل: EF Core (Code-First).
السبب:
يوفر إنتاجية أعلى بفضل الميجريشن وLINQ.
يسهل صيانة المشاريع الكبيرة مع تطور قاعدة البيانات.
يقلل الأخطاء البشرية مقارنة بكتابة SQL يدويًا في Dapper.
Dapper قد يكون مفضلاً لمشاريع صغيرة أو تتطلب أداءً عاليًا مع استعلامات معقدة.
*/