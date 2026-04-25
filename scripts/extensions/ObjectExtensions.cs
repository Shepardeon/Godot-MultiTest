using System;
using System.Linq;

namespace MultiTest.scripts.extensions;

public static class ObjectExtensions
{
    public static T MergeWith<T>(this T target, T? source) where T : class
    {
        if (source == null)
        {
            return target;
        }

        Type t = typeof(T);
        var properties = t.GetProperties().Where(prop => prop.CanRead && prop.CanWrite);

        foreach (var prop in properties)
        {
            var sourceValue = prop.GetValue(source, null);
            if (sourceValue != null)
            {
                prop.SetValue(target, sourceValue);
            }
        }

        return target;
    }
}
