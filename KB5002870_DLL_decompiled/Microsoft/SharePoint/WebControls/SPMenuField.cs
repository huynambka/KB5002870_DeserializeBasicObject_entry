using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMenuField : DataControlField
{
	private PropertyDescriptor[] textFieldPropertyDescriptors;

	private PropertyDescriptor[] imageUrlFieldPropertyDescriptors;

	private PropertyDescriptor[] toolTipFieldPropertyDescriptors;

	private PropertyDescriptor[] navigateUrlFieldPropertyDescriptors;

	private PropertyDescriptor[] disabledMenuItemIdsFieldPropertyDescriptors;

	private PropertyDescriptor[] hiddenMenuItemIdsFieldPropertyDescriptors;

	private PropertyDescriptor[] checkedMenuItemIdsFieldPropertyDescriptors;

	private Dictionary<string, PropertyDescriptor> tokenNameAndValueFieldPropertyDescriptors;

	private PropertyDescriptor menuTemplateIdFieldPropertyDescriptor;

	public string TextFields
	{
		get
		{
			object obj = base.ViewState["TextFields"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["TextFields"] = value;
			OnFieldChanged();
		}
	}

	public string TextFormat
	{
		get
		{
			object obj = base.ViewState["TextFormat"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["TextFormat"] = value;
			OnFieldChanged();
		}
	}

	public string TextCssClass
	{
		get
		{
			object obj = base.ViewState["TextCssClass"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["TextCssClass"] = value;
			OnFieldChanged();
		}
	}

	public string ImageUrlFields
	{
		get
		{
			object obj = base.ViewState["ImageUrlFields"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["ImageUrlFields"] = value;
			OnFieldChanged();
		}
	}

	public string ImageUrlFormat
	{
		get
		{
			object obj = base.ViewState["ImageUrlFormat"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["ImageUrlFormat"] = value;
			OnFieldChanged();
		}
	}

	public MenuFormat MenuFormat
	{
		get
		{
			object obj = base.ViewState["MenuFormat"];
			if (obj != null)
			{
				return (MenuFormat)Enum.Parse(typeof(MenuFormat), (string)obj);
			}
			return MenuFormat.ArrowOnHover;
		}
		set
		{
			base.ViewState["MenuFormat"] = value.ToString();
			OnFieldChanged();
		}
	}

	public string ToolTipFields
	{
		get
		{
			object obj = base.ViewState["ToolTipFields"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["ToolTipFields"] = value;
			OnFieldChanged();
		}
	}

	public string ToolTipFormat
	{
		get
		{
			object obj = base.ViewState["ToolTipFormat"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["ToolTipFormat"] = value;
			OnFieldChanged();
		}
	}

	public string NavigateUrlFields
	{
		get
		{
			object obj = base.ViewState["NavigateUrlFields"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["NavigateUrlFields"] = value;
			OnFieldChanged();
		}
	}

	public string NavigateUrlFormat
	{
		get
		{
			object obj = base.ViewState["NavigateUrlFormat"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["NavigateUrlFormat"] = value;
			OnFieldChanged();
		}
	}

	public bool UseMaximumWidth
	{
		get
		{
			object obj = base.ViewState["UseMaximumWidth"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return true;
		}
		set
		{
			base.ViewState["UseMaximumWidth"] = value;
			OnFieldChanged();
		}
	}

	public string MenuTemplateId
	{
		get
		{
			object obj = base.ViewState["MenuTemplateId"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["MenuTemplateId"] = value;
			OnFieldChanged();
		}
	}

	public string MenuTemplateIdField
	{
		get
		{
			object obj = base.ViewState["MenuTemplateIdField"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["MenuTemplateIdField"] = value;
			OnFieldChanged();
		}
	}

	public string DisabledMenuItemIdsFields
	{
		get
		{
			object obj = base.ViewState["DisabledMenuItemIdsFields"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["DisabledMenuItemIdsFields"] = value;
			OnFieldChanged();
		}
	}

	public string HiddenMenuItemIdsFields
	{
		get
		{
			object obj = base.ViewState["HiddenMenuItemIdsFields"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["HiddenMenuItemIdsFields"] = value;
			OnFieldChanged();
		}
	}

	public string CheckedMenuItemIdsFields
	{
		get
		{
			object obj = base.ViewState["CheckedMenuItemIdsFields"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["CheckedMenuItemIdsFields"] = value;
			OnFieldChanged();
		}
	}

	public string TokenNameAndValueFields
	{
		get
		{
			object obj = base.ViewState["TokenNameAndValueFields"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["TokenNameAndValueFields"] = value;
			OnFieldChanged();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override DataControlField CreateField()
	{
		return new SPMenuField();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
	{
		base.InitializeCell(cell, cellType, rowState, rowIndex);
		if (cellType == DataControlCellType.DataCell)
		{
			cell.CssClass = "ms-vb-title";
			Menu menu = new Menu();
			menu.UseMaximumWidth = UseMaximumWidth;
			menu.MenuFormat = MenuFormat;
			if (!string.IsNullOrEmpty(MenuTemplateId))
			{
				menu.TemplateId = MenuTemplateId;
			}
			if (!string.IsNullOrEmpty(TextCssClass))
			{
				menu.TextCssClass = TextCssClass;
			}
			if (!string.IsNullOrEmpty(ImageUrlFormat) && string.IsNullOrEmpty(ImageUrlFields))
			{
				menu.ImageUrl = ImageUrlFormat;
			}
			if (!string.IsNullOrEmpty(NavigateUrlFormat) && string.IsNullOrEmpty(NavigateUrlFields))
			{
				menu.NavigateUrl = NavigateUrlFormat;
			}
			if (!string.IsNullOrEmpty(TextFormat) && string.IsNullOrEmpty(TextFields))
			{
				menu.Text = TextFormat;
			}
			if (!string.IsNullOrEmpty(ToolTipFormat) && string.IsNullOrEmpty(ToolTipFields))
			{
				menu.ToolTip = ToolTipFormat;
			}
			cell.Controls.Add(menu);
			if ((rowState & DataControlRowState.Insert) == 0 && (!string.IsNullOrEmpty(TextFields) || !string.IsNullOrEmpty(ImageUrlFields) || !string.IsNullOrEmpty(ToolTipFields) || !string.IsNullOrEmpty(NavigateUrlFields) || !string.IsNullOrEmpty(TokenNameAndValueFields)))
			{
				menu.DataBinding += DataBindingEventHandler;
			}
		}
	}

	private void DataBindingEventHandler(object sender, EventArgs e)
	{
		Menu menu = (Menu)sender;
		if (menu.NamingContainer == null)
		{
			throw new InvalidOperationException("No naming container.");
		}
		object dataItem = DataBinder.GetDataItem(menu.NamingContainer);
		if (dataItem == null && !base.DesignMode)
		{
			throw new InvalidOperationException("Data item not found");
		}
		if (textFieldPropertyDescriptors == null && imageUrlFieldPropertyDescriptors == null && toolTipFieldPropertyDescriptors == null && navigateUrlFieldPropertyDescriptors == null && tokenNameAndValueFieldPropertyDescriptors == null && disabledMenuItemIdsFieldPropertyDescriptors == null && hiddenMenuItemIdsFieldPropertyDescriptors == null && checkedMenuItemIdsFieldPropertyDescriptors == null && menuTemplateIdFieldPropertyDescriptor == null)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataItem);
			textFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, TextFields, base.DesignMode);
			imageUrlFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, ImageUrlFields, base.DesignMode);
			toolTipFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, ToolTipFields, base.DesignMode);
			navigateUrlFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, NavigateUrlFields, base.DesignMode);
			disabledMenuItemIdsFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, DisabledMenuItemIdsFields, base.DesignMode);
			hiddenMenuItemIdsFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, HiddenMenuItemIdsFields, base.DesignMode);
			checkedMenuItemIdsFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, CheckedMenuItemIdsFields, base.DesignMode);
			menuTemplateIdFieldPropertyDescriptor = DataBoundFieldHelpers.GetProperty(properties, MenuTemplateIdField, base.DesignMode);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Menu.ParseNameValuePairs(dictionary, TokenNameAndValueFields);
			tokenNameAndValueFieldPropertyDescriptors = DataBoundFieldHelpers.GetProperties(properties, dictionary.Values, base.DesignMode);
		}
		string propertyValue;
		if (menuTemplateIdFieldPropertyDescriptor != null)
		{
			propertyValue = DataBoundFieldHelpers.GetPropertyValue(dataItem, menuTemplateIdFieldPropertyDescriptor.Name, string.Empty, base.DesignMode, htmlEncode: false);
			if (!string.IsNullOrEmpty(propertyValue))
			{
				menu.TemplateId = propertyValue;
			}
		}
		propertyValue = DataBoundFieldHelpers.GetFormattedPropertyValues(dataItem, textFieldPropertyDescriptors, TextFormat, string.Empty, base.DesignMode, htmlEncode: false);
		if (!string.IsNullOrEmpty(propertyValue))
		{
			menu.Text = propertyValue;
		}
		propertyValue = DataBoundFieldHelpers.GetFormattedPropertyValues(dataItem, imageUrlFieldPropertyDescriptors, ImageUrlFormat, string.Empty, base.DesignMode, htmlEncode: false);
		if (!string.IsNullOrEmpty(propertyValue))
		{
			menu.ImageUrl = propertyValue;
		}
		propertyValue = DataBoundFieldHelpers.GetFormattedPropertyValues(dataItem, toolTipFieldPropertyDescriptors, ToolTipFormat, string.Empty, base.DesignMode, htmlEncode: false);
		if (!string.IsNullOrEmpty(propertyValue))
		{
			menu.ToolTip = propertyValue;
		}
		propertyValue = DataBoundFieldHelpers.GetFormattedPropertyValues(dataItem, navigateUrlFieldPropertyDescriptors, NavigateUrlFormat, string.Empty, base.DesignMode, htmlEncode: false);
		if (!string.IsNullOrEmpty(propertyValue))
		{
			menu.NavigateUrl = propertyValue;
		}
		propertyValue = DataBoundFieldHelpers.GetConcatenatedPropertyValues(dataItem, disabledMenuItemIdsFieldPropertyDescriptors, Menu.AttributeListDelimiterAsString, string.Empty, base.DesignMode, htmlEncode: false);
		if (!string.IsNullOrEmpty(propertyValue))
		{
			menu.DisabledMenuItemIds = propertyValue;
		}
		propertyValue = DataBoundFieldHelpers.GetConcatenatedPropertyValues(dataItem, hiddenMenuItemIdsFieldPropertyDescriptors, Menu.AttributeListDelimiterAsString, string.Empty, base.DesignMode, htmlEncode: false);
		if (!string.IsNullOrEmpty(propertyValue))
		{
			menu.HiddenMenuItemIds = propertyValue;
		}
		propertyValue = DataBoundFieldHelpers.GetConcatenatedPropertyValues(dataItem, checkedMenuItemIdsFieldPropertyDescriptors, Menu.AttributeListDelimiterAsString, string.Empty, base.DesignMode, htmlEncode: false);
		if (!string.IsNullOrEmpty(propertyValue))
		{
			menu.CheckedMenuItemIds = propertyValue;
		}
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		Menu.ParseNameValuePairs(dictionary2, TokenNameAndValueFields);
		menu.TokenNamesAndValues.Clear();
		foreach (KeyValuePair<string, string> item in dictionary2)
		{
			PropertyDescriptor propertyDescriptor = tokenNameAndValueFieldPropertyDescriptors[item.Value];
			menu.TokenNamesAndValues.Add(item.Key, DataBoundFieldHelpers.GetPropertyValue(dataItem, propertyDescriptor.Name, string.Empty, base.DesignMode, htmlEncode: false));
		}
	}
}
