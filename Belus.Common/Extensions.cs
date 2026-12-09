using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Belus.Common
{
    public static class Extensions
    {
        public static T Clone<T>(this T source)
        {
            // Don't serialize a null object, simply return the default for that object
            if (Object.ReferenceEquals(source, null))
            {
                return default(T)!;
            }

            var serializedObject = JsonSerializer.Serialize(source);

            return JsonSerializer.Deserialize<T>(serializedObject) ?? default(T)!;
        }


        // Source: http://stackoverflow.com/questions/15414347/how-to-loop-through-ienumerable-in-batches
        // Take items in batches from an enumerable
        // Usage:
        // foreach(IEnumerable<User> batch in users.Batch(1000)) { ... }
        //
        public static IEnumerable<IEnumerable<T>> Batch<T>(this IEnumerable<T> source, int size)
        {
            T[] bucket = null;
            var count = 0;

            foreach (var item in source)
            {
                if (bucket == null)
                    bucket = new T[size];

                bucket[count++] = item;

                if (count != size)
                    continue;

                yield return bucket.Select(x => x);

                bucket = null;
                count = 0;
            }

            // Return the last bucket with all remaining elements
            if (bucket != null && count > 0)
                yield return bucket.Take(count);
        }
    }
}
