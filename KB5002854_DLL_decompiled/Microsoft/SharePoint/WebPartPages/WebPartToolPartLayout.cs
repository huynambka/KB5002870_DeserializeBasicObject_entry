using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartToolPartLayout : WebPartToolPart.WebPartToolPartCategory
{
	private PropertySheetRow directionRow;

	private PropertySheetRow zoneIDRow;

	private PropertySheetRow zoneIndexRow;

	private PropertySheetRow isClosedRow;

	private PropertySheetRow isHiddenRow;

	private bool layoutLockedInPersonalization;

	public WebPartToolPartLayout(WebPartToolPart webPartToolPart, System.Web.UI.WebControls.WebParts.WebPart targetWebPart, string id)
		: base(webPartToolPart, targetWebPart, id)
	{
		SPWebPartManager sPWebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
		layoutLockedInPersonalization = sPWebPartManager != null && sPWebPartManager.GetPermissions(targetWebPart) == Permissions.PersonalProperties && !SPWebPartManager.GetAllowLayoutChange(targetWebPart);
	}

	private void AddLayoutHandlers(object sender, EventArgs e)
	{
		if (_targetWebPart.AllowZoneChange && !SPWebPartManager.IsDownLevelRender(Context) && !base.InCustomToolPane)
		{
			PropertySheetRow propertySheetRow = sender as PropertySheetRow;
			propertySheetRow.Editor.Attributes["layoutID"] = propertySheetRow.Property.Name;
		}
	}

	protected override bool ShouldHideRow(WebPartToolPart.Properties prop, string propName)
	{
		SPWebPartManager sPWebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
		switch (prop)
		{
		case WebPartToolPart.Properties.ZoneID:
		case WebPartToolPart.Properties.Zone:
			if (!_targetWebPart.AllowZoneChange && sPWebPartManager != null && sPWebPartManager.GetPermissions(_targetWebPart) == Permissions.PersonalProperties)
			{
				return true;
			}
			if (layoutLockedInPersonalization)
			{
				return true;
			}
			break;
		case WebPartToolPart.Properties.ZoneIndex:
			if (layoutLockedInPersonalization)
			{
				return true;
			}
			break;
		case WebPartToolPart.Properties.Hidden:
			if (layoutLockedInPersonalization || !_targetWebPart.AllowHide)
			{
				return true;
			}
			break;
		}
		return base.ShouldHideRow(prop, propName);
	}

	private void AddZoneIDRow(SPWebPartManager manager, WebPartToolPart.Properties prop, string propertyName)
	{
		if (_targetWebPart == null || !base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propertyName, out var value))
		{
			return;
		}
		List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
		WebPartZoneCollection webPartZoneCollection = null;
		if (manager != null)
		{
			webPartZoneCollection = manager.Zones;
		}
		if (webPartZoneCollection != null)
		{
			foreach (System.Web.UI.WebControls.WebParts.WebPartZone item2 in webPartZoneCollection)
			{
				if (ShouldZoneBeInDropDownList(manager, _targetWebPart, item2))
				{
					string displayName = item2.DisplayTitle;
					if (Utility.GetBrowserTier(HttpContext.Current) != 1)
					{
						displayName = Utility.FakeHTMLEllipsis(item2.DisplayTitle, 30);
					}
					SPEditorPartChoicePropertyItem item = new SPEditorPartChoicePropertyItem(displayName, SPHttpUtility.HtmlEncode(item2.ID));
					list.Add(item);
				}
			}
		}
		SPEditorPartChoiceProperty sPEditorPartChoiceProperty = new SPEditorPartChoiceProperty(propertyName, WebPartPageResource.GetString("FriendlyZoneID"), value.RequiresDesignerPermission, list.ToArray());
		sPEditorPartChoiceProperty.Description = WebPartPageResource.GetString("ZoneID");
		zoneIDRow = new EnumPropertyRow(sPEditorPartChoiceProperty);
		zoneIDRow.PreRender += AddLayoutHandlers;
		AddRow(sPEditorPartChoiceProperty, value, zoneIDRow, prop);
	}

	internal static bool ShouldZoneBeInDropDownList(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart targetPart, System.Web.UI.WebControls.WebParts.WebPartZone zone)
	{
		bool result = true;
		if (zone is WebPartZone webPartZone)
		{
			Permissions permissions = manager?.GetPermissions(targetPart) ?? Permissions.None;
			if (!webPartZone.AllowLayoutChange || (permissions == Permissions.AllProperties && !webPartZone.AllowCustomization) || (permissions == Permissions.PersonalProperties && !webPartZone.AllowPersonalization))
			{
				result = false;
			}
		}
		if (zone == targetPart.Zone)
		{
			result = true;
		}
		return result;
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		SPWebPartManager sPWebPartManager = base.WebPartToolPart.WebPartManager as SPWebPartManager;
		WebPartToolPart.Properties prop;
		string propName;
		if (base.InCustomToolPane && _targetWebPart is WebPart && sPWebPartManager != null && sPWebPartManager.GetZoneID(_targetWebPart) != null)
		{
			prop = WebPartToolPart.Properties.IsClosed;
			propName = "IsClosed";
			isClosedRow = CreateAddRow(prop, propName, WebPartPageResource.GetString("FriendlyIsClosed"), WebPartPageResource.GetString("IsClosed"));
		}
		prop = WebPartToolPart.Properties.Hidden;
		propName = "Hidden";
		isHiddenRow = CreateAddRow(prop, propName, WebPartPageResource.GetString("FriendlyHidden"), WebPartPageResource.GetString("Hidden"));
		prop = WebPartToolPart.Properties.DirectionAspNet;
		propName = "Direction";
		if (!BasicallyHidden(prop, propName) && base.WebPartToolPart.PersonalizablePropertyInfo.TryGetValue(propName, out var value))
		{
			List<SPEditorPartChoicePropertyItem> list = new List<SPEditorPartChoicePropertyItem>();
			string value2 = ContentDirection.NotSet.ToString();
			string value3 = ContentDirection.LeftToRight.ToString();
			string value4 = ContentDirection.RightToLeft.ToString();
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("DirectionAutoDetect"), value2));
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("DirectionLeftToRight"), value3));
			list.Add(new SPEditorPartChoicePropertyItem(WebPartPageResource.GetString("DirectionRightToLeft"), value4));
			SPEditorPartChoiceProperty sPEditorPartChoiceProperty = new SPEditorPartChoiceProperty(propName, WebPartPageResource.GetString("FriendlyDir"), value.RequiresDesignerPermission, list.ToArray());
			sPEditorPartChoiceProperty.Description = WebPartPageResource.GetString("Dir");
			directionRow = new EnumPropertyRow(sPEditorPartChoiceProperty);
			AddRow(sPEditorPartChoiceProperty, value, directionRow, prop);
		}
		prop = WebPartToolPart.Properties.Zone;
		propName = "Zone";
		if (!BasicallyHidden(prop, propName) && !base.InCustomToolPane && sPWebPartManager != null)
		{
			AddZoneIDRow(sPWebPartManager, prop, propName);
		}
		prop = WebPartToolPart.Properties.ZoneIndex;
		propName = "ZoneIndex";
		if (!base.InCustomToolPane && sPWebPartManager != null && sPWebPartManager.GetZoneID(_targetWebPart) != null)
		{
			zoneIndexRow = CreateAddRow(prop, propName, WebPartPageResource.GetString("FriendlyZoneIndex"), WebPartPageResource.GetString("ZoneIndex"));
			if (zoneIndexRow != null)
			{
				zoneIndexRow.PreRender += AddLayoutHandlers;
			}
		}
		SyncUI();
		base.ChildControlsCreated = true;
	}
}
