# العضو التاني: المنظم (Organizer) + الأدمن + الـ Models

## الملفات بتاعتك
| الملف | بيعمل إيه |
|---|---|
| `Models/Models.cs` (جزء) | `Event` و `Category` و `EventRegistration` و الـ enums و `EventInput` (الـ validation) و `ReportStats` |
| `Services/IEventService.cs` | **العقد (contract)** بين الـ frontend والـ backend |
| `Services/FakeEventService.cs` | بيانات تجريبية في الميموري لحد ما الـ database تجهز |
| `Pages/Shared/_EventForm.cshtml` | الفورم المشترك بين Create و Edit |
| `Pages/Organizer/Events/Index` | قايمة events الـ organizer: Publish / Unpublish / Cancel |
| `Pages/Organizer/Events/Create` و `Edit` | إضافة وتعديل event |
| `Pages/Organizer/Attendance` | تسجيل الحضور والغياب |
| `Pages/Admin/Users` | تغيير role المستخدم |
| `Pages/Admin/Categories` | إضافة وحذف categories |
| `Pages/Admin/Reports` | **الـ Dashboard (الـ Bonus)** |

## لازم تعرف تشرح
1. **`EventInput` مقابل `Event`:** الأول view model للفورم بس وعليه الـ validation، والتاني الـ entity اللي هيتحفظ في الـ database.
2. **`IValidatableObject`:** بنكتب فيه الـ validation المركب: الـ End بعد الـ Start، والـ Deadline قبل الـ Start.
3. **`_EventForm` Partial:** نادينا عليه بـ `<partial for="Input" />`. الـ `for` مهم عشان أسماء الحقول تفضل `Input.Title` وتشتغل مع `[BindProperty]`.
4. **Authorization على المالك:** `CanEdit` بتتأكد إن اللي بيعدل هو صاحب الـ event أو Admin. لو لأ، بنرجع `Forbid()`.
5. **دورة حياة الـ Event:** Draft ثم Published ثم Cancelled. الزائر مش بيشوف الـ Draft.
6. **الـ Attendance:** بتتسجل بس للمسجلين الفعليين، وكل زرار بيبعت `registrationId` و `status`.
7. **الـ Dashboard (Bonus):** المطلوب في الـ spec: عدد الـ events والتسجيلات والمقاعد المتبقية وملخص الحضور. عملناهم كلهم: 4 كروت فوق، وجدول لكل event فيه progress bar، وعدد الـ events لكل category.
8. **`IEventService`:** الـ pages بتكلم الـ interface بس. الـ backend هيعمل `EfEventService` بالـ EF Core ويبدّل سطر واحد في `Program.cs`.

## أسئلة متوقعة
- **ليه منعنا خفض الـ Capacity تحت عدد المسجلين؟** عشان ما يبقاش فيه تسجيلات أكتر من المقاعد.
- **ليه مفيش حذف نهائي للـ event؟** بنعمل Cancel عشان نحافظ على سجل المسجلين (data integrity).
- **ليه مش بنحذف category مستخدمة؟** لأن الـ foreign key هتتكسر. بنرجع رسالة خطأ بدل كده.
- **إيه اللي الـ backend لازم يضيفه؟** الـ DbContext والـ migrations وـ unique index على (EventId, StudentId)، وtransaction لآخر مقعد، وجدول Attendance منفصل، والـ Identity. التفاصيل في `README.md`.
