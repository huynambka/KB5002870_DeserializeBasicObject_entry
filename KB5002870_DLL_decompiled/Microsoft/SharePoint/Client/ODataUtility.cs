using System;
using System.Data.Services.Providers;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.Client;

internal static class ODataUtility
{
	internal const string DataTableTypeName = "SP.SimpleDataTable";

	internal const string DataTableTypePropertyRows = "Rows";

	internal const string DataRowTypeName = "SP.SimpleDataRow";

	internal const string DataRowTypePropertyCells = "Cells";

	internal const string DictionaryEntryTypeName = "SP.KeyValue";

	internal const string DictionaryEntryTypePropertyKey = "Key";

	internal const string DictionaryEntryTypePropertyValue = "Value";

	internal const string DictionaryEntryTypePropertyValueType = "ValueType";

	internal const string NullTypeName = "Null";

	internal static byte[] ParseHexBinary(string value)
	{
		if (value.Length % 2 != 0)
		{
			throw Utility.GetArgumentException("value");
		}
		byte[] array = new byte[value.Length / 2];
		for (int i = 0; i < value.Length; i += 2)
		{
			array[i % 2] = (byte)(Hex(value[i]) * 16 + Hex(value[i + 1]));
		}
		return array;
	}

	private static int Hex(char ch)
	{
		if (ch >= '0' && ch <= '9')
		{
			return ch - 48;
		}
		if (ch >= 'a' && ch <= 'f')
		{
			return ch - 97 + 10;
		}
		if (ch >= 'A' && ch <= 'F')
		{
			return ch - 65 + 10;
		}
		throw Utility.GetArgumentException("ch");
	}

	internal static string EncodeLiteral(string value)
	{
		if (value == null)
		{
			return "null";
		}
		return "'" + value.Replace("'", "''") + "'";
	}

	internal static string EncodeLiteral(Guid value)
	{
		return "guid'" + value.ToString("D") + "'";
	}

	internal static string EncodeLiteral(int value)
	{
		return value.ToString(CultureInfo.InvariantCulture);
	}

	internal static bool IsScalarProperty(PropertyInformation propInfo)
	{
		if (propInfo.PropertyODataType != ODataType.Primitive && propInfo.PropertyODataType != ODataType.ComplexType)
		{
			return propInfo.PropertyODataType == ODataType.MultiValue;
		}
		return true;
	}

	internal static bool IsSupportedParameter(ParameterInformation parInfo, bool allowStream)
	{
		if (parInfo != null)
		{
			if (parInfo.ParameterODataType != ODataType.Primitive && parInfo.ParameterODataType != ODataType.ComplexType && parInfo.ParameterODataType != ODataType.MultiValue)
			{
				if (parInfo.ParameterType == typeof(Stream))
				{
					return allowStream;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static ResourceType GetPrimitiveResourceType(Type type)
	{
		if (type.IsEnum)
		{
			type = type.GetEnumUnderlyingType();
		}
		if (type == typeof(ushort))
		{
			type = typeof(int);
		}
		else if (type == typeof(uint))
		{
			type = typeof(long);
		}
		else if (type == typeof(ulong))
		{
			type = typeof(long);
		}
		return ResourceType.GetPrimitiveResourceType(type);
	}

	internal static string GetPrimitiveResourceTypeName(Type type)
	{
		ResourceType primitiveResourceType = GetPrimitiveResourceType(type);
		return primitiveResourceType.FullName;
	}

	internal static string GetGlobalFunctionImportName(string funcName)
	{
		return funcName.Replace(".", "_");
	}

	internal static string GetNamespaceFromGlobalFunctionImportName(string functionImportName)
	{
		string fullName = functionImportName.Replace('_', '.');
		Utility.SplitName(fullName, out var namespaceName, out var _);
		return namespaceName;
	}

	internal static string NormalizePropertyName(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in name)
		{
			if (c == '_' || !char.IsLetterOrDigit(c))
			{
				stringBuilder.Append("_x");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0:x4}", new object[1] { (int)c });
				stringBuilder.Append("_");
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		if (stringBuilder[0] == '_')
		{
			stringBuilder.Insert(0, "OData_");
		}
		return stringBuilder.ToString();
	}

	public static bool IsODataPrimitive(Type type)
	{
		if (!type.IsPrimitive && !type.IsEnum && !(type == typeof(byte[])) && !(type == typeof(string)) && !(type == typeof(decimal)) && !(type == typeof(DateTime)) && !(type == typeof(DateTimeOffset)) && !(type == typeof(TimeSpan)) && !(type == typeof(Uri)))
		{
			return type == typeof(Guid);
		}
		return true;
	}
}
