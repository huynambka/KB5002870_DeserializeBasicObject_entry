using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FilterValuePairCollectionTypeConverter : CollectionConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (!(sourceType == typeof(string)))
		{
			return base.CanConvertFrom(context, sourceType);
		}
		return true;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		object obj = null;
		if (value is string str)
		{
			FilterValuePair[] array = FilterValues.StringToPairs(str);
			return (array == null) ? new FilterValuePairCollection() : new FilterValuePairCollection(array);
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if (!(destinationType == typeof(string)))
		{
			return base.CanConvertTo(context, destinationType);
		}
		return true;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		object obj = null;
		if (destinationType == typeof(string) && value != null)
		{
			FilterValuePairCollection pairs = value as FilterValuePairCollection;
			return FilterValues.PairsToString(pairs);
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
