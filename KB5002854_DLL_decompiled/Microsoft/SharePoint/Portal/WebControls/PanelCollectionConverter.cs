using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Web.Script.Serialization;

namespace Microsoft.SharePoint.Portal.WebControls;

public class PanelCollectionConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (sourceType == typeof(string))
		{
			return true;
		}
		return base.CanConvertFrom(context, sourceType);
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value == null)
		{
			return new List<ProjectSummaryPanelConfig>();
		}
		if (value is string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return new List<ProjectSummaryPanelConfig>();
			}
			return new JavaScriptSerializer().Deserialize<List<ProjectSummaryPanelConfig>>(text);
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (destinationType == typeof(string))
		{
			return new JavaScriptSerializer().Serialize(value);
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}
}
