using System;
using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.Office.Server.Search.WebControls;

internal class DataBindingControlUtilities
{
	public static PropertyDescriptor GetProperty(PropertyDescriptorCollection properties, string fieldName)
	{
		if (string.IsNullOrEmpty(fieldName))
		{
			return null;
		}
		PropertyDescriptor propertyDescriptor = properties.Find(fieldName, ignoreCase: true);
		if (propertyDescriptor == null)
		{
			throw new InvalidOperationException("Field not found: " + fieldName);
		}
		return propertyDescriptor;
	}

	public static string GetPropertyValue(object container, string propertyName)
	{
		if (container == null || propertyName == null)
		{
			return string.Empty;
		}
		string text = string.Empty;
		object propertyValue = DataBinder.GetPropertyValue(container, propertyName);
		if (propertyValue != null)
		{
			text = propertyValue.ToString();
		}
		if (text == null)
		{
			text = string.Empty;
		}
		return text;
	}
}
