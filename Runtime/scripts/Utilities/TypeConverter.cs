using UnityEngine;

namespace AdvancedStringLoader.Utilities
{
    public static class TypeConverter
    {
        public static string ConvertAuto(string value)
        {
            if (bool.TryParse(value, out bool boolResult)) return boolResult.ToString();
            if (int.TryParse(value, out int intResult)) return intResult.ToString();
            if (float.TryParse(value, out float floatResult)) return floatResult.ToString("F2");
            if (ColorUtility.TryParseHtmlString(value, out Color color)) return ColorUtility.ToHtmlStringRGBA(color);
            return value;
        }

        public static T Convert<T>(string value)
        {
            try
            {
                if (typeof(T) == typeof(Color))
                    return (T)(object)ParseColor(value);
                
                return (T)System.Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                Debug.LogError($"Conversion failed for value: {value}");
                return default;
            }
        }

        private static Color ParseColor(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color color);
            return color;
        }
    }
}