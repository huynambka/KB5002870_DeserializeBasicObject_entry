using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class DotNetFrameworkExtensionMethods
{
	private static class EnumStrings<T>
	{
		private static Dictionary<T, string> _stringDictionary;

		private static Dictionary<T, string> StringDictionary
		{
			get
			{
				if (_stringDictionary == null)
				{
					Type typeFromHandle = typeof(T);
					if (!typeFromHandle.IsEnum)
					{
						throw new InvalidOperationException("Generic type must be an enumeration.");
					}
					Dictionary<T, string> dictionary = new Dictionary<T, string>();
					foreach (T value in Enum.GetValues(typeFromHandle))
					{
						if (!dictionary.ContainsKey(value))
						{
							dictionary.Add(value, value.ToString());
						}
					}
					_stringDictionary = dictionary;
				}
				return _stringDictionary;
			}
		}

		public static string GetEnumString(T value)
		{
			if (!StringDictionary.TryGetValue(value, out var value2))
			{
				return null;
			}
			return value2;
		}
	}

	internal static string ToBitString(this BitArray bitArray)
	{
		StringBuilder stringBuilder = new StringBuilder(bitArray.Count);
		foreach (bool item in bitArray)
		{
			stringBuilder.Append(item ? 1 : 0);
		}
		return stringBuilder.ToString();
	}

	public static string FastToString(this SharePointAuditOperation operation)
	{
		string text = null;
		text = EnumStrings<SharePointAuditOperation>.GetEnumString(operation);
		if (text == null)
		{
			ULS.SendTraceTag(17647809u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "FastToString failed. Falled back to regular ToString(). Operation: '{0}'.", operation);
			text = operation.ToString();
		}
		return text;
	}
}
