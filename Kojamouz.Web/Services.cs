using Kojamouz.Domain._Base;
using Kojamouz.Domain.Category;
using Kojamouz.Domain.Chat;
using Kojamouz.Domain.Course;
using Kojamouz.Domain.CourseBase;
using Kojamouz.Domain.Grop;
using Kojamouz.Domain.Institute;
using Kojamouz.Domain.Invites;
using Kojamouz.Domain.Location;
using Kojamouz.Domain.ShopingCard;
using Kojamouz.Domain.Transients;
using Kojamouz.Domain.UserCourse;
using Kojamouz.Domain.Wallet;
using Kojamouz.Infra;
using Kojamouz.UseCase;
using Kojamouz.UseCase._Base;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using System.Reflection;
using System.Security.Cryptography;

namespace Kojamouz.Web
{
    public class Services
    {
        public Services(WebApplicationBuilder builder)
        {

            builder.Services.Configure<XSeanAuthConfig>(builder.Configuration.GetSection("XSean_Auth"));
            builder.Services.AddScoped(p => new UserHasRole(p.GetRequiredService<IOptions<XSeanAuthConfig>>()));

            Assembly assembly = Assembly.GetAssembly(typeof(IRequest))!;
            foreach (Type? handlerType in assembly.GetTypes().Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))))
            {
                Type? handlerInterface = handlerType.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));
                if (handlerInterface != null)
                {
                    Type requestType = handlerInterface.GetGenericArguments()[0];
                    Type resultType = handlerInterface.GetGenericArguments()[1];
                    Type serviceType = typeof(IRequestHandler<,>).MakeGenericType(requestType, resultType);
                    builder.Services.AddTransient(serviceType, handlerType);
                }
            }

            foreach (Type? handlerType in assembly.GetTypes().Where(t => t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<>))))
            {
                Type? handlerInterface = handlerType.GetInterfaces().FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<>));
                if (handlerInterface != null)
                {
                    Type requestType = handlerInterface.GetGenericArguments()[0];
                    Type serviceType = typeof(IRequestHandler<>).MakeGenericType(requestType);
                    builder.Services.AddTransient(serviceType, handlerType);
                }
            }

            builder.Services.AddSingleton<IFileRepo, FileRepo>();
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            BsonSerializer.RegisterSerializer(new UriSerializer());
            builder.Services.AddSingleton(p => new MongoClient(builder.Configuration.GetConnectionString("MongoDB")).GetDatabase("Kojamouz"));
            builder.Services.AddTransient<ICategoryRepo, CategoryRepo>();
            builder.Services.AddTransient<IInstituteRepo, InstituteRepo>();
            builder.Services.AddTransient<ILocationRepo, LocationRepo>();
            builder.Services.AddTransient<ICourseRepo, CourseRepo>();
            builder.Services.AddTransient<IUserCoursRepo, UserCourseRepo>();
            builder.Services.AddTransient<ICourseBaseRepo, CourseBaseRepo>();
            builder.Services.AddTransient<IGropRepo, GropRepo>();
            builder.Services.AddTransient<IChatRepo, ChatRepo>();
            builder.Services.AddTransient<ITransientsRepo, TransientsRepo>();
            builder.Services.AddTransient<IWalletRepo, WalletRepo>();
            builder.Services.AddTransient<IPreInvoiceRepo, PreInvoiceRepo>();
            builder.Services.AddTransient<IInvitesRepo, InvitesRepo>();


            builder.Services.AddAuthentication("Bearer").AddJwtBearer(delegate (JwtBearerOptions options)
            {
                var rsa = RSA.Create();
                var bytes = File.ReadAllText(Path.Combine("secrets", "Key"));
                rsa.ImportFromPem((bytes));
                SecurityKey privateEncryptionKey = new RsaSecurityKey(rsa);
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    RequireSignedTokens = false,
                    TokenDecryptionKey = privateEncryptionKey,
                    IssuerSigningKey = privateEncryptionKey,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = false
                };
            });

            builder.Services.AddAuthorization();

        }
    }
}
