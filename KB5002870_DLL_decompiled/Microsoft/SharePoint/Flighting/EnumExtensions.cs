using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.Flighting;

internal static class EnumExtensions
{
	private static class EnumStrings<T>
	{
		private static Dictionary<int, string> stringDictionary;

		static EnumStrings()
		{
			if (!typeof(T).IsEnum)
			{
				throw new Exception("Generic type must be an enumeration.");
			}
			stringDictionary = new Dictionary<int, string>();
			foreach (Enum value in Enum.GetValues(typeof(T)))
			{
				int key = ((IConvertible)value).ToInt32((IFormatProvider)CultureInfo.InvariantCulture);
				if (!stringDictionary.ContainsKey(key))
				{
					stringDictionary.Add(key, value.ToString());
				}
			}
		}

		public static string GetEnumString(int value)
		{
			string value2 = null;
			stringDictionary.TryGetValue(value, out value2);
			return value2;
		}
	}

	public static string FastToString(this ExpFeatureId featureId)
	{
		return EnumStrings<ExpFeatureId>.GetEnumString((int)featureId);
	}
}
