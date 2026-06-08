using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartToolPartAppearance : WebPartToolPart.WebPartToolPartCategory
{
	private PropertySheetRow heightRow;

	private PropertySheetRow widthRow;

	private PropertySheetRow titleRow;

	private PropertySheetRow chromeStateRow;

	private PropertySheetRow chromeTypeRow;

	public WebPartToolPartAppearance(WebPartToolPart webPartToolPart, System.Web.UI.WebControls.WebParts.WebPart targetWebPart, string id)
		: base(webPartToolPart, targetWebPart, id)
	{
	}

	protected override bool ShouldHideRow(WebPartToolPart.Properties prop, string propName)
	{
		SPWebPartManager sPWebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
		switch (prop)
		{
		case WebPartToolPart.Properties.Height:
		case WebPartToolPart.Properties.Width:
			if (sPWebPartManager != null && sPWebPartManager.GetPermissions(_targetWebPart) == Permissions.PersonalProperties && !SPWebPartManager.GetAllowLayoutChange(_targetWebPart))
			{
				return true;
			}
			break;
		case WebPartToolPart.Properties.FrameState:
		case WebPartToolPart.Properties.ChromeState:
			if (!_targetWebPart.AllowMinimize && sPWebPartManager != null && sPWebPartManager.GetPermissions(_targetWebPart) == Permissions.PersonalProperties)
			{
				return true;
			}
			break;
		}
		return base.ShouldHideRow(prop, propName);
	}

	private void AddChromeTypeRow(WebPartToolPart.Properties prop, string propertyName)
	{
		List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
		string value = PartChromeType.Default.ToString();
		string value2 = PartChromeType.None.ToString();
		string value3 = PartChromeType.TitleAndBorder.ToString();
		string value4 = PartChromeType.TitleOnly.ToString();
		string value5 = PartChromeType.BorderOnly.ToString();
		SPEditorPartChoicePropertyItem item = new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeDefault"), value);
		list.Add(item);
		list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeNoFrame"), value2));
		list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeTitleAndBorder"), value3));
		list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeTitleOnly"), value4));
		list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeTypeBorderOnly"), value5));
		if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propertyName, out var value6))
		{
			SPEditorPartChoiceProperty sPEditorPartChoiceProperty = new SPEditorPartChoiceProperty(propertyName, WebPartPageResource.GetString("FriendlyChromeType"), value6.RequiresDesignerPermission, list.ToArray());
			sPEditorPartChoiceProperty.Description = WebPartPageResource.GetString("ChromeType");
			chromeTypeRow = new EnumPropertyRow(sPEditorPartChoiceProperty);
			AddRow(sPEditorPartChoiceProperty, value6, chromeTypeRow, prop);
		}
	}

	private void AddChromeStateRow(WebPartToolPart.Properties prop, string propertyName)
	{
		List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
		list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeStateMinimized"), PartChromeState.Minimized.ToString()));
		list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("PartChromeStateNormal"), PartChromeState.Normal.ToString()));
		if (base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propertyName, out var value))
		{
			SPEditorPartChoiceProperty sPEditorPartChoiceProperty = new SPEditorPartChoiceProperty(propertyName, WebPartPageResource.GetString("FriendlyChromeState"), value.RequiresDesignerPermission, list.ToArray());
			sPEditorPartChoiceProperty.Description = WebPartPageResource.GetString("ChromeState");
			if (sPEditorPartChoiceProperty != null)
			{
				chromeStateRow = new EnumPropertyRow(sPEditorPartChoiceProperty, showAsRadioButtonList: true);
				chromeStateRow.Attributes["layoutID"] = "ChromeState";
				AddRow(sPEditorPartChoiceProperty, value, chromeStateRow, prop);
			}
		}
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		titleRow = CreateAddRow(WebPartToolPart.Properties.Title, "Title", WebPartPageResource.GetString("FriendlyTitle"), WebPartPageResource.GetString("Title"));
		if (!BasicallyHidden(WebPartToolPart.Properties.Height, "Height") && base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue("Height", out var value))
		{
			SPEditorPartStringProperty sPEditorPartStringProperty = (SPEditorPartStringProperty)PropertySheetProperty.CreatePropertySheetProperty(_targetWebPart, value, useDefaultUI: false, WebPartPageResource.GetString("FriendlyHeight"), null);
			sPEditorPartStringProperty.Description = WebPartPageResource.GetString("Height");
			heightRow = new DimensionPropertyRow(sPEditorPartStringProperty, WebPartPageResource.GetString("FixedHeightPropertyQuery"), WebPartPageResource.GetString("FixedHeightNoCaption"));
			heightRow.Attributes["layoutID"] = "Height";
			AddRow(sPEditorPartStringProperty, value, heightRow, WebPartToolPart.Properties.Height);
		}
		if (!BasicallyHidden(WebPartToolPart.Properties.Width, "Width") && base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue("Width", out value))
		{
			SPEditorPartStringProperty sPEditorPartStringProperty2 = (SPEditorPartStringProperty)PropertySheetProperty.CreatePropertySheetProperty(_targetWebPart, value, useDefaultUI: false, WebPartPageResource.GetString("FriendlyWidth"), null);
			sPEditorPartStringProperty2.Description = WebPartPageResource.GetString("Width");
			widthRow = new DimensionPropertyRow(sPEditorPartStringProperty2, WebPartPageResource.GetString("FixedWidthPropertyQuery"), WebPartPageResource.GetString("FixedWidthNoCaption"));
			widthRow.Attributes["layoutID"] = "Width";
			AddRow(sPEditorPartStringProperty2, value, widthRow, WebPartToolPart.Properties.Width);
		}
		WebPartToolPart.Properties prop = WebPartToolPart.Properties.ChromeState;
		string text = "ChromeState";
		if (!BasicallyHidden(prop, text))
		{
			AddChromeStateRow(prop, text);
		}
		prop = WebPartToolPart.Properties.ChromeType;
		text = "ChromeType";
		if (!BasicallyHidden(prop, text))
		{
			AddChromeTypeRow(prop, text);
		}
		SyncUI();
		base.ChildControlsCreated = true;
	}
}
