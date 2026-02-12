using Kojamouz.Domain.CourseBase.ValueObjects;
using Kojamouz.UseCase;
using Kojamouz.UseCase._Admin.Category.Command;
using Kojamouz.UseCase._Admin.Institute.Command;
using Kojamouz.UseCase._Admin.Institute.Query;
using Kojamouz.UseCase._Admin.LocationRange.Command;
using Kojamouz.UseCase.Category.Query;
using Kojamouz.UseCase.Chat.Command;
using Kojamouz.UseCase.Chat.Query;
using Kojamouz.UseCase.Course.Command;
using Kojamouz.UseCase.Course.Query;
using Kojamouz.UseCase.CourseBase.Command;
using Kojamouz.UseCase.CourseBase.Query;
using Kojamouz.UseCase.Institute.Command;
using Kojamouz.UseCase.Institute.Query;
using Kojamouz.UseCase.LocationRange.Query;
using Kojamouz.UseCase.ShopingCard.Command;
using Kojamouz.UseCase.ShopingCard.Query;
using Kojamouz.UseCase.Teacher.Command;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Kojamouz.Web
{
    /*
     دوره 

مجموعه 
افزودن دوره 
حذف دوره
گرفتن یک دوره
گرفتن لیست دوره ها
ویرایش دوره 
ادمین
گرفتن دوره های تایید نشده
تایید دوره
عادی
سرچ دوره
گرفتن یک دوره

برگذاری

مجموعه
افزودن برگداری
گرفتن برگاری های دوره
حذف برگذاری دوره
گرفتن خرید ها
تایید خرید ها
دانش اموز
خرید یک دوره
گرفتن دوره های خرید شده
عادی
سرچ برگذاری
گرفتن برگذاری

    دسته بندی ها

ادمین 
افزودن
عادی 
گرفتن لیست

محدوده ها

ادمین 
افزودن
عادی 
گرفتن لیست
     
     کیف بول

دانش اموز
شارژ کردن 
برداخت فاکتور
گرفتن کیف و تاریخچه

سبد خرید

دانش اموز
ساخت بیش فاکتور
     
     
     
     
     
     
     
     */
    public class Route
    {
        public Route(RouteGroupBuilder root)
        {
            var admin = root.MapGroup("admin");
            {
                var category = admin.MapGroup("Category");
                {
                    category.MapPost("Add",
                         async (HttpContext http, [FromServices] IRequestHandler<CommandAdminCategoryAdd> request, CancellationToken ctx,
                         string name, Guid? ParentId, IFormFile? file = null) =>
                         {
                             if (ParentId is null) await request.Request(new CommandAdminCategoryAdd(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, name, http.Request.Form.Files.Select(p => p.OpenReadStream()).FirstOrDefault(), null), ctx);
                             else await request.Request(new CommandAdminCategoryAdd(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, name, file?.OpenReadStream(), ParentId.ToString()), ctx);
                         }).DisableAntiforgery();
                }
                var location = admin.MapGroup("Locations");
                {
                    location.MapPost("Add",
                        async (HttpContext http, [FromServices] IRequestHandler<CommandAdminLocationRangeAdd> request, CancellationToken ctx,
                        string name, double x, double y, Guid? ParentId) =>
                        {
                            if (ParentId is null) await request.Request(new CommandAdminLocationRangeAdd(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, name, null, x, y), ctx);
                            else await request.Request(new CommandAdminLocationRangeAdd(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, name, ParentId.ToString(), x, y), ctx);
                        });
                }
                var institutes = admin.MapGroup("institute");
                {
                    institutes.MapGet("Get",
                        async (HttpContext http, [FromServices] IRequestHandler<QueryAdminInstituteGetOne, QueryAdminInstituteGetOneDto> request, CancellationToken ctx,
                        Guid Id) =>
                        { return await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, Id.ToString()), ctx); });
                    institutes.MapGet("ListOfVerify",
                        async (HttpContext http, [FromServices] IRequestHandler<QueryAdminInstituteGetWaiteForSubmit, QueryAdminInstituteGetWaiteForSubmitDto> request, CancellationToken ctx,
                        int page = 0, int count = 50) =>
                        { return await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, page, count), ctx); });

                    institutes.MapPost("Verify",
                        async (HttpContext http, [FromServices] IRequestHandler<CommandAdminInstituteVerify> request, CancellationToken ctx,
                        Guid Id) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, Id.ToString()), ctx); });
                }
            }
            {
                var category = root.MapGroup("Category");
                {
                    category.MapGet("List",
                        async ([FromServices] IRequestHandler<QueryCategoryGetList, QueryCategoryGetListDTO> request, CancellationToken ctx,
                        int page = 0, int count = 50) =>
                        { return await request.Request(new QueryCategoryGetList(page, count), ctx); });
                }
                var location = root.MapGroup("Locations");
                {
                    location.MapGet("List",
                        async ([FromServices] IRequestHandler<QueryLocationRangeGetList, QueryLocationRangeGetListDto> request, CancellationToken ctx,
                        int page = 0, int count = 50) =>
                        { return await request.Request(new QueryLocationRangeGetList(page, count), ctx); });
                }
                var chat = root.MapGroup("Chat");
                {
                    chat.MapGet("List",
                        async (HttpContext http, [FromServices] IRequestHandler<QueryChatGetList, QueryChatGetListDTO> request, CancellationToken ctx) =>
                        { return await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!), ctx); }
                        );
                    chat.MapGet("ListMessage",
                        async (HttpContext http, [FromServices] IRequestHandler<QueryMessageGetList, QueryMessageGetListDTO> request, string chatId, CancellationToken ctx, int index = 0) =>
                        { return await request.Request(new(chatId, http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, index), ctx); }
                        );

                    chat.MapPost("Send",
                        async (HttpContext http, [FromServices] IRequestHandler<CommandChatSendMessage> request, string to, string message, CancellationToken ctx) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, to, message, http.Request.Form.Files.Select(p => p.OpenReadStream()).ToList()), ctx); }
                        ).DisableAntiforgery();
                }
                var course = root.MapGroup("Courses");
                {
                    course.MapGet("ListForInstitute",
                        async ([FromServices] IRequestHandler<QueryCourseGetListInstitute, QueryCourseGetListInstituteDTO> request, string courseBaseId, CancellationToken ctx) =>
                            { return await request.Request(new(courseBaseId), ctx); });
                    course.MapGet("List",
                        async ([FromServices] IRequestHandler<QueryCourseGetListPublic, QueryCourseGetListPublicDTO> request, string courseBaseId, CancellationToken ctx) =>
                            { return await request.Request(new(courseBaseId), ctx); });

                    course.MapPost("Add",
                        async (HttpContext http, [FromServices] IRequestHandler<CommandInstituteCourseAdd> request, string instituteId, string courseBaseId, string locationId, string name, double price, string teacherPhone, CancellationToken ctx) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, instituteId, courseBaseId, locationId, name, price, teacherPhone), ctx); }
                        );
                    course.MapPost("AddTime",
                        async (HttpContext http, IRequestHandler<CommandInstituteCourseAddTime> request, string instituteId, string courseId, string day, string time, string len, CancellationToken ctx) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, instituteId, courseId, day, time, len), ctx); }
                        );
                }
                var courseBase = root.MapGroup("CourseBases");
                {
                    courseBase.MapGet("ListForInstitute",
                        async (HttpContext http, [FromServices] IRequestHandler<QueryInstituteCourseBaseGetMy, QueryInstituteCourseBaseGetMyDto> request, string instituteId, CancellationToken ctx) =>
                        { return await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, instituteId), ctx); }
                        );
                    courseBase.MapGet("HasOneForInstitute",
                        async (HttpContext http, [FromServices] IRequestHandler<QueryInstituteCourseBaseGetOne, QueryInstituteCourseBaseGetOneDto> request, string instituteId, string courseBaseId, CancellationToken ctx) =>
                        { return await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, instituteId, courseBaseId), ctx); }
                        );

                    courseBase.MapPost("Add",
                        async (HttpContext http, [FromServices] IRequestHandler<CommandInstituteCourseBaseAdd> request, CourseBaseAdd req, CancellationToken ctx) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, req.instituteId, req.name, req.categoryId, req.items, req.accessories.ToArray()), ctx); }
                        );
                    courseBase.MapPost("AddImage",
                        async (HttpContext http, [FromServices] IRequestHandler<CommandInstituteCourseBaseAddImage> request, string instituteId, string couseBaseId, CancellationToken ctx) =>
                        {
                            var iamge = http.Request.Form.Files.Select(p => p.OpenReadStream()).FirstOrDefault();
                            if (iamge == null)
                            {
                                http.Response.StatusCode = StatusCodes.Status400BadRequest;
                                return;
                            }

                            await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, instituteId, couseBaseId, iamge), ctx);
                        }
                        ).DisableAntiforgery();

                    courseBase.MapPut("UpdateAccessories",
                        async (HttpContext http, [FromServices] IRequestHandler<CommandInstituteCourseBaseUpdateAccessories> request, string instituteId, string courseBaseId, [FromForm] List<string> accessories, CancellationToken ctx) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, instituteId, courseBaseId, accessories.ToArray()), ctx); }
                        );
                    courseBase.MapPut("UpdateBuyableItems",
                        async (HttpContext http, [FromServices] IRequestHandler<CommandInstituteCourseBaseUpdateBuyableItems> request, string instituteId, string courseBaseId, Dictionary<string, int> items, CancellationToken ctx) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, instituteId, courseBaseId, items), ctx); }
                        );
                }
                var institute = root.MapGroup("Institute");
                {
                    institute.MapGet("List",
                        async (HttpContext http, [FromServices] IRequestHandler<QueryInstituteGetListOfMy, QueryInstituteGetListOfMyDto> request, CancellationToken ctx) =>
                        { return await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!), ctx); }
                        );
                    institute.MapGet("One",
                        async (HttpContext http, [FromServices] IRequestHandler<QueryInstituteGetOne, QueryInstituteGetOneDto> request, string instituteId, CancellationToken ctx) =>
                        { return await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, instituteId), ctx); }
                        );

                    institute.MapPost("Add",
                        async (HttpContext http, IRequestHandler<CommandInstituteAdd> request, string name, CancellationToken ctx) =>
                        { await request.Request(new(name, http.User.FindFirstValue(ClaimTypes.NameIdentifier)!), ctx); }
                        );
                    institute.MapPost("VeriFy",
                        async (HttpContext http, IRequestHandler<CommandInstituteSubmitForVerify> request, string instituteId, CancellationToken ctx) =>
                        { await request.Request(new(instituteId, http.User.FindFirstValue(ClaimTypes.NameIdentifier)!), ctx); }
                        );
                    institute.MapPost("UploadLisense",
                        async (HttpContext http, IRequestHandler<CommandInstituteUploadLisense> request, string instituteId, CancellationToken ctx) =>
                        { await request.Request(new(instituteId, http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, http.Request.Form.Files.Select(f => f.OpenReadStream()).FirstOrDefault()!), ctx); }
                        ).DisableAntiforgery();

                    institute.MapPut("UpdateLisense",
                        async (HttpContext http, IRequestHandler<CommandInstituteUpdateLisense> request, string instituteId, string lisenseId, CancellationToken ctx) =>
                        { await request.Request(new(instituteId, http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, lisenseId), ctx); }
                        );
                }
                var teacher = root.MapGroup("Teacher");
                {
                    teacher.MapPost("Add",
                        async (HttpContext http, IRequestHandler<CommandInstituteTeacherAdd> request, string instituteId, string phone, string password, CancellationToken ctx) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, instituteId, phone, password), ctx); }
                        );
                }
                var preInvoice = root.MapGroup("PreInvoice");
                {
                    preInvoice.MapGet("One",
                        async (HttpContext http, IRequestHandler<QueryPreInvoiceGetOne, QueryPreInvoiceGetOneDto> request, string PreInvoiceId, CancellationToken ctx) =>
                        { return await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, PreInvoiceId), ctx); }
                        );
                    preInvoice.MapGet("List",
                        async (HttpContext http, IRequestHandler<QueryPreInvoiceGetList, QueryPreInvoiceGetListDto> request, string PreInvoiceId, CancellationToken ctx) =>
                        { return await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, PreInvoiceId), ctx); }
                        );

                    preInvoice.MapPost("Add",
                        async (HttpContext http, IRequestHandler<CommandAddCourseToPreInvoice> request, string courseId, CancellationToken ctx) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!, courseId), ctx); }
                        );
                    preInvoice.MapDelete("Delete",
                        async (HttpContext http, IRequestHandler<CommandDeleteCoursePreInvoice> request, CancellationToken ctx) =>
                        { await request.Request(new(http.User.FindFirstValue(ClaimTypes.NameIdentifier)!), ctx); }
                        );
                }
            }
        }
    }
}
public record CourseBaseAdd(string instituteId, string name, string categoryId, ICollection<string> accessories, Dictionary<string, int> items);