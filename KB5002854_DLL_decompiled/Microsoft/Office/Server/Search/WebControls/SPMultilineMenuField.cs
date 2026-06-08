using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMultilineMenuField : SPMenuField
{
	private PropertyDescriptor[] miltilineFieldPropertyDescriptors;

	public string MultiTextFields
	{
		get
		{
			object obj = ((DataControlField)this).ViewState["MultiTextFields"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			((DataControlField)this).ViewState["MultiTextFields"] = value;
			((DataControlField)(object)this).OnFieldChanged();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override DataControlField CreateField()
	{
		return (DataControlField)(object)new SPMultilineMenuField();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
	{
		((SPMenuField)this).InitializeCell(cell, cellType, rowState, rowIndex);
		if (cellType == DataControlCellType.DataCell && !string.IsNullOrEmpty(MultiTextFields))
		{
			Label label = new Label();
			label.DataBinding += LiteralControlDataBindingEventHandler;
			cell.Controls.Add(label);
		}
	}

	private void LiteralControlDataBindingEventHandler(object sender, EventArgs e)
	{
		Label label = (Label)sender;
		if (label.NamingContainer == null)
		{
			throw new InvalidOperationException("No naming container.");
		}
		object dataItem = DataBinder.GetDataItem(label.NamingContainer);
		if (dataItem == null && !((DataControlField)this).DesignMode)
		{
			throw new InvalidOperationException("Data item not found");
		}
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataItem);
		string[] fieldNames = MultiTextFields.Split(',');
		miltilineFieldPropertyDescriptors = GetProperties(properties, fieldNames, ((DataControlField)this).DesignMode);
		string formattedPropertyValues = GetFormattedPropertyValues(dataItem, miltilineFieldPropertyDescriptors, string.Empty, string.Empty, ((DataControlField)this).DesignMode, htmlEncode: true);
		if (!string.IsNullOrEmpty(formattedPropertyValues))
		{
			label.Text = formattedPropertyValues;
		}
	}

	private PropertyDescriptor GetProperty(PropertyDescriptorCollection properties, string fieldName, bool isDesignMode)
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

	private PropertyDescriptor[] GetProperties(PropertyDescriptorCollection properties, string[] fieldNames, bool isDesignMode)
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

	private string GetFormattedPropertyValues(object dataItem, PropertyDescriptor[] propertyDescriptors, string format, string defaultValue, bool isDesignMode, bool htmlEncode)
	{
		if (string.IsNullOrEmpty(format))
		{
			format = "{0}";
		}
		string text = string.Empty;
		if (propertyDescriptors.Length > 0)
		{
			string[] propertyValues = GetPropertyValues(dataItem, propertyDescriptors, isDesignMode, htmlEncode);
			string[] array = propertyValues;
			foreach (string text2 in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					text += "<br>";
				}
				text += string.Format(CultureInfo.InvariantCulture, format, new object[1] { text2 });
			}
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

	private string GetConcatenatedPropertyValues(object dataItem, PropertyDescriptor[] propertyDescriptors, string delimiter, string defaultValue, bool isDesignMode, bool htmlEncode)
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

	private string[] GetPropertyValues(object container, PropertyDescriptor[] properties, bool isDesignMode, bool htmlEncode)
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

	private string GetPropertyValue(object container, string propertyName, string designTimeDefaultValue, bool isDesignMode, bool htmlEncode)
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
			SPDataSourceViewResultItem val = (SPDataSourceViewResultItem)((container is SPDataSourceViewResultItem) ? container : null);
			if (val != null && val.ResultItem != null && val.ResultItem is SPListItem && !IsSystemPropertyName(propertyName))
			{
				object resultItem = val.ResultItem;
				SPListItem val2 = (SPListItem)((resultItem is SPListItem) ? resultItem : null);
				if (htmlEncode)
				{
					text = val2.GetFormattedValue(propertyName);
					flag = true;
				}
				else
				{
					text = ((SPItem)val2)[propertyName].ToString();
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

	private bool IsSystemPropertyName(string propertyName)
	{
		return propertyName?.StartsWith(SPDataSource.SystemPropertyPrefix) ?? false;
	}
}
