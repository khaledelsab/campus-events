# العضو الأول: الجزء العام + الحسابات + الطالب

## الملفات بتاعتك
| الملف | بيعمل إيه |
|---|---|
| `Program.cs` | بيسجل الـ Razor Pages، وبيحمي الـ folders بالـ roles، وبيشغل الـ cookie authentication |
| `Pages/Shared/_Layout.cshtml` | الـ Navbar والـ footer وعرض رسايل `TempData`. اللينكات بتتغير حسب الـ role |
| `Pages/Shared/_EventCard.cshtml` و `_SeatsBadge.cshtml` | كارت الـ event وبادج المقاعد (Full / Only 3 left / seats left) |
| `Pages/Shared/_ValidationScriptsPartial.cshtml` | سكريبتات الـ client-side validation (jQuery Validation) |
| `wwwroot/css/site.css` و `wwwroot/js/site.js` | التصميم، وكود JavaScript للـ confirm وإخفاء الـ alerts |
| `Pages/Index` | الصفحة الرئيسية: hero وبحث وأحدث 6 events |
| `Pages/Events/Index` | كتالوج الـ events: search وfilter وpagination |
| `Pages/Events/Details` | تفاصيل الـ event وزرار Register |
| `Pages/Account/Login, Register, Logout, Profile, AccessDenied` | كل حاجة الحسابات |
| `Pages/Student/MyRegistrations` | تسجيلات الطالب وإلغاء التسجيل |
| `Models/Models.cs` (جزء) | `LoginInput` و `RegisterInput` و `ProfileInput` و `PagedResult` |

## لازم تعرف تشرح
1. **Razor Page = ملفين:** `.cshtml` للـ HTML، و `.cshtml.cs` للـ PageModel اللي فيه الـ C#.
2. **`OnGet` و `OnPost`:** الأولى لما الصفحة تتفتح، والتانية لما الفورم يتبعت. فيه كمان named handlers زي `OnPostRegister` و `OnPostCancel`، وبنناديهم بـ `asp-page-handler`.
3. **`[BindProperty]`** بتربط حقول الفورم بالـ property. في الـ catalogue استخدمنا `SupportsGet = true` عشان الفلاتر تيجي من الـ URL (Query String).
4. **Tag Helpers:** `asp-for` و `asp-page` و `asp-route-id` و `asp-validation-for`.
5. **Dependency Injection:** الـ constructor بيستلم `IEventService`، والـ implementation متسجل في `Program.cs`.
6. **Authentication مقابل Authorization:** Authentication يعني مين انت (Login)، وAuthorization يعني مسموح لك تدخل فين. الحماية في `AuthorizeFolder` على السيرفر، وإخفاء اللينك في الـ Layout مش كفاية لوحده.
7. **`TempData`** بتحمل رسالة النجاح أو الخطأ بعد الـ Redirect (نمط Post-Redirect-Get).
8. **الـ Validation:** الـ Data Annotations زي `[Required]` و `[EmailAddress]` و `[Compare]`، وفي الـ C# بنشيك على `ModelState.IsValid`.
9. **Pagination:** `SearchEvents` بترجع `PagedResult` فيها الصفحة الحالية وعدد الصفحات.
10. **Bootstrap:** الـ grid (`row` / `col-md-*`)، والـ cards، والـ navbar الـ responsive.
11. **`Url.IsLocalUrl(ReturnUrl)`** بتمنع الـ open redirect.

## أسئلة متوقعة
- **ليه الزرار Register في Details بيبعت POST مش لينك؟** لأنه بيغيّر data، والـ GET المفروض ما يغيّرش حاجة. وكمان الـ POST بيتحمى بالـ anti-forgery token.
- **إيه اللي يحصل لو الـ event اتملى؟** الـ service بترجع رسالة "Sorry, this event is full" والصفحة بتعرضها. والزرار بيتقفل لو `IsRegistrationOpen` بـ false.
- **ازاي الزائر بيشوف الـ events من غير Login؟** صفحات `/Events` مش محمية، والتسجيل بس بيحوّله لـ Login ويرجعه بعد ما يخلص بـ `returnUrl`.
- **إيه اللي لسه ناقص عندنا؟** الـ Identity الحقيقي والـ database، وده شغل الـ backend.
