using Kojamouz.Domain._Base;
using Kojamouz.Domain.Institute.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kojamouz.Domain.Category.ValueObjects
{
    public class CategoryImage : NullableValueObject<CategoryImage>
    {
        private CategoryImage() { }
        public string Image { get; private set; } = string.Empty;
        protected override IEnumerable<object?> GetEqualityComponents() => [Image];
        public static CategoryImage TryCreate(string image)
        {
            //Todo
            return new CategoryImage() { Image = image };
        }
        public override string ToString() => Image;
    }
}
