using System;
using System.Globalization;

namespace Cobalt;

public class ValuesUnits
{
	public class Count : IValueFormatter, ICloneable
	{
		public string FormatValue(object value)
		{
			return value.ToString();
		}

		public object Clone()
		{
			return this;
		}
	}

	public class Bytes : IValueFormatter, ICloneable
	{
		public string FormatValue(object value)
		{
			ulong num = Convert.ToUInt64(value);
			NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
			numberFormatInfo.NumberDecimalDigits = 0;
			NumberFormatInfo numberFormatInfo2 = numberFormatInfo;
			if ((num & 0x3FFFFFFF) == 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} GB", new object[1] { num / 1073741824 });
			}
			if ((num & 0xFFFFF) == 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} MB", new object[1] { num / 1048576 });
			}
			if ((num & 0x3FF) == 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0} KB", new object[1] { num / 1024 });
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} bytes", new object[1] { num.ToString("N", numberFormatInfo2) });
		}

		public object Clone()
		{
			return this;
		}
	}
}
