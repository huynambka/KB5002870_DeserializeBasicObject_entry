using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.BuiltIn;

public static class ConversionFunctions
{
	[FunctionInfo("Converts a value to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string ToString(object value)
	{
		return value?.ToString();
	}

	[CLSCompliant(false)]
	[FunctionInfo("Converts a value to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string ToString(IConvertible value)
	{
		return value?.ToString(CultureInfo.InvariantCulture.NumberFormat);
	}

	[CLSCompliant(false)]
	[FunctionInfo("Converts a value to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string ToString(int? value)
	{
		return ToString((IConvertible)(object)value);
	}

	[CLSCompliant(false)]
	[FunctionInfo("Converts a value to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string ToString(int value)
	{
		return ToString((IConvertible)value);
	}

	[CLSCompliant(false)]
	[FunctionInfo("Converts a value to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string ToString(long? value)
	{
		return ToString((IConvertible)(object)value);
	}

	[CLSCompliant(false)]
	[FunctionInfo("Converts a value to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string ToString(long value)
	{
		return ToString((IConvertible)value);
	}

	[FunctionInfo("Converts a XElement to string.")]
	[Groups("Convert")]
	[Groups("String")]
	[Groups("Xml")]
	public static string XmlToString(XElement element)
	{
		return element?.ToString();
	}

	[FunctionInfo("Html encode a string.")]
	[Groups("String")]
	public static string HtmlEncode(string toConvert)
	{
		return HttpUtility.HtmlEncode(toConvert);
	}

	[FunctionInfo("Converts a string to XElement.")]
	[Groups("Convert")]
	[Groups("Xml")]
	public static XElement StringToXml(string input)
	{
		if (input == null)
		{
			return null;
		}
		return XElement.Parse(input);
	}

	[FunctionInfo("Evaluates an XPath expression over a XML document and returns the first selected node.")]
	[Groups("String")]
	[Groups("Xml")]
	public static XElement EvaluateXPathToNode(XElement node, string path)
	{
		if (node == null || path == null)
		{
			return null;
		}
		return node.XPathSelectElement(path);
	}

	[FunctionInfo("Evaluates an XPath expression over a XML document and returns the first selected node.")]
	[Groups("String")]
	[Groups("Xml")]
	public static string EvaluateXPath(XDocument document, string path)
	{
		if (document == null || path == null)
		{
			return null;
		}
		XPathNavigator xPathNavigator = document.CreateNavigator();
		return xPathNavigator.SelectSingleNode(path)?.ToString();
	}

	[FunctionInfo("Converts a DateTime to string.")]
	[Groups("Date")]
	[Groups("String")]
	public static string DateToString(DateTime? date)
	{
		if (!date.HasValue)
		{
			return null;
		}
		return date.ToString();
	}

	[FunctionInfo("Converts a field to an int.")]
	[Groups("Convert")]
	public static int? ToInt32(object value)
	{
		return ToNullableType<int>(value);
	}

	[FunctionInfo("Tries to convert a field to an int, returning null if conversion fails.")]
	[Groups("Convert")]
	public static int? TryToInt32(object value)
	{
		return TryToNullableType<int>(value);
	}

	[FunctionInfo("Converts a field to a long.")]
	[Groups("Convert")]
	public static long? ToInt64(object value)
	{
		return ToNullableType<long>(value);
	}

	[FunctionInfo("Tries to convert a field to an long, returning null if conversion fails.")]
	[Groups("Convert")]
	public static long? TryToInt64(object value)
	{
		return TryToNullableType<long>(value);
	}

	[FunctionInfo("Converts a field to a double.")]
	[Groups("Convert")]
	public static double? ToDouble(object value)
	{
		return ToNullableType<double>(value);
	}

	[FunctionInfo("Tries to convert a field to a double, returning null if conversion fails.")]
	[Groups("Convert")]
	public static double? TryToDouble(object value)
	{
		return TryToNullableType<double>(value);
	}

	[FunctionInfo("Converts a field to a decimal.")]
	[Groups("Convert")]
	public static decimal? ToDecimal(object value)
	{
		return ToNullableType<decimal>(value);
	}

	[FunctionInfo("Tries to convert a field to a decimal, returning null if conversion fails.")]
	[Groups("Convert")]
	public static decimal? TryToDecimal(object value)
	{
		return TryToNullableType<decimal>(value);
	}

	[FunctionInfo("Converts a field to a bool.")]
	[Groups("Convert")]
	public static bool? ToBoolean(object value)
	{
		return ToNullableType<bool>(value);
	}

	[FunctionInfo("Tries to convert a field to a bool, returning null if conversion fails.")]
	[Groups("Convert")]
	public static bool? TryToBool(object value)
	{
		return TryToNullableType<bool>(value);
	}

	[FunctionInfo("Converts a field to a DateTime.")]
	[Groups("Convert")]
	public static DateTime? ToDateTime(object value)
	{
		return ToNullableType<DateTime>(value);
	}

	[FunctionInfo("Tries to convert a field to a DateTime, returning null if conversion fails.")]
	[Groups("Convert")]
	public static DateTime? TryToDateTime(object value)
	{
		return TryToNullableType<DateTime>(value);
	}

	[FunctionInfo("Converts a field to a Guid.")]
	[Groups("Convert")]
	public static Guid? ToGuid(string value)
	{
		if (value == null)
		{
			return null;
		}
		if (!Guid.TryParse(value, out var result))
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Cannot convert value '{0}' of type {1} to a value of type {2}", new object[3]
			{
				value,
				value.GetType().Name,
				typeof(Guid).Name
			});
			throw new InvalidCastException(text + value.ToString());
		}
		return result;
	}

	[FunctionInfo("Converts a field to a Guid.")]
	[Groups("Convert")]
	public static Guid? ToGuidFromObject(object value)
	{
		if (value == null)
		{
			return null;
		}
		return (value as Guid?) ?? ToGuid(value.ToString());
	}

	[FunctionInfo("Tries to convert a field to a Guid, returning null if conversion fails.")]
	[Groups("Convert")]
	public static Guid? TryToGuid(string value)
	{
		if (value == null)
		{
			return null;
		}
		if (!Guid.TryParse(value, out var result))
		{
			return null;
		}
		return result;
	}

	[FunctionInfo("Converts a field to Xml.")]
	[Groups("Convert")]
	public static XElement ToXml(object value)
	{
		return ToType<XElement>(value);
	}

	[FunctionInfo("Tries to convert a field to Xml, returning null if conversion fails.")]
	[Groups("Convert")]
	public static XElement TryToXml(object value)
	{
		return TryToType<XElement>(value);
	}

	[FunctionInfo("Converts a field to Blob.")]
	[Groups("Convert")]
	public static byte[] ToBlob(object value)
	{
		return ToType<byte[]>(value);
	}

	[FunctionInfo("Converts a string to a Blob.")]
	[Groups("Convert")]
	public static byte[] ToBlob(string value, string encoding)
	{
		if (value == null || string.IsNullOrEmpty(encoding))
		{
			return null;
		}
		return Encoding.GetEncoding(encoding).GetBytes(value);
	}

	[FunctionInfo("Converts a string to a Blob using the default encoding.")]
	[Groups("Convert")]
	public static byte[] ToBlob(string value)
	{
		if (value == null)
		{
			return null;
		}
		return Encoding.Default.GetBytes(value);
	}

	[FunctionInfo("Tries to convert a field to Blob, returning null if conversion fails.")]
	[Groups("Convert")]
	public static byte[] TryToBlob(object value)
	{
		return TryToType<byte[]>(value);
	}

	[FunctionInfo("Converts a field to Stream.")]
	[Groups("Convert")]
	public static Stream ToStream(object value)
	{
		return ToType<Stream>(value);
	}

	[FunctionInfo("Tries to convert a field to a Stream, returning null if conversion fails.")]
	[Groups("Convert")]
	public static Stream TryToStream(object value)
	{
		return TryToType<Stream>(value);
	}

	private static T ToType<T>(object value) where T : class
	{
		if (value == null)
		{
			return null;
		}
		if (value is T result)
		{
			return result;
		}
		if (value is IConvertible value2)
		{
			return ToType<T>(value2);
		}
		string message = $"Cannot convert a value of type {value.GetType().Name} to a value of type {typeof(T).Name}";
		throw new InvalidCastException(message);
	}

	private static T TryToType<T>(object value) where T : class
	{
		try
		{
			return ToType<T>(value);
		}
		catch (InvalidCastException)
		{
			return null;
		}
	}

	private static T ToType<T>(IConvertible value) where T : class
	{
		if (value == null)
		{
			return null;
		}
		if (value is T result)
		{
			return result;
		}
		try
		{
			return (T)value.ToType(typeof(T), CultureInfo.InvariantCulture);
		}
		catch (FormatException innerException)
		{
			string message = $"Cannot convert a value of type {value.GetType().Name} to a value of type {typeof(T).Name}";
			throw new InvalidCastException(message, innerException);
		}
		catch (OverflowException innerException2)
		{
			string message2 = $"Convert value {value} of type {value.GetType().Name} to a value of type {typeof(T).Name} resulted in an overflow.";
			throw new InvalidCastException(message2, innerException2);
		}
	}

	private static T? TryToNullableType<T>(object value) where T : struct
	{
		try
		{
			return ToNullableType<T>(value);
		}
		catch (InvalidCastException)
		{
			return null;
		}
	}

	private static T? ToNullableType<T>(object value) where T : struct
	{
		if (value == null)
		{
			return null;
		}
		T? result = value as T?;
		if (result.HasValue)
		{
			return result;
		}
		if (value is IConvertible value2)
		{
			return ToNullableType<T>(value2);
		}
		string message = $"Cannot convert a value of type {value.GetType().Name} to a value of type {typeof(T).Name}";
		throw new InvalidCastException(message);
	}

	private static T? ToNullableType<T>(IConvertible value) where T : struct
	{
		if (value == null)
		{
			return null;
		}
		T? result = value as T?;
		if (result.HasValue)
		{
			return result;
		}
		try
		{
			return (T)value.ToType(typeof(T), CultureInfo.InvariantCulture);
		}
		catch (FormatException innerException)
		{
			string message = $"Cannot convert a value of type {value.GetType().Name} to a value of type {typeof(T).Name}";
			throw new InvalidCastException(message, innerException);
		}
		catch (OverflowException innerException2)
		{
			string message2 = $"Convert value {value} of type {value.GetType().Name} to a value of type {typeof(T).Name} resulted in an overflow.";
			throw new InvalidCastException(message2, innerException2);
		}
	}

	[FunctionInfo("Converts a value to a stream.")]
	[Groups("Convert")]
	public static Uri ToStream(string uriString)
	{
		if (uriString == null)
		{
			return null;
		}
		return new Uri(uriString);
	}

	[FunctionInfo("Converts a Unicode string literal to a string.")]
	[Groups("Convert")]
	[Groups("String")]
	public static string LiteralToString(string value)
	{
		if (value == null)
		{
			return null;
		}
		StringBuilder stringBuilder = null;
		int num = 0;
		int num2 = 0;
		while (num + 4 < value.Length)
		{
			int result2;
			if (value[num] == 'U' && value[num + 1] == '+')
			{
				int num3 = value.IndexOf(' ', num);
				num3 = ((num3 == -1) ? value.Length : num3);
				if (int.TryParse(value.Substring(num + 2, num3 - num - 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat, out var result))
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(value, 0, num2, value.Length);
					}
					if (result > 65535)
					{
						stringBuilder.Append(char.ConvertFromUtf32(result));
					}
					else
					{
						stringBuilder.Append((char)result);
					}
					num = num3 + 1;
					continue;
				}
			}
			else if (value[num] == '\\' && value[num + 1] == 'u' && int.TryParse(value.Substring(num + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture.NumberFormat, out result2))
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(value, 0, num2, value.Length);
				}
				if (result2 > 65535)
				{
					stringBuilder.Append(char.ConvertFromUtf32(result2));
				}
				else
				{
					stringBuilder.Append((char)result2);
				}
				num += 6;
				continue;
			}
			stringBuilder?.Append(value[num]);
			num++;
			num2++;
		}
		if (stringBuilder == null)
		{
			return value;
		}
		if (num < value.Length)
		{
			stringBuilder.Append(value, num, value.Length - num);
		}
		return stringBuilder.ToString();
	}

	[FunctionInfo("Converts a Base64 encoded string literal to a blob.")]
	[Groups("Convert")]
	public static byte[] Base64EncodedStringToBlob(string value)
	{
		if (value == null)
		{
			return null;
		}
		return Convert.FromBase64String(value);
	}
}
