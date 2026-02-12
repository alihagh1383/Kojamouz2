using Kojamouz.Domain.UserCourse;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.Infra
{
    public class UserCourseRepo(IMongoDatabase database) : IUserCoursRepo
    {
        readonly IMongoCollection<UserCourseModel> models = database.GetCollection<UserCourseModel>("UserCourses");
    }
}
