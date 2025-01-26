using System.Collections.Generic;
using UnityEngine;
using UdonSharp;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;

namespace AdvancedStringLoader.Utilities
{
    public static class StringParser
    {
        public static Dictionary<string, string> ParseToDictionary(string input, 
            string mainDelimiter = "|", 
            string keyValueDelimiter = ":")
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            
            string[] entries = input.Split(new[] { mainDelimiter }, 
                System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string entry in entries)
            {
                string[] parts = entry.Split(new[] { keyValueDelimiter }, 2, 
                    System.StringSplitOptions.RemoveEmptyEntries);
                
                if (parts.Length == 2)
                {
                    result[parts[0].Trim()] = parts[1].Trim();
                }
            }

            return result;
        }

        public static T ParseToObject<T>(string data, string delimiter = ",") where T : new()
        {
            T obj = new T();
            string[] values = data.Split(new[] { delimiter }, 
                System.StringSplitOptions.RemoveEmptyEntries);

            var fields = typeof(T).GetFields();
            for (int i = 0; i < Mathf.Min(values.Length, fields.Length); i++)
            {
                try
                {
                    object convertedValue = TypeConverter.ConvertAuto(values[i]);
                    fields[i].SetValue(obj, convertedValue);
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Failed to parse {values[i]} to {fields[i].FieldType}: {e}");
                }
            }

            return obj;
        }

        public static Vector3 ParseVector3(string vectorString, 
            char delimiter = ',', 
            string wrapper = "()") // Changed to string type
        {
            char[] wrapperChars = wrapper.ToCharArray();
            string cleanString = vectorString.Trim(wrapperChars);
            string[] components = cleanString.Split(delimiter);
            
            Vector3 result = Vector3.zero;
            if (components.Length >= 3)
            {
                float.TryParse(components[0], out result.x);
                float.TryParse(components[1], out result.y);
                float.TryParse(components[2], out result.z);
            }
            return result;
        }

        public static Color ParseColor(string colorString)
        {
            if (ColorUtility.TryParseHtmlString(colorString, out Color color))
                return color;
            
            return Color.white;
        }
    }
}