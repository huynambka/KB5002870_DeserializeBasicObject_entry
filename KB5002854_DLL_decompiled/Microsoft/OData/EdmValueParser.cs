using System;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal static class EdmValueParser
{
	internal static readonly Regex DayTimeDurationValidator = PlatformHelper.CreateCompiled("^[^YM]*[DT].*$", RegexOptions.Singleline);

	internal static TimeSpan ParseDuration(string value)
	{
		if (value == null || !DayTimeDurationValidator.IsMatch(value))
		{
			throw new FormatException(Strings.ValueParser_InvalidDuration(value));
		}
		return XmlConvert.ToTimeSpan(value);
	}

	internal static bool TryParseBinary(string value, out byte[] result)
	{
		if (value.Length % 2 != 0)
		{
			result = null;
			return false;
		}
		result = new byte[value.Length >> 1];
		int num;
		for (num = 0; num < value.Length; num++)
		{
			if (!TryParseCharAsBinary(value[num], out var b))
			{
				result = null;
				return false;
			}
			if (!TryParseCharAsBinary(value[++num], out var b2))
			{
				result = null;
				return false;
			}
			result[num >> 1] = (byte)((b << 4) | b2);
		}
		return true;
	}

	internal static bool TryParseBool(string value, out bool? result)
	{
		switch (value.Length)
		{
		case 4:
			if ((value[0] == 't' || value[0] == 'T') && (value[1] == 'r' || value[1] == 'R') && (value[2] == 'u' || value[2] == 'U') && (value[3] == 'e' || value[3] == 'E'))
			{
				result = true;
				return true;
			}
			break;
		case 5:
			if ((value[0] == 'f' || value[0] == 'F') && (value[1] == 'a' || value[1] == 'A') && (value[2] == 'l' || value[2] == 'L') && (value[3] == 's' || value[3] == 'S') && (value[4] == 'e' || value[4] == 'E'))
			{
				result = false;
				return true;
			}
			break;
		case 1:
			switch (value[0])
			{
			case '1':
				result = true;
				return true;
			case '0':
				result = false;
				return true;
			}
			break;
		}
		result = null;
		return false;
	}

	internal static bool TryParseDuration(string value, out TimeSpan? result)
	{
		try
		{
			result = ParseDuration(value);
			return true;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
		catch (OverflowException)
		{
			result = null;
			return false;
		}
	}

	internal static bool TryParseDateTimeOffset(string value, out DateTimeOffset? result)
	{
		try
		{
			result = PlatformHelper.ConvertStringToDateTimeOffset(value);
			return true;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
		catch (ArgumentOutOfRangeException)
		{
			result = null;
			return false;
		}
	}

	internal static bool TryParseInt(string value, out int? result)
	{
		try
		{
			result = XmlConvert.ToInt32(value);
			return true;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
		catch (OverflowException)
		{
			result = null;
			return false;
		}
	}

	internal static bool TryParseLong(string value, out long? result)
	{
		try
		{
			result = XmlConvert.ToInt64(value);
			return true;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
		catch (OverflowException)
		{
			result = null;
			return false;
		}
	}

	internal static bool TryParseDecimal(string value, out decimal? result)
	{
		try
		{
			result = XmlConvert.ToDecimal(value);
			return true;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
		catch (OverflowException)
		{
			result = null;
			return false;
		}
	}

	internal static bool TryParseFloat(string value, out double? result)
	{
		try
		{
			result = XmlConvert.ToDouble(value);
			return true;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
		catch (OverflowException)
		{
			result = null;
			return false;
		}
	}

	internal static bool TryParseGuid(string value, out Guid? result)
	{
		try
		{
			result = XmlConvert.ToGuid(value);
			return true;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
	}

	internal static bool TryParseDate(string value, out Date? result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			result = PlatformHelper.ConvertStringToDate(value);
			return true;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
	}

	internal static bool TryParseTimeOfDay(string value, out TimeOfDay? result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			result = PlatformHelper.ConvertStringToTimeOfDay(value);
			return true;
		}
		catch (FormatException)
		{
			result = null;
			return false;
		}
	}

	private static bool TryParseCharAsBinary(char c, out byte b)
	{
		uint num = (uint)(c - 48);
		if (num >= 0 && num <= 9)
		{
			b = (byte)num;
			return true;
		}
		num = (uint)(c - 65);
		if (num < 0 || num > 5)
		{
			num = (uint)(c - 97);
		}
		if (num >= 0 && num <= 5)
		{
			b = (byte)(num + 10);
			return true;
		}
		b = 0;
		return false;
	}
}
