using System.ComponentModel.DataAnnotations;
using System.Data.Linq;
using System.Globalization;
using System.Web.Http;
using System.Web.OData.Properties;
using System.Xml.Linq;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter;

internal static class EdmPrimitiveHelpers
{
	public static object ConvertPrimitiveValue(object value, Type type)
	{
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		if (value.GetType() == type || value.GetType() == Nullable.GetUnderlyingType(type))
		{
			return value;
		}
		string text = value as string;
		if (type == typeof(char))
		{
			if (text == null || text.Length != 1)
			{
				throw new ValidationException(Error.Format(SRResources.PropertyMustBeStringLengthOne));
			}
			return text[0];
		}
		if (type == typeof(char?))
		{
			if (text == null || text.Length > 1)
			{
				throw new ValidationException(Error.Format(SRResources.PropertyMustBeStringMaxLengthOne));
			}
			return (text.Length > 0) ? new char?(text[0]) : ((char?)null);
		}
		if (type == typeof(char[]))
		{
			if (text == null)
			{
				throw new ValidationException(Error.Format(SRResources.PropertyMustBeString));
			}
			return text.ToCharArray();
		}
		if (type == typeof(Binary))
		{
			return new Binary((byte[])value);
		}
		if (type == typeof(XElement))
		{
			if (text == null)
			{
				throw new ValidationException(Error.Format(SRResources.PropertyMustBeString));
			}
			return XElement.Parse(text);
		}
		type = Nullable.GetUnderlyingType(type) ?? type;
		if (type.IsEnum)
		{
			if (text == null)
			{
				throw new ValidationException(Error.Format(SRResources.PropertyMustBeString));
			}
			return Enum.Parse(type, text);
		}
		if (type == typeof(DateTime))
		{
			if (value is DateTimeOffset dateTimeOffset)
			{
				TimeZoneInfo timeZone = TimeZoneInfoHelper.TimeZone;
				return TimeZoneInfo.ConvertTime(dateTimeOffset, timeZone).DateTime;
			}
			if (value is Date val)
			{
				return Date.op_Implicit(val);
			}
			throw new ValidationException(Error.Format(SRResources.PropertyMustBeDateTimeOffsetOrDate));
		}
		if (type == typeof(TimeSpan))
		{
			if (value is TimeOfDay val2)
			{
				return TimeOfDay.op_Implicit(val2);
			}
			throw new ValidationException(Error.Format(SRResources.PropertyMustBeTimeOfDay));
		}
		return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
	}
}
