using System;
using System.Collections;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPMenuCollection
{
	internal enum MenuName
	{
		Settings,
		AddWebPart,
		EditPropertiesShared,
		EditPropertiesPersonal,
		AdministrativeSettings,
		WebPart,
		Connections
	}

	internal const string MenuQualifier = "MSOMenu_";

	internal const string SettingsMenuID = "MSOMenu_SettingsMenu";

	internal const string WebPartMenuID = "MSOMenu_WebPartMenu";

	internal const string RestoreOptionID = "MSOMenu_Restore";

	internal const string MinimizeOptionID = "MSOMenu_Minimize";

	internal const string EditOptionID = "MSOMenu_Edit";

	internal const string ExportOptionID = "MSOMenu_Export";

	internal const string HelpOptionID = "MSOMenu_Help";

	internal const string CloseOptionID = "MSOMenu_Close";

	internal const string DeleteOptionID = "MSOMenu_Delete";

	internal const string RestorePartDefaultsOptionID = "MSOMenu_RestorePartDefaults";

	internal const string ConnectionsOptionID = "MSOMenu_Connections";

	private const string _editPropertiesMenuID = "MSOMenu_EditPropertiesMenu";

	private const string _modifyWebPartsSubMenuOptionID = "MSOMenu_ModifyWebParts";

	private const string _addWebPartsOptionID = "MSOMenu_AddWebParts";

	private const string _browseGalleryOptionID = "MSOMenu_BrowseGallery";

	private const string _searchGalleryOptionID = "MSOMenu_SearchGallery";

	private const string _importGalleryOptionID = "MSOMenu_ImportGallery";

	private const string _restoreDefaultsOptionID = "MSOMenu_RestoreDefaults";

	private const string _layoutToggleID = "MSOMenu_LayoutMenuOption";

	private const string _changesForAllUsersOptionID = "MSOMenu_ChangesAllUsers";

	private const string _changesForOnlyMeOptionID = "MSOMenu_ChangesOnlyMe";

	private const string _restoreDefaultsFunctionName = "MSOWebPartPage_RestorePageDefault";

	private const int _menuTruncateLength = 41;

	internal const string MenuClickAttributeName = "onMenuClick";

	internal static string AddAttributeToString(string attributeString, string newAttribute, string newValue)
	{
		string text = attributeString;
		attributeString = text + newAttribute + "=\"" + newValue + "\" ";
		return attributeString;
	}

	private static void RenderSettingsMenu(HtmlTextWriter output, SPWebPartManager spWebPartManager)
	{
		if (spWebPartManager.HeaderPartMenuRendered)
		{
			return;
		}
		bool personalizationMode = spWebPartManager.PersonalizationMode;
		bool customizationMode = spWebPartManager.CustomizationMode;
		HtcMenu.RenderPopupBeginTag(output, isSubMenu: false, "MSOMenu_SettingsMenu");
		if (spWebPartManager.ValidZonesAvailableAdd)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_AddWebParts", fEncode: false);
			HtcSubMenu.RenderPopupBeginTag(output, WebPartPageResource.GetString("AddWebParts"));
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_BrowseGallery", fEncode: false);
			output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEvent(null, WebPartManager.CatalogDisplayMode)), fEndode: false);
			HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("Browse"));
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_SearchGallery", fEncode: false);
			output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEvent(null, SPWebPartManager.GallerySearchDisplayMode)), fEndode: false);
			HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("Search"));
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_ImportGallery", fEncode: false);
			output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEvent(null, SPWebPartManager.ImportDisplayMode)), fEndode: false);
			HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("Import"));
			HtcSubMenu.RenderPopupEndTag(output);
			HtcMenuSeparator.RenderAsPopupStatic(output);
		}
		if (spWebPartManager.ValidZonesAvailableLayout)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_LayoutMenuOption", fEncode: false);
			output.AddAttribute("onMenuClick", "MSOLayout_ToggleLayoutMode()", fEndode: false);
			if (spWebPartManager.toolPane != null && spWebPartManager.toolPane.NeedLayoutCanvas)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", fEncode: false);
			}
			if (spWebPartManager.InDesignMode)
			{
				output.AddAttribute("checked", "true", fEndode: false);
			}
			HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("DesignThisPage"));
			HtcMenuSeparator.RenderAsPopupStatic(output);
		}
		if (spWebPartManager.ValidZonesAvailableEdit)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_ModifyWebParts", fEncode: false);
			HtcSubMenu.RenderPopupBeginTag(output, WebPartPageResource.GetString(personalizationMode ? "ModifyMyWebParts" : "ModifySharedWebParts"));
			RenderEditPropertiesMenu(output, renderPopup: true, renderSubMenu: true, spWebPartManager);
			HtcSubMenu.RenderPopupEndTag(output);
			HtcMenuSeparator.RenderAsPopupStatic(output);
		}
		if (spWebPartManager.ValidSwitchModes)
		{
			string text = "javascript:MSOMode_SetMode(true)";
			string text2 = WebPartPageResource.GetString("SharedView");
			string text3 = WebPartPageResource.GetString("SwitchToSharedView");
			string text4 = WebPartPageResource.GetString("PersonalView");
			string text5 = WebPartPageResource.GetString("SwitchToPersonalView");
			string text6 = WebPartPageResource.GetString("Selected");
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_ChangesAllUsers", fEncode: false);
			output.AddAttribute("iconAltText", SPHttpUtility.HtmlEncode(text2), fEndode: false);
			if (customizationMode)
			{
				output.AddAttribute("iconSrc", SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/AllUsrCk.gif")), fEndode: false);
				text3 = text3 + " " + text6;
				text = "return;";
			}
			else
			{
				output.AddAttribute("iconSrc", SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/AllUsr.gif")), fEndode: false);
				text = "javascript:MSOMode_SetMode(true)";
			}
			output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(text), fEndode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(text3), fEncode: false);
			HtcMenuOption.RenderAsPopup(output, text2);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_ChangesOnlyMe", fEncode: false);
			output.AddAttribute("iconAltText", SPHttpUtility.HtmlEncode(text4), fEndode: false);
			string valueToEncode;
			if (personalizationMode)
			{
				output.AddAttribute("iconSrc", SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/PerUsrCk.gif")), fEndode: false);
				text5 = text5 + " " + text6;
				valueToEncode = "return;";
			}
			else
			{
				output.AddAttribute("iconSrc", SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/PerUsr.gif")), fEndode: false);
				valueToEncode = "javascript:MSOMode_SetMode(false)";
			}
			output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(valueToEncode), fEndode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(text5), fEncode: false);
			HtcMenuOption.RenderAsPopup(output, text4);
		}
		if (spWebPartManager.HasPersonalizedParts && ((personalizationMode && spWebPartManager.ValidZonesAvailableEdit) || !spWebPartManager.CanPersonalizeWebParts))
		{
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_RestoreDefaults", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RestoreDefaultsMenuOptionTooltip")), fEncode: false);
			output.AddAttribute("onMenuClick", "MSOWebPartPage_RestorePageDefault()", fEndode: false);
			HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("RestoreDefaultsMenuOption"));
		}
		HtcMenu.RenderPopupEndTag(output, isSubMenu: false);
		spWebPartManager.HeaderPartMenuRendered = true;
	}

	private static void RenderAddWebPartNavigationMenu(HtmlTextWriter output, SPWebPartManager spWebPartManager)
	{
		if (!spWebPartManager.ValidZonesAvailableAdd)
		{
			return;
		}
		SPMenu.RenderNavigationBeginTag(output);
		SPMenuOption.RenderAsNavigation(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Browse")), null, ToolPane.GetShowToolPaneEventInternal(null, WebPartManager.CatalogDisplayMode, PostbackSource.SettingsFindWebPart), "MSOMenu_BrowseGallery", output, needsEncoding: false);
		SPMenuOption.RenderAsNavigation(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Search")), null, ToolPane.GetShowToolPaneEventInternal(null, SPWebPartManager.GallerySearchDisplayMode, PostbackSource.SettingsFindWebPart), "MSOMenu_SearchGallery", output, needsEncoding: false);
		SPMenuOption.RenderAsNavigation(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Import")), null, ToolPane.GetShowToolPaneEventInternal(null, SPWebPartManager.ImportDisplayMode, PostbackSource.SettingsFindWebPart), "MSOMenu_ImportGallery", output, needsEncoding: false);
		ArrayList arrayList = ToolPane.CreateToolbarButtons(spWebPartManager, SPWebPartManager.NavigationDisplayMode, downLevel: false, customOnly: true);
		if (arrayList != null && arrayList.Count > 0)
		{
			foreach (ToolBarButton item in arrayList)
			{
				SPMenuOption.RenderAsNavigation(item.Caption, null, item.OnClick, "", output);
			}
		}
		SPMenu.RenderNavigationEndTag(output);
	}

	private static void RenderEditPropertiesMenu(HtmlTextWriter output, bool renderPopup, bool renderSubMenu, SPWebPartManager spWebPartManager)
	{
		if (spWebPartManager == null)
		{
			throw new ArgumentNullException();
		}
		if (!spWebPartManager.ValidZonesAvailableEdit)
		{
			return;
		}
		int num = 0;
		if (renderPopup)
		{
			HtcMenu.RenderPopupBeginTag(output, renderSubMenu, "MSOMenu_EditPropertiesMenu");
		}
		else
		{
			SPMenu.RenderNavigationBeginTag(output);
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart webPart in spWebPartManager.WebParts)
		{
			if (!spWebPartManager.CanEditWebPartProperties(webPart) || webPart.IsClosed)
			{
				continue;
			}
			num++;
			string effectiveTitleUnencoded = WebPart.GetEffectiveTitleUnencoded(webPart);
			string text = null;
			if (renderPopup)
			{
				if (effectiveTitleUnencoded != null && effectiveTitleUnencoded.Length > 41)
				{
					text = Utility.FakeHTMLEllipsis(effectiveTitleUnencoded, 41);
				}
				else if (effectiveTitleUnencoded != null)
				{
					text = effectiveTitleUnencoded;
				}
				if (text == null)
				{
					text = string.Empty;
				}
				output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEventInternal(webPart, WebPartManager.EditDisplayMode, PostbackSource.HeaderProperties)), fEndode: false);
				HtcMenuOption.RenderAsPopup(output, text);
			}
			else
			{
				string showToolPaneEventInternal = ToolPane.GetShowToolPaneEventInternal(webPart, WebPartManager.EditDisplayMode, PostbackSource.SettingsProperties);
				text = ((effectiveTitleUnencoded != null) ? Utility.FakeHTMLEllipsis(effectiveTitleUnencoded, 25) : string.Empty);
				SPMenuOption.RenderAsNavigation(SPHttpUtility.HtmlEncode(text), null, showToolPaneEventInternal, "MSOMenu_Edit" + webPart.ID, output, needsEncoding: false);
			}
		}
		if (num == 0)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", fEncode: false);
			if (renderPopup)
			{
				HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("NoPartsOnPage"));
			}
			else
			{
				SPMenuOption.RenderAsNavigation(WebPartPageResource.GetString("NoPartsOnPage"), null, null, null, output);
			}
		}
		if (renderPopup)
		{
			HtcMenu.RenderPopupEndTag(output, renderSubMenu);
		}
		else
		{
			SPMenu.RenderNavigationEndTag(output);
		}
	}

	private static void RenderAdministrativeSettingsNavigationMenu(HtmlTextWriter output, SPWebPartManager spWebPartManager)
	{
		if (!spWebPartManager.ValidSwitchModes && !spWebPartManager.HasPersonalizedParts)
		{
			return;
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		if (spWebPartManager.ValidSwitchModes)
		{
			bool customizationMode = spWebPartManager.CustomizationMode;
			SPMenuOption.RenderAdministrativeAsNavigation(WebPartPageResource.GetString("SharedView"), WebPartPageResource.GetString("SwitchToSharedView"), "javascript:MSOMode_SetMode(true)", output, customizationMode, "_CUSTOMIZE");
			SPMenuOption.RenderAdministrativeAsNavigation(WebPartPageResource.GetString("PersonalView"), WebPartPageResource.GetString("SwitchToPersonalView"), "javascript:MSOMode_SetMode(false)", output, !customizationMode, "_PERSONAL");
		}
		if (spWebPartManager.HasPersonalizedParts)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2", fEncode: false);
			if (Utility.IsBidiWeb())
			{
				output.AddAttribute(HtmlTextWriterAttribute.Align, "right", fEncode: false);
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Align, "left", fEncode: false);
			}
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "CurrentReset", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "UserButton", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Onclick, "MSOWebPartPage_RestorePageDefault()", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Type, "button", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Name, "CurrentUserMode", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RestoreDefaultsMenuOptionTooltip")), fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Value, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RestoreDefaultsMenuOption")), fEncode: false);
			output.AddStyleAttribute("cursor", "hand");
			output.RenderBeginTag(HtmlTextWriterTag.Input);
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}
		output.RenderEndTag();
		output.RenderEndTag();
	}

	private static void RenderCompatibleWebPartMenu(HtmlTextWriter output, bool renderPopup, bool renderSubMenu, GroupCompatibility sGroup, SPWebPartManager spWebPartManager, System.Web.UI.WebControls.WebParts.WebPart sourceWp, int groupCount)
	{
		foreach (WPCompatibility key in sGroup.TargetGroupsHash.Keys)
		{
			bool isConnected = false;
			string toolTip = string.Empty;
			if (key.ShouldShowWpAsTarget(sGroup, ref isConnected, ref toolTip))
			{
				output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ConnectionDesigner.GetConnectionsScriptFunctionStep1(sourceWp, sGroup, key, isConnected)), fEndode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Id, SPWebPartManager.GetQualifier(sourceWp) + "_TargetPart_" + SPWebPartManager.GetQualifier(key.SourceWebPart) + "_" + groupCount, fEncode: false);
				if (toolTip.Length != 0)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", fEncode: false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(toolTip), fEncode: false);
				}
				if (isConnected)
				{
					output.AddAttribute("checked", "true", fEndode: false);
				}
				string text = WebPart.GetEffectiveTitleUnencoded(key.SourceWebPart);
				if (text == null)
				{
					text = string.Empty;
				}
				HtcMenuOption.RenderAsPopup(output, Utility.FakeHTMLEllipsis(text, 41));
			}
		}
	}

	private static void RenderInterfaceGroupsMenu(HtmlTextWriter output, bool renderPopup, bool renderSubMenu, SPWebPartManager spWebPartManager, WPCompatibility wpCompatibility)
	{
		if (wpCompatibility == null || wpCompatibility.CompatibleGroupHash == null)
		{
			return;
		}
		System.Web.UI.WebControls.WebParts.WebPart sourceWebPart = wpCompatibility.SourceWebPart;
		int num = 0;
		ArrayList interfaceGroups = spWebPartManager.GetInterfaceGroups(sourceWebPart);
		foreach (InterfaceGroup item in interfaceGroups)
		{
			num++;
			GroupCompatibility groupCompatibility = wpCompatibility.CompatibleGroupHash[item.InterfaceGroupName] as GroupCompatibility;
			output.AddAttribute(HtmlTextWriterAttribute.Id, SPWebPartManager.GetQualifier(wpCompatibility.SourceWebPart) + "_GROUP" + num, fEncode: false);
			bool flag = groupCompatibility.ShouldEnableGpAsSource();
			if (flag || groupCompatibility.HasCrossPageConnection)
			{
				if (groupCompatibility.ConnectedToList.Count > 0 || groupCompatibility.HasCrossPageConnection)
				{
					output.AddAttribute("checked", "true", fEndode: false);
				}
				HtcSubMenu.RenderPopupBeginTag(output, Utility.FakeHTMLEllipsis(item.IGMenuLabel, 41));
				if (flag && groupCompatibility.HasAtleastOneEnabledTargetWp)
				{
					RenderCompatibleWebPartMenu(output, renderPopup: true, renderSubMenu: true, groupCompatibility, spWebPartManager, wpCompatibility.SourceWebPart, num);
				}
				if (groupCompatibility.HasCrossPageConnection)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", fEncode: false);
					output.AddAttribute("checked", "true", fEndode: false);
					output.AddAttribute(HtmlTextWriterAttribute.Id, SPWebPartManager.GetQualifier(wpCompatibility.SourceWebPart) + "_CrossPage", fEncode: false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("CommunicationToolTipCrossPageConnectionMenuOption")), fEncode: false);
					HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("CommunicationCrossPageConnectionMenuOption"));
				}
				HtcSubMenu.RenderPopupEndTag(output);
			}
			else
			{
				HtcMenu.RenderPopupBeginTag(output, renderSubMenu, null);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "sp-menu-disabled");
				output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", fEncode: false);
				string valueToEncode = ((!spWebPartManager.PersonalizationMode || SPWebPartManager.GetSPWebPartType(wpCompatibility.SourceWebPart) == WebPartType.OnlyForMe) ? WebPartPageResource.GetString("CommunicationToolTipNoCompatibleParts", Utility.FakeHTMLEllipsis(item.IGMenuLabel, 41)) : WebPartPageResource.GetString("CommunicationToolTipSwitchToSharedView", Utility.FakeHTMLEllipsis(item.IGMenuLabel, 41)));
				output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
				HtcMenuOption.RenderAsPopup(output, Utility.FakeHTMLEllipsis(item.IGMenuLabel, 41));
				HtcMenu.RenderPopupEndTag(output, renderSubMenu);
			}
		}
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	private static void RenderConnectionsMenu(HtmlTextWriter output, bool renderPopup, bool renderSubMenu, SPWebPartManager spWebPartManager, System.Web.UI.WebControls.WebParts.WebPart part)
	{
		bool flag = true;
		if (spWebPartManager == null || part == null)
		{
			throw new ArgumentNullException();
		}
		if (!spWebPartManager.InDesignMode || !spWebPartManager.Web.AllowP2P)
		{
			return;
		}
		if (spWebPartManager.ConnectionDesigner != null && !spWebPartManager.DisableConnectionsMenus && spWebPartManager.ConnectionDesigner.ShouldEnableWpAsSource(part) && spWebPartManager.HasInZoneConnectibleParts)
		{
			WPCompatibility compatibilityForWp = spWebPartManager.ConnectionDesigner.GetCompatibilityForWp(part);
			if (compatibilityForWp != null && compatibilityForWp.CompatibleGroupHash != null)
			{
				HtcMenu.RenderPopupBeginTag(output, renderSubMenu, "MSOMenu_Connections" + SPWebPartManager.GetDomObjectID(part));
				foreach (GroupCompatibility value in compatibilityForWp.CompatibleGroupHash.Values)
				{
					if (value.ConnectedToList.Count > 0 || value.HasCrossPageConnection)
					{
						output.AddAttribute("checked", "true", fEndode: false);
						break;
					}
				}
				output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_Connections", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOConnMenu_" + SPWebPartManager.GetQualifier(part), fEncode: false);
				HtcSubMenu.RenderPopupBeginTag(output, WebPartPageResource.GetString("Connections"));
				RenderInterfaceGroupsMenu(output, renderPopup: true, renderSubMenu: true, spWebPartManager, compatibilityForWp);
				HtcSubMenu.RenderPopupEndTag(output);
				HtcMenu.RenderPopupEndTag(output, renderSubMenu);
				flag = false;
			}
		}
		if (flag)
		{
			HtcMenu.RenderPopupBeginTag(output, renderSubMenu, "MSOMenu_Connections" + SPWebPartManager.GetDomObjectID(part));
			string empty = string.Empty;
			empty = ((spWebPartManager.ConnectionError.Length <= 0) ? WebPartPageResource.GetString("CommunicationToolTipNoInterfacesImplemented") : WebPartPageResource.GetString("CommunicationToolTipErrorOccured"));
			output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "sp-menu-disabled");
			output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(empty), fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_Connections", fEncode: false);
			HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("Connections"));
			HtcMenu.RenderPopupEndTag(output, renderSubMenu);
		}
	}

	public static void Render(MenuName renderMenuName, HtmlTextWriter output, bool renderPopup, SPWebPartManager spWebPartManager, System.Web.UI.WebControls.WebParts.WebPart part)
	{
		switch (renderMenuName)
		{
		case MenuName.Settings:
			RenderSettingsMenu(output, spWebPartManager);
			break;
		case MenuName.AddWebPart:
			RenderAddWebPartNavigationMenu(output, spWebPartManager);
			break;
		case MenuName.EditPropertiesShared:
		case MenuName.EditPropertiesPersonal:
			RenderEditPropertiesMenu(output, renderPopup, renderSubMenu: false, spWebPartManager);
			break;
		case MenuName.AdministrativeSettings:
			RenderAdministrativeSettingsNavigationMenu(output, spWebPartManager);
			break;
		case MenuName.Connections:
			if (spWebPartManager.GetPermissions(part) != Permissions.None)
			{
				RenderConnectionsMenu(output, renderPopup, renderSubMenu: false, spWebPartManager, part);
			}
			break;
		case MenuName.WebPart:
			break;
		}
	}

	public static string GetTitle(MenuName renderMenuName)
	{
		return renderMenuName switch
		{
			MenuName.AddWebPart => WebPartPageResource.GetString("AddWebParts"), 
			MenuName.EditPropertiesShared => WebPartPageResource.GetString("ModifySharedWebParts"), 
			MenuName.EditPropertiesPersonal => WebPartPageResource.GetString("ModifyMyWebParts"), 
			MenuName.AdministrativeSettings => WebPartPageResource.GetString("EditAdminSettings"), 
			MenuName.WebPart => WebPartPageResource.GetString("Options"), 
			_ => string.Empty, 
		};
	}
}
