using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002386 RID: 9094
	internal class DataBoundFieldHelpers
	{
		// Token: 0x06016413 RID: 91155 RVA: 0x00886D68 File Offset: 0x00884F68
		public static PropertyInfo GetPropertyInfo(PropertyInfo[] properties, string propertyName)
		{
			if (properties == null || string.IsNullOrEmpty(propertyName))
			{
				return null;
			}
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (string.Compare(propertyInfo.Name, propertyName, true, CultureInfo.CurrentCulture) == 0)
				{
					return propertyInfo;
				}
			}
			return null;
		}

		// Token: 0x06016414 RID: 91156 RVA: 0x00886DB4 File Offset: 0x00884FB4
		public static PropertyDescriptor GetProperty(PropertyDescriptorCollection properties, string fieldName, bool isDesignMode)
		{
			if (string.IsNullOrEmpty(fieldName))
			{
				return null;
			}
			PropertyDescriptor propertyDescriptor = properties.Find(fieldName, true);
			if (propertyDescriptor == null && !isDesignMode)
			{
				throw new InvalidOperationException("Field not found: " + fieldName);
			}
			return propertyDescriptor;
		}

		// Token: 0x06016415 RID: 91157 RVA: 0x00886DEC File Offset: 0x00884FEC
		public static PropertyDescriptor[] GetProperties(PropertyDescriptorCollection properties, string[] fieldNames, bool isDesignMode)
		{
			if (fieldNames == null || fieldNames.Length <= 0)
			{
				return new PropertyDescriptor[0];
			}
			ArrayList arrayList = new ArrayList(fieldNames.Length);
			foreach (string text in fieldNames)
			{
				PropertyDescriptor property = DataBoundFieldHelpers.GetProperty(properties, text, isDesignMode);
				if (property != null)
				{
					arrayList.Add(property);
				}
			}
			return (PropertyDescriptor[])arrayList.ToArray(typeof(PropertyDescriptor));
		}

		// Token: 0x06016416 RID: 91158 RVA: 0x00886E54 File Offset: 0x00885054
		public static Dictionary<string, PropertyDescriptor> GetProperties(PropertyDescriptorCollection properties, Dictionary<string, string>.ValueCollection fieldNames, bool isDesignMode)
		{
			if (fieldNames != null && fieldNames.Count > 0)
			{
				Dictionary<string, PropertyDescriptor> dictionary = new Dictionary<string, PropertyDescriptor>(fieldNames.Count);
				foreach (string text in fieldNames)
				{
					dictionary.Add(text, DataBoundFieldHelpers.GetProperty(properties, text, isDesignMode));
				}
				return dictionary;
			}
			return new Dictionary<string, PropertyDescriptor>(0);
		}

		// Token: 0x06016417 RID: 91159 RVA: 0x00886ECC File Offset: 0x008850CC
		public static PropertyDescriptor[] GetProperties(PropertyDescriptorCollection properties, string fieldNames, bool isDesignMode)
		{
			if (!string.IsNullOrEmpty(fieldNames))
			{
				string[] array = DataBoundFieldHelpers.SplitFieldNames(fieldNames);
				return DataBoundFieldHelpers.GetProperties(properties, array, isDesignMode);
			}
			return new PropertyDescriptor[0];
		}

		// Token: 0x06016418 RID: 91160 RVA: 0x00886EF8 File Offset: 0x008850F8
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
				SPDataSourceViewResultItem spdataSourceViewResultItem = container as SPDataSourceViewResultItem;
				if (spdataSourceViewResultItem != null && spdataSourceViewResultItem.ResultItem != null && spdataSourceViewResultItem.ResultItem is SPListItem && !SPDataSource.IsSystemPropertyName(propertyName))
				{
					SPListItem splistItem = spdataSourceViewResultItem.ResultItem as SPListItem;
					if (htmlEncode)
					{
						text = splistItem.GetFormattedValue(propertyName);
						flag = true;
					}
					else
					{
						text = splistItem.GetValue(propertyName).ToString();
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
			}
			return text;
		}

		// Token: 0x06016419 RID: 91161 RVA: 0x00886FA4 File Offset: 0x008851A4
		public static string[] GetPropertyValues(object container, PropertyDescriptor[] properties, bool isDesignMode, bool htmlEncode)
		{
			if (properties == null || properties.Length <= 0)
			{
				return new string[0];
			}
			string[] array = new string[properties.Length];
			for (int i = 0; i < properties.Length; i++)
			{
				array[i] = DataBoundFieldHelpers.GetPropertyValue(container, properties[i].Name, string.Empty, isDesignMode, htmlEncode);
			}
			return array;
		}

		// Token: 0x0601641A RID: 91162 RVA: 0x00886FF4 File Offset: 0x008851F4
		public static string GetFormattedPropertyValues(object dataItem, PropertyDescriptor[] propertyDescriptors, string format, string defaultValue, bool isDesignMode, bool htmlEncode)
		{
			if (string.IsNullOrEmpty(format))
			{
				format = "{0}";
			}
			string text = string.Empty;
			if (propertyDescriptors.Length > 0)
			{
				text = string.Format(CultureInfo.InvariantCulture, format, DataBoundFieldHelpers.GetPropertyValues(dataItem, propertyDescriptors, isDesignMode, htmlEncode));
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

		// Token: 0x0601641B RID: 91163 RVA: 0x0088704C File Offset: 0x0088524C
		public static string GetConcatenatedPropertyValues(object dataItem, PropertyDescriptor[] propertyDescriptors, string delimiter, string defaultValue, bool isDesignMode, bool htmlEncode)
		{
			StringBuilder stringBuilder = new StringBuilder(100);
			if (propertyDescriptors.Length > 0)
			{
				string[] propertyValues = DataBoundFieldHelpers.GetPropertyValues(dataItem, propertyDescriptors, isDesignMode, htmlEncode);
				foreach (string text in propertyValues)
				{
					if (!string.IsNullOrEmpty(text))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(delimiter);
						}
						stringBuilder.Append(text);
					}
				}
			}
			if (isDesignMode && stringBuilder.Length <= 0)
			{
				stringBuilder.Append(defaultValue);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601641C RID: 91164 RVA: 0x008870C8 File Offset: 0x008852C8
		public static string[] SplitFieldNames(string fieldNameList)
		{
			string[] array = fieldNameList.Split(new char[] { Menu.AttributeListDelimiter });
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = array[i].Trim();
			}
			return array;
		}

		// Token: 0x0400E3BF RID: 58303
		public const bool HtmlEncode = true;

		// Token: 0x0400E3C0 RID: 58304
		public const bool NoEncode = false;
	}
}
