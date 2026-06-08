using System;
using System.Globalization;

namespace Cobalt;

public struct ByteSize
{
	private readonly ulong _size;

	private readonly bool _negative;

	public ByteSize(ulong size)
	{
		_size = size;
		_negative = false;
	}

	public ByteSize(long size)
	{
		_size = checked((ulong)Math.Abs(size));
		_negative = size < 0;
	}

	public ByteSize(double size)
	{
		_size = checked((ulong)Math.Abs(size));
		_negative = size < 0.0;
	}

	public override string ToString()
	{
		NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
		numberFormatInfo.NumberDecimalDigits = 0;
		NumberFormatInfo numberFormatInfo2 = numberFormatInfo;
		if (_size >> 30 != 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0:0.00} GB", new object[1] { 1.0 * (double)_size / 1073741824.0 });
		}
		if (_size >> 20 != 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0:0.00} MB", new object[1] { 1.0 * (double)_size / 1048576.0 });
		}
		if (_size >> 10 != 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0:0.00} KB", new object[1] { 1.0 * (double)_size / 1024.0 });
		}
		if (_negative)
		{
			return "-" + _size.ToString("#,##0 bytes", numberFormatInfo2);
		}
		return _size.ToString("#,##0 bytes", numberFormatInfo2);
	}
}
