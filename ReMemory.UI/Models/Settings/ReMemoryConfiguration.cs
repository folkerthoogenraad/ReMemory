using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Vulkan;

namespace ReMemory.UI.Models.Settings;

public class ReMemoryConfiguration
{
    private static Dictionary<string, string> _configurationRawValues = new();
    private static Dictionary<string, object> _configurationConvertedValues = new();

    public static T GetValue<T>(string key, Func<string, T> converter, T fallback)
    {
        if (_configurationConvertedValues.TryGetValue(key, out var value))
        {
            if (value is not T t)
            {
                throw new InvalidOperationException($"Trying to convert settings value ('{key}') more than once into different types. Current type is {value.GetType().Name}, requested is {typeof(T).Name}.");
            }
            
            return t;
        }

        if (_configurationRawValues.TryGetValue(key, out var rawValue))
        {
            var converted = converter(rawValue);
            
            _configurationConvertedValues.Add(key, converted!);
            
            return converted;
        }
        
        return fallback;
    }

    public static T GetValue<T>(string key, T fallback) where T : IParsable<T>
    {
        return GetValue(key, static x => T.Parse(x, CultureInfo.InvariantCulture), fallback);
    }
    
    public static void SetRawValue(string key, string value)
    {
        _configurationRawValues[key] = value;
    }
    
    public static string? GetRawValue(string key)
    {
        return _configurationRawValues.GetValueOrDefault(key);
    }
}