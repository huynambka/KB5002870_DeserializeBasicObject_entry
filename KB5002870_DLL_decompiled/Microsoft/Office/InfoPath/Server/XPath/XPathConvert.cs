using System;
using System.Globalization;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal class XPathConvert
{
	private XPathConvert()
	{
	}

	internal static double ToXPathDouble(object s)
	{
		try
		{
			switch (Type.GetTypeCode(s.GetType()))
			{
			case TypeCode.String:
			{
				string text = ((string)s).TrimStart();
				if (text.Length != 0 && text[0] != '+')
				{
					if (double.TryParse(text, NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo, out var result))
					{
						return result;
					}
					return double.NaN;
				}
				return double.NaN;
			}
			case TypeCode.Double:
				return (double)s;
			case TypeCode.Boolean:
				return ((bool)s) ? 1.0 : 0.0;
			default:
				return Convert.ToDouble(s, NumberFormatInfo.InvariantInfo);
			}
		}
		catch (FormatException)
		{
			return double.NaN;
		}
		catch (OverflowException)
		{
			return double.NaN;
		}
		catch (ArgumentNullException)
		{
			return double.NaN;
		}
	}

	internal static string ToXPathString(object value)
	{
		switch (Type.GetTypeCode(value.GetType()))
		{
		case TypeCode.Double:
			return ((double)value).ToString("R", NumberFormatInfo.InvariantInfo);
		case TypeCode.Boolean:
			if (!(bool)value)
			{
				return "false";
			}
			return "true";
		default:
			return Convert.ToString(value, NumberFormatInfo.InvariantInfo);
		}
	}
}
