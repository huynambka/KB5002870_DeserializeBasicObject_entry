using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class DataBoundFieldHelpers
{
	public const bool HtmlEncode = true;

	public const bool NoEncode = false;

	public static PropertyInfo GetPropertyInfo(PropertyInfo[] properties, string propertyName)
	{
		if (properties == null || string.IsNullOrEmpty(propertyName))
		{
			return null;
		}
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (string.Compare(propertyInfo.Name, propertyName, ignoreCase: true, CultureInfo.CurrentCulture) == 0)
			{
				return propertyInfo;
			}
		}
		return null;
	}

	public static PropertyDescriptor GetProperty(PropertyDescriptorCollection properties, string fieldName, bool isDesignMode)
	{
		if (string.IsNullOrEmpty(fieldName))
		{
			return null;
		}
		PropertyDescriptor propertyDescriptor = properties.Find(fieldName, ignoreCase: true);
		if (propertyDescriptor == null && !isDesignMode)
		{
			throw new InvalidOperationException("Field not found: " + fieldName);
		}
		return propertyDescriptor;
	}

	public static PropertyDescriptor[] GetProperties(PropertyDescriptorCollection properties, string[] fieldNames, bool isDesignMode)
	{
		if (fieldNames == null || fieldNames.Length <= 0)
		{
			return new PropertyDescriptor[0];
		}
		ArrayList arrayList = new ArrayList(fieldNames.Length);
		foreach (string fieldName in fieldNames)
		{
			PropertyDescriptor property = GetProperty(properties, fieldName, isDesignMode);
			if (property != null)
			{
				arrayList.Add(property);
			}
		}
		return (PropertyDescriptor[])arrayList.ToArray(typeof(PropertyDescriptor));
	}

	public static Dictionary<string, PropertyDescriptor> GetProperties(PropertyDescriptorCollection properties, Dictionary<string, string>.ValueCollection fieldNames, bool isDesignMode)
	{
		if (fieldNames != null && fieldNames.Count > 0)
		{
			Dictionary<string, PropertyDescriptor> dictionary = new Dictionary<string, PropertyDescriptor>(fieldNames.Count);
			{
				foreach (string fieldName in fieldNames)
				{
					dictionary.Add(fieldName, GetProperty(properties, fieldName, isDesignMode));
				}
				return dictionary;
			}
		}
		return new Dictionary<string, PropertyDescriptor>(0);
	}

	public static PropertyDescriptor[] GetProperties(PropertyDescriptorCollection properties, string fieldNames, bool isDesignMode)
	{
		if (!string.IsNullOrEmpty(fieldNames))
		{
			string[] fieldNames2 = SplitFieldNames(fieldNames);
			return GetProperties(properties, fieldNames2, isDesignMode);
		}
		return new PropertyDescriptor[0];
	}

	public static string GetPropertyValue(object container, string propertyName, string designTimeDefaultValue, bool isDesignMode, bool htmlEncode)
	{
		if (container == null || propertyName == null)
		{
			return designTimeDefaultValue;
		}
		string text = string.Empty;
		bool flag = false;
		object propertyValue = DataBinder.GetPropertyValue(container, propertyName);
		if (propertyValue != null)
		{
			if (container is SPDataSourceViewResultItem { ResultItem: not null } sPDataSourceViewResultItem && sPDataSourceViewResultItem.ResultItem is SPListItem && !SPDataSource.IsSystemPropertyName(propertyName))
			{
				SPListItem sPListItem = sPDataSourceViewResultItem.ResultItem as SPListItem;
				if (htmlEncode)
				{
					text = sPListItem.GetFormattedValue(propertyName);
					flag = true;
				}
				else
				{
					text = sPListItem.GetValue(propertyName).ToString();
				}
			}
			else
			{
				text = propertyValue.ToString();
			}
		}
		if (isDesignMode && string.IsNullOrEmpty(text))
		{
			text = designTimeDefaultValue;
		}
		if (text == null)
		{
			text = string.Empty;
		}
		if (htmlEncode && !flag)
		{
			text = SPHttpUtility.HtmlEncode(text);
			flag = true;
		}
		return text;
	}

	public static string[] GetPropertyValues(object container, PropertyDescriptor[] properties, bool isDesignMode, bool htmlEncode)
	{
		if (properties == null || properties.Length <= 0)
		{
			return new string[0];
		}
		string[] array = new string[properties.Length];
		for (int i = 0; i < properties.Length; i++)
		{
			array[i] = GetPropertyValue(container, properties[i].Name, string.Empty, isDesignMode, htmlEncode);
		}
		return array;
	}

	public static string GetFormattedPropertyValues(object dataItem, PropertyDescriptor[] propertyDescriptors, string format, string defaultValue, bool isDesignMode, bool htmlEncode)
	{
		if (string.IsNullOrEmpty(format))
		{
			format = "{0}";
		}
		string text = string.Empty;
		if (propertyDescriptors.Length > 0)
		{
			text = string.Format(CultureInfo.InvariantCulture, format, GetPropertyValues(dataItem, propertyDescriptors, isDesignMode, htmlEncode));
		}
		if (isDesignMode && string.IsNullOrEmpty(text))
		{
			text = defaultValue;
		}
		if (text == null)
		{
			text = string.Empty;
		}
		return text;
	}

	public static string GetConcatenatedPropertyValues(object dataItem, PropertyDescriptor[] propertyDescriptors, string delimiter, string defaultValue, bool isDesignMode, bool htmlEncode)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		if (propertyDescriptors.Length > 0)
		{
			string[] propertyValues = GetPropertyValues(dataItem, propertyDescriptors, isDesignMode, htmlEncode);
			string[] array = propertyValues;
			foreach (string value in array)
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(delimiter);
					}
					stringBuilder.Append(value);
				}
			}
		}
		if (isDesignMode && stringBuilder.Length <= 0)
		{
			stringBuilder.Append(defaultValue);
		}
		return stringBuilder.ToString();
	}

	public static string[] SplitFieldNames(string fieldNameList)
	{
		string[] array = fieldNameList.Split(Menu.AttributeListDelimiter);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = array[i].Trim();
		}
		return array;
	}
}
