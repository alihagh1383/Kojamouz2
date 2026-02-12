using Kojamouz.Domain;
using Kojamouz.Domain._Base;
using Kojamouz.Infra.Mongo;
using Kojamouz.Web;
using MongoDB.Bson.Serialization;
using System.Net;

BsonSerializer.RegisterGenericSerializerDefinition(
    typeof(NullableValueObject<>),
    typeof(NullableValueObjectSerializer<>)
);

if (!Directory.Exists("Images")) Directory.CreateDirectory("Images");

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
_ = new Services(builder);
builder.Services.AddOpenApi();
WebApplication app = builder.Build();

app.MapDefaultEndpoints();
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Error");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapOpenApi();
app.Use(async (c, n) =>
{
    try
    {
        await n.Invoke(c);
    }
    catch (Exception ex)
    {
        c.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        await c.Response.WriteAsync(ex.GetType().Name);
    }

});
var root = app.MapGroup("/").RequireAuthorization();
_ = new Kojamouz.Web.Route(root);
app.Run();
//019924a53dd37a4b9235430662131c87