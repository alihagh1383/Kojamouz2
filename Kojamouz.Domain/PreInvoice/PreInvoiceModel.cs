using Kojamouz.Domain.Course.ValueObjects;
using Kojamouz.Domain.ShopingCard.ValueObjects;
using Kojamouz.Domain.Transients.ValueObjects;
using System.Threading.Tasks;

namespace Kojamouz.Domain.ShopingCard
{
    public class PreInvoiceModel
    {
        private PreInvoiceModel() { }
        public PreInvoiceId Id { get; private set; }
        public PreInvoiceIsPayed IsPayed { get; private set; } = PreInvoiceIsPayed.TryCreate(false);
        public Guid User { get; private set; }
        public CourseId CoursesId { get; private set; } 
        public CoursePrice CoursePrice { get; private set; } 
        public TransintsId TransintsId { get; private set; } = TransintsId.CreateEmpty();
        public Guid id
        {
            get => Id.Value;
            private set { Id = PreInvoiceId.TryCreate(value); }
        }
        private PreInvoiceModel(PreInvoiceId id, Guid user, CourseId coursesId, CoursePrice coursePrice)
        { 
            Id = id;
            User = user;
            CoursesId = coursesId;
            CoursePrice = coursePrice;
        }

        public static PreInvoiceModel Create(PreInvoiceId id, Guid user, CourseId coursesId, CoursePrice coursePrice)
        {
            //Todo
            return new PreInvoiceModel(id, user,coursesId,coursePrice);
        }
        public void AddTransintsId(TransintsId id)
        {
            TransintsId = id;
        }

    }
}
