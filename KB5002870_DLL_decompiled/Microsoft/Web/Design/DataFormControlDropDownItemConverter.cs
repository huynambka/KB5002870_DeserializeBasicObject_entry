using System;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Web.Design;

internal sealed class DataFormControlDropDownItemConverter : TypeConverter
{
	public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
	{
		return true;
	}

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
	{
		return true;
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if (context != null && context.Instance != null && destinationType == typeof(string))
		{
			return true;
		}
		return base.CanConvertTo(context, destinationType);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (context != null && context.Instance != null && destinationType == typeof(string) && value is DataFormDropDownItem)
		{
			DataFormDropDownItem dataFormDropDownItem = (DataFormDropDownItem)value;
			return dataFormDropDownItem.GetDisplayName();
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
