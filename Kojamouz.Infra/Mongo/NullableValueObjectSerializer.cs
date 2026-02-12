using Kojamouz.Domain._Base;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Kojamouz.Infra.Mongo
{
    public class NullableValueObjectSerializer<T> : IBsonSerializer<T> where T : NullableValueObject<T>
    {
        public Type ValueType => typeof(T);

        public void Serialize(BsonSerializationContext context, BsonSerializationArgs args, T value)
        {
            if (value.IsNull)
            {
                context.Writer.WriteNull();
                return;
            }

            context.Writer.WriteStartDocument();

            var props = typeof(T)
                .GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(p => p.CanRead && p.GetMethod!.IsPublic && p.Name != nameof(NullableValueObject<T>.IsNull));

            foreach (var prop in props)
            {
                object? val = prop.GetValue(value);
                context.Writer.WriteName(prop.Name);
                BsonSerializer.Serialize(context.Writer, val?.GetType() ?? typeof(object), val);
            }

            context.Writer.WriteEndDocument();
        }

        public T Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
        {
            var reader = context.Reader;

            if (reader.GetCurrentBsonType() == BsonType.Null)
            {
                reader.ReadNull();
                return (T)typeof(T)
                    .GetMethod("CreateEmpty", BindingFlags.Public | BindingFlags.Static)!
                    .Invoke(null, null)!;
            }

            reader.ReadStartDocument();

            // ساخت نمونه از سازنده خصوصی بدون پارامتر
            var ctor = typeof(T).GetConstructor(
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public,
                null,
                Type.EmptyTypes,
                null
            ) ?? throw new InvalidOperationException($"{typeof(T).Name} must have a private parameterless constructor.");

            var instance = (T)ctor.Invoke(null);

            while (reader.ReadBsonType() != BsonType.EndOfDocument)
            {
                var name = reader.ReadName();
                var prop = typeof(T).GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (prop == null)
                {
                    reader.SkipValue();
                    continue;
                }

                var value = BsonSerializer.Deserialize(reader, prop.PropertyType);
                prop.SetValue(instance, value);
            }

            reader.ReadEndDocument();

            return instance;
        }

        object IBsonSerializer.Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args) => Deserialize(context, args);

        public void Serialize(BsonSerializationContext context, BsonSerializationArgs args, object value) => Serialize(context, args, (value as T)!);
    }
}
