using System;
using System.Globalization;

namespace Microsoft.OData.Edm;

internal class DefaultPrimitiveValueConverter : IPrimitiveValueConverter
{
	internal static readonly IPrimitiveValueConverter Instance = new DefaultPrimitiveValueConverter();

	private DefaultPrimitiveValueConverter()
	{
	}

	public object ConvertToUnderlyingType(object value)
	{
		if (value is ushort)
		{
			return Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		if (value is uint)
		{
			return Convert.ToInt64(value, CultureInfo.InvariantCulture);
		}
		if (value is ulong)
		{
			return Convert.ToDecimal(value, CultureInfo.InvariantCulture);
		}
		return value;
	}

	public object ConvertFromUnderlyingType(object value)
	{
		if (value is int)
		{
			return Convert.ToUInt16(value, CultureInfo.InvariantCulture);
		}
		if (value is long)
		{
			return Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
		if (value is decimal)
		{
			return Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
		return value;
	}
}
