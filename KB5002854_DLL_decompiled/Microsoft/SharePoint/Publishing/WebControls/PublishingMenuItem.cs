using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class PublishingMenuItem : WebControl
{
	private string displayText;

	private string clickScript;

	private string navigationUrl;

	private string imageUrl;

	private string description;

	private string title;

	private int sequence;

	private int menuGroupId;

	private int uiVersion;

	private ConfigMenuOptions configMenu;

	private bool isSeparator;

	private bool isEnabled;

	private string controlId;

	private string changedNodeId;

	private ConsoleHierarchyData originalData;

	private object originalItem;

	internal ConsoleHierarchyData OriginalData => originalData;

	internal object OriginalItem => originalItem;

	public override string ID
	{
		get
		{
			return controlId;
		}
		set
		{
			controlId = value;
		}
	}

	public string ChangedNodeID => changedNodeId;

	public int Sequence => sequence;

	public int UIVersion => uiVersion;

	public int MenuGroupId => menuGroupId;

	public ConfigMenuOptions ConfigMenu => configMenu;

	public override bool Enabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			isEnabled = value;
		}
	}

	internal string DisplayText => displayText;

	internal string Description => description;

	internal string Title => title;

	internal string ClientOnClickScript => clickScript;

	internal string NavigateUrl => navigationUrl;

	internal string ImageUrl => imageUrl;

	internal bool IsSeparator => isSeparator;

	private PublishingMenuItem()
	{
	}

	internal PublishingMenuItem(ConsoleHierarchyData data, object item)
	{
		originalData = data;
		originalItem = item;
		displayText = string.Empty;
		clickScript = string.Empty;
		navigationUrl = string.Empty;
		imageUrl = string.Empty;
		controlId = string.Empty;
		changedNodeId = string.Empty;
		description = string.Empty;
		title = string.Empty;
		configMenu = ConfigMenuOptions.Add;
		if (data == null)
		{
			return;
		}
		ConsoleHierarchyData consoleHierarchyData = item as ConsoleHierarchyData;
		PropertyDescriptorCollection props = ((consoleHierarchyData != null) ? null : TypeDescriptor.GetProperties(item));
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "IsSeparatorImage", ref isSeparator);
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "Sequence", ref sequence);
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "MenuGroupId", ref menuGroupId);
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "UIVersion", ref uiVersion);
		if (isSeparator)
		{
			return;
		}
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "DisplayText", ref displayText);
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "Description", ref description);
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "Title", ref title);
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "ID", ref controlId);
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "ChangedNodeID", ref changedNodeId);
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "Enabled", ref isEnabled);
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "ImageUrl", ref imageUrl);
		object hierarchyDataProperty = GetHierarchyDataProperty(consoleHierarchyData, item, props, "ConfigMenu");
		if (hierarchyDataProperty != null)
		{
			if (hierarchyDataProperty is ConfigMenuOptions)
			{
				configMenu = (ConfigMenuOptions)hierarchyDataProperty;
			}
			else
			{
				configMenu = (ConfigMenuOptions)Enum.Parse(typeof(ConfigMenuOptions), hierarchyDataProperty.ToString(), ignoreCase: true);
			}
		}
		string str = null;
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "AccessKey", ref str);
		if (str != null)
		{
			AccessKey = str;
		}
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "ClientOnClickScript", ref clickScript);
		string str2 = null;
		SetHierarchyDataProperty(consoleHierarchyData, item, props, "NavigateUrl", ref str2);
		if (str2 != null)
		{
			if (ConsoleUtilities.IsJavascriptUrl(str2))
			{
				clickScript = str2;
			}
			else
			{
				navigationUrl = str2;
			}
		}
	}

	private static void SetHierarchyDataProperty(ConsoleHierarchyData data, object item, PropertyDescriptorCollection props, string propName, ref int i)
	{
		object hierarchyDataProperty = GetHierarchyDataProperty(data, item, props, propName);
		if (hierarchyDataProperty != null)
		{
			i = Convert.ToInt32(hierarchyDataProperty, CultureInfo.InvariantCulture);
		}
	}

	private static void SetHierarchyDataProperty(ConsoleHierarchyData data, object item, PropertyDescriptorCollection props, string propName, ref bool b)
	{
		object hierarchyDataProperty = GetHierarchyDataProperty(data, item, props, propName);
		if (hierarchyDataProperty != null)
		{
			b = Convert.ToBoolean(hierarchyDataProperty, CultureInfo.InvariantCulture);
		}
	}

	private static void SetHierarchyDataProperty(ConsoleHierarchyData data, object item, PropertyDescriptorCollection props, string propName, ref string str)
	{
		object hierarchyDataProperty = GetHierarchyDataProperty(data, item, props, propName);
		if (hierarchyDataProperty != null)
		{
			str = hierarchyDataProperty.ToString();
		}
	}

	private static object GetHierarchyDataProperty(ConsoleHierarchyData data, object item, PropertyDescriptorCollection props, string propName)
	{
		object result = null;
		if (data == null)
		{
			PropertyDescriptor propertyDescriptor = props.Find(propName, ignoreCase: true);
			if (propertyDescriptor != null)
			{
				result = propertyDescriptor.GetValue(item);
			}
		}
		else
		{
			result = data.GetValue(propName);
		}
		return result;
	}
}
