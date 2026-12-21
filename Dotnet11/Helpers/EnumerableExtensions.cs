using System;
using System.Collections.Generic;
using System.Linq;

namespace Dotnet11.Helpers;

public static class EnumerableExtensions
{
    extension<TSource>(IEnumerable<TSource> source)
    {
        public bool IsEmpty => !source.Any();

        public IEnumerable<TSource> FindAll(Func<TSource, bool> predicate) => source.Where(predicate);
    }

    extension<TSource>(IEnumerable<TSource>)
    {
        public static IEnumerable<TSource> Combine(IEnumerable<TSource> first, IEnumerable<TSource> second) 
        {
            return first.Concat(second);
        }

        public static IEnumerable<TSource> Empty => [];

        public static IEnumerable<int> Filled => [1, 2, 3];

        public static IEnumerable<TSource> operator + (IEnumerable<TSource> left, IEnumerable<TSource> right) => left.Concat(right);
    }
}
