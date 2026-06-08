using System;
using System.Collections;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages.Communication;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F15 RID: 12053
	internal class SPMenuCollection
	{
		// Token: 0x0601D246 RID: 119366 RVA: 0x009F85A8 File Offset: 0x009F67A8
		internal static string AddAttributeToString(string attributeString, string newAttribute, string newValue)
		{
			string text = attributeString;
			attributeString = string.Concat(new string[] { text, newAttribute, "=\"", newValue, "\" " });
			return attributeString;
		}

		// Token: 0x0601D247 RID: 119367 RVA: 0x009F85E4 File Offset: 0x009F67E4
		private static void RenderSettingsMenu(HtmlTextWriter output, SPWebPartManager spWebPartManager)
		{
			if (!spWebPartManager.HeaderPartMenuRendered)
			{
				bool personalizationMode = spWebPartManager.PersonalizationMode;
				bool customizationMode = spWebPartManager.CustomizationMode;
				HtcMenu.RenderPopupBeginTag(output, false, "MSOMenu_SettingsMenu");
				if (spWebPartManager.ValidZonesAvailableAdd)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_AddWebParts", false);
					HtcSubMenu.RenderPopupBeginTag(output, WebPartPageResource.GetString("AddWebParts"));
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_BrowseGallery", false);
					output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEvent(null, WebPartManager.CatalogDisplayMode)), false);
					HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("Browse"));
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_SearchGallery", false);
					output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEvent(null, SPWebPartManager.GallerySearchDisplayMode)), false);
					HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("Search"));
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_ImportGallery", false);
					output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEvent(null, SPWebPartManager.ImportDisplayMode)), false);
					HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("Import"));
					HtcSubMenu.RenderPopupEndTag(output);
					HtcMenuSeparator.RenderAsPopupStatic(output);
				}
				if (spWebPartManager.ValidZonesAvailableLayout)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_LayoutMenuOption", false);
					output.AddAttribute("onMenuClick", "MSOLayout_ToggleLayoutMode()", false);
					if (spWebPartManager.toolPane != null && spWebPartManager.toolPane.NeedLayoutCanvas)
					{
						output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", false);
					}
					if (spWebPartManager.InDesignMode)
					{
						output.AddAttribute("checked", "true", false);
					}
					HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("DesignThisPage"));
					HtcMenuSeparator.RenderAsPopupStatic(output);
				}
				if (spWebPartManager.ValidZonesAvailableEdit)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_ModifyWebParts", false);
					HtcSubMenu.RenderPopupBeginTag(output, WebPartPageResource.GetString(personalizationMode ? "ModifyMyWebParts" : "ModifySharedWebParts"));
					SPMenuCollection.RenderEditPropertiesMenu(output, true, true, spWebPartManager);
					HtcSubMenu.RenderPopupEndTag(output);
					HtcMenuSeparator.RenderAsPopupStatic(output);
				}
				if (spWebPartManager.ValidSwitchModes)
				{
					string @string = WebPartPageResource.GetString("SharedView");
					string text = WebPartPageResource.GetString("SwitchToSharedView");
					string string2 = WebPartPageResource.GetString("PersonalView");
					string text2 = WebPartPageResource.GetString("SwitchToPersonalView");
					string string3 = WebPartPageResource.GetString("Selected");
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_ChangesAllUsers", false);
					output.AddAttribute("iconAltText", SPHttpUtility.HtmlEncode(@string), false);
					string text3;
					if (customizationMode)
					{
						output.AddAttribute("iconSrc", SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/AllUsrCk.gif")), false);
						text = text + " " + string3;
						text3 = "return;";
					}
					else
					{
						output.AddAttribute("iconSrc", SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/AllUsr.gif")), false);
						text3 = "javascript:MSOMode_SetMode(true)";
					}
					output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(text3), false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(text), false);
					HtcMenuOption.RenderAsPopup(output, @string);
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_ChangesOnlyMe", false);
					output.AddAttribute("iconAltText", SPHttpUtility.HtmlEncode(string2), false);
					string text4;
					if (personalizationMode)
					{
						output.AddAttribute("iconSrc", SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/PerUsrCk.gif")), false);
						text2 = text2 + " " + string3;
						text4 = "return;";
					}
					else
					{
						output.AddAttribute("iconSrc", SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative("images/PerUsr.gif")), false);
						text4 = "javascript:MSOMode_SetMode(false)";
					}
					output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(text4), false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(text2), false);
					HtcMenuOption.RenderAsPopup(output, string2);
				}
				if (spWebPartManager.HasPersonalizedParts && ((personalizationMode && spWebPartManager.ValidZonesAvailableEdit) || !spWebPartManager.CanPersonalizeWebParts))
				{
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_RestoreDefaults", false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RestoreDefaultsMenuOptionTooltip")), false);
					output.AddAttribute("onMenuClick", "MSOWebPartPage_RestorePageDefault()", false);
					HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("RestoreDefaultsMenuOption"));
				}
				HtcMenu.RenderPopupEndTag(output, false);
				spWebPartManager.HeaderPartMenuRendered = true;
			}
		}

		// Token: 0x0601D248 RID: 119368 RVA: 0x009F89B8 File Offset: 0x009F6BB8
		private static void RenderAddWebPartNavigationMenu(HtmlTextWriter output, SPWebPartManager spWebPartManager)
		{
			if (spWebPartManager.ValidZonesAvailableAdd)
			{
				SPMenu.RenderNavigationBeginTag(output);
				SPMenuOption.RenderAsNavigation(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Browse")), null, ToolPane.GetShowToolPaneEventInternal(null, WebPartManager.CatalogDisplayMode, PostbackSource.SettingsFindWebPart), "MSOMenu_BrowseGallery", output, false);
				SPMenuOption.RenderAsNavigation(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Search")), null, ToolPane.GetShowToolPaneEventInternal(null, SPWebPartManager.GallerySearchDisplayMode, PostbackSource.SettingsFindWebPart), "MSOMenu_SearchGallery", output, false);
				SPMenuOption.RenderAsNavigation(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Import")), null, ToolPane.GetShowToolPaneEventInternal(null, SPWebPartManager.ImportDisplayMode, PostbackSource.SettingsFindWebPart), "MSOMenu_ImportGallery", output, false);
				ArrayList arrayList = ToolPane.CreateToolbarButtons(spWebPartManager, SPWebPartManager.NavigationDisplayMode, false, true);
				if (arrayList != null && arrayList.Count > 0)
				{
					foreach (object obj in arrayList)
					{
						ToolBarButton toolBarButton = (ToolBarButton)obj;
						SPMenuOption.RenderAsNavigation(toolBarButton.Caption, null, toolBarButton.OnClick, "", output);
					}
				}
				SPMenu.RenderNavigationEndTag(output);
			}
		}

		// Token: 0x0601D249 RID: 119369 RVA: 0x009F8ACC File Offset: 0x009F6CCC
		private static void RenderEditPropertiesMenu(HtmlTextWriter output, bool renderPopup, bool renderSubMenu, SPWebPartManager spWebPartManager)
		{
			if (spWebPartManager == null)
			{
				throw new ArgumentNullException();
			}
			if (spWebPartManager.ValidZonesAvailableEdit)
			{
				int num = 0;
				if (renderPopup)
				{
					HtcMenu.RenderPopupBeginTag(output, renderSubMenu, "MSOMenu_EditPropertiesMenu");
				}
				else
				{
					SPMenu.RenderNavigationBeginTag(output);
				}
				foreach (object obj in spWebPartManager.WebParts)
				{
					WebPart webPart = (WebPart)obj;
					if (spWebPartManager.CanEditWebPartProperties(webPart) && !webPart.IsClosed)
					{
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
							output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ToolPane.GetShowToolPaneEventInternal(webPart, WebPartManager.EditDisplayMode, PostbackSource.HeaderProperties)), false);
							HtcMenuOption.RenderAsPopup(output, text);
						}
						else
						{
							string showToolPaneEventInternal = ToolPane.GetShowToolPaneEventInternal(webPart, WebPartManager.EditDisplayMode, PostbackSource.SettingsProperties);
							text = ((effectiveTitleUnencoded != null) ? Utility.FakeHTMLEllipsis(effectiveTitleUnencoded, 25) : string.Empty);
							SPMenuOption.RenderAsNavigation(SPHttpUtility.HtmlEncode(text), null, showToolPaneEventInternal, "MSOMenu_Edit" + webPart.ID, output, false);
						}
					}
				}
				if (num == 0)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", false);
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
					return;
				}
				SPMenu.RenderNavigationEndTag(output);
			}
		}

		// Token: 0x0601D24A RID: 119370 RVA: 0x009F8C58 File Offset: 0x009F6E58
		private static void RenderAdministrativeSettingsNavigationMenu(HtmlTextWriter output, SPWebPartManager spWebPartManager)
		{
			if (spWebPartManager.ValidSwitchModes || spWebPartManager.HasPersonalizedParts)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", false);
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
					output.AddAttribute(HtmlTextWriterAttribute.Colspan, "2", false);
					if (Utility.IsBidiWeb())
					{
						output.AddAttribute(HtmlTextWriterAttribute.Align, "right", false);
					}
					else
					{
						output.AddAttribute(HtmlTextWriterAttribute.Align, "left", false);
					}
					output.RenderBeginTag(HtmlTextWriterTag.Td);
					output.AddAttribute(HtmlTextWriterAttribute.Id, "CurrentReset", false);
					output.AddAttribute(HtmlTextWriterAttribute.Class, "UserButton", false);
					output.AddAttribute(HtmlTextWriterAttribute.Onclick, "MSOWebPartPage_RestorePageDefault()", false);
					output.AddAttribute(HtmlTextWriterAttribute.Type, "button", false);
					output.AddAttribute(HtmlTextWriterAttribute.Name, "CurrentUserMode", false);
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RestoreDefaultsMenuOptionTooltip")), false);
					output.AddAttribute(HtmlTextWriterAttribute.Value, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("RestoreDefaultsMenuOption")), false);
					output.AddStyleAttribute("cursor", "hand");
					output.RenderBeginTag(HtmlTextWriterTag.Input);
					output.RenderEndTag();
					output.RenderEndTag();
					output.RenderEndTag();
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}

		// Token: 0x0601D24B RID: 119371 RVA: 0x009F8DEC File Offset: 0x009F6FEC
		private static void RenderCompatibleWebPartMenu(HtmlTextWriter output, bool renderPopup, bool renderSubMenu, GroupCompatibility sGroup, SPWebPartManager spWebPartManager, WebPart sourceWp, int groupCount)
		{
			foreach (object obj in sGroup.TargetGroupsHash.Keys)
			{
				WPCompatibility wpcompatibility = (WPCompatibility)obj;
				bool flag = false;
				string empty = string.Empty;
				bool flag2 = wpcompatibility.ShouldShowWpAsTarget(sGroup, ref flag, ref empty);
				if (flag2)
				{
					output.AddAttribute("onMenuClick", SPHttpUtility.NoEncode(ConnectionDesigner.GetConnectionsScriptFunctionStep1(sourceWp, sGroup, wpcompatibility, flag)), false);
					output.AddAttribute(HtmlTextWriterAttribute.Id, string.Concat(new object[]
					{
						SPWebPartManager.GetQualifier(sourceWp),
						"_TargetPart_",
						SPWebPartManager.GetQualifier(wpcompatibility.SourceWebPart),
						"_",
						groupCount
					}), false);
					if (empty.Length != 0)
					{
						output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", false);
						output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(empty), false);
					}
					if (flag)
					{
						output.AddAttribute("checked", "true", false);
					}
					string text = WebPart.GetEffectiveTitleUnencoded(wpcompatibility.SourceWebPart);
					if (text == null)
					{
						text = string.Empty;
					}
					HtcMenuOption.RenderAsPopup(output, Utility.FakeHTMLEllipsis(text, 41));
				}
			}
		}

		// Token: 0x0601D24C RID: 119372 RVA: 0x009F8F40 File Offset: 0x009F7140
		private static void RenderInterfaceGroupsMenu(HtmlTextWriter output, bool renderPopup, bool renderSubMenu, SPWebPartManager spWebPartManager, WPCompatibility wpCompatibility)
		{
			if (wpCompatibility != null && wpCompatibility.CompatibleGroupHash != null)
			{
				WebPart sourceWebPart = wpCompatibility.SourceWebPart;
				int num = 0;
				ArrayList interfaceGroups = spWebPartManager.GetInterfaceGroups(sourceWebPart);
				foreach (object obj in interfaceGroups)
				{
					InterfaceGroup interfaceGroup = (InterfaceGroup)obj;
					num++;
					GroupCompatibility groupCompatibility = wpCompatibility.CompatibleGroupHash[interfaceGroup.InterfaceGroupName] as GroupCompatibility;
					output.AddAttribute(HtmlTextWriterAttribute.Id, SPWebPartManager.GetQualifier(wpCompatibility.SourceWebPart) + "_GROUP" + num, false);
					bool flag = groupCompatibility.ShouldEnableGpAsSource();
					if (flag || groupCompatibility.HasCrossPageConnection)
					{
						if (groupCompatibility.ConnectedToList.Count > 0 || groupCompatibility.HasCrossPageConnection)
						{
							output.AddAttribute("checked", "true", false);
						}
						HtcSubMenu.RenderPopupBeginTag(output, Utility.FakeHTMLEllipsis(interfaceGroup.IGMenuLabel, 41));
						if (flag && groupCompatibility.HasAtleastOneEnabledTargetWp)
						{
							SPMenuCollection.RenderCompatibleWebPartMenu(output, true, true, groupCompatibility, spWebPartManager, wpCompatibility.SourceWebPart, num);
						}
						if (groupCompatibility.HasCrossPageConnection)
						{
							output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", false);
							output.AddAttribute("checked", "true", false);
							output.AddAttribute(HtmlTextWriterAttribute.Id, SPWebPartManager.GetQualifier(wpCompatibility.SourceWebPart) + "_CrossPage", false);
							output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("CommunicationToolTipCrossPageConnectionMenuOption")), false);
							HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("CommunicationCrossPageConnectionMenuOption"));
						}
						HtcSubMenu.RenderPopupEndTag(output);
					}
					else
					{
						HtcMenu.RenderPopupBeginTag(output, renderSubMenu, null);
						output.AddAttribute(HtmlTextWriterAttribute.Class, "sp-menu-disabled");
						output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", false);
						string text;
						if (spWebPartManager.PersonalizationMode && SPWebPartManager.GetSPWebPartType(wpCompatibility.SourceWebPart) != WebPartType.OnlyForMe)
						{
							text = WebPartPageResource.GetString("CommunicationToolTipSwitchToSharedView", new object[] { Utility.FakeHTMLEllipsis(interfaceGroup.IGMenuLabel, 41) });
						}
						else
						{
							text = WebPartPageResource.GetString("CommunicationToolTipNoCompatibleParts", new object[] { Utility.FakeHTMLEllipsis(interfaceGroup.IGMenuLabel, 41) });
						}
						output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(text), false);
						HtcMenuOption.RenderAsPopup(output, Utility.FakeHTMLEllipsis(interfaceGroup.IGMenuLabel, 41));
						HtcMenu.RenderPopupEndTag(output, renderSubMenu);
					}
				}
			}
		}

		// Token: 0x0601D24D RID: 119373 RVA: 0x009F91B0 File Offset: 0x009F73B0
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		private static void RenderConnectionsMenu(HtmlTextWriter output, bool renderPopup, bool renderSubMenu, SPWebPartManager spWebPartManager, WebPart part)
		{
			bool flag = true;
			if (spWebPartManager == null || part == null)
			{
				throw new ArgumentNullException();
			}
			if (spWebPartManager.InDesignMode && spWebPartManager.Web.AllowP2P)
			{
				if (spWebPartManager.ConnectionDesigner != null && !spWebPartManager.DisableConnectionsMenus && spWebPartManager.ConnectionDesigner.ShouldEnableWpAsSource(part) && spWebPartManager.HasInZoneConnectibleParts)
				{
					WPCompatibility compatibilityForWp = spWebPartManager.ConnectionDesigner.GetCompatibilityForWp(part);
					if (compatibilityForWp != null && compatibilityForWp.CompatibleGroupHash != null)
					{
						HtcMenu.RenderPopupBeginTag(output, renderSubMenu, "MSOMenu_Connections" + SPWebPartManager.GetDomObjectID(part));
						foreach (object obj in compatibilityForWp.CompatibleGroupHash.Values)
						{
							GroupCompatibility groupCompatibility = (GroupCompatibility)obj;
							if (groupCompatibility.ConnectedToList.Count > 0 || groupCompatibility.HasCrossPageConnection)
							{
								output.AddAttribute("checked", "true", false);
								break;
							}
						}
						output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_Connections", false);
						output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOConnMenu_" + SPWebPartManager.GetQualifier(part), false);
						HtcSubMenu.RenderPopupBeginTag(output, WebPartPageResource.GetString("Connections"));
						SPMenuCollection.RenderInterfaceGroupsMenu(output, true, true, spWebPartManager, compatibilityForWp);
						HtcSubMenu.RenderPopupEndTag(output);
						HtcMenu.RenderPopupEndTag(output, renderSubMenu);
						flag = false;
					}
				}
				if (flag)
				{
					HtcMenu.RenderPopupBeginTag(output, renderSubMenu, "MSOMenu_Connections" + SPWebPartManager.GetDomObjectID(part));
					string text = string.Empty;
					if (spWebPartManager.ConnectionError.Length > 0)
					{
						text = WebPartPageResource.GetString("CommunicationToolTipErrorOccured");
					}
					else
					{
						text = WebPartPageResource.GetString("CommunicationToolTipNoInterfacesImplemented");
					}
					output.AddAttribute(HtmlTextWriterAttribute.Disabled, "true", false);
					output.AddAttribute(HtmlTextWriterAttribute.Class, "sp-menu-disabled");
					output.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(text), false);
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOMenu_Connections", false);
					HtcMenuOption.RenderAsPopup(output, WebPartPageResource.GetString("Connections"));
					HtcMenu.RenderPopupEndTag(output, renderSubMenu);
				}
			}
		}

		// Token: 0x0601D24E RID: 119374 RVA: 0x009F93B8 File Offset: 0x009F75B8
		public static void Render(SPMenuCollection.MenuName renderMenuName, HtmlTextWriter output, bool renderPopup, SPWebPartManager spWebPartManager, WebPart part)
		{
			switch (renderMenuName)
			{
			case SPMenuCollection.MenuName.Settings:
				SPMenuCollection.RenderSettingsMenu(output, spWebPartManager);
				return;
			case SPMenuCollection.MenuName.AddWebPart:
				SPMenuCollection.RenderAddWebPartNavigationMenu(output, spWebPartManager);
				return;
			case SPMenuCollection.MenuName.EditPropertiesShared:
			case SPMenuCollection.MenuName.EditPropertiesPersonal:
				SPMenuCollection.RenderEditPropertiesMenu(output, renderPopup, false, spWebPartManager);
				return;
			case SPMenuCollection.MenuName.AdministrativeSettings:
				SPMenuCollection.RenderAdministrativeSettingsNavigationMenu(output, spWebPartManager);
				return;
			case SPMenuCollection.MenuName.WebPart:
				break;
			case SPMenuCollection.MenuName.Connections:
				if (spWebPartManager.GetPermissions(part) != Permissions.None)
				{
					SPMenuCollection.RenderConnectionsMenu(output, renderPopup, false, spWebPartManager, part);
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x0601D24F RID: 119375 RVA: 0x009F9424 File Offset: 0x009F7624
		public static string GetTitle(SPMenuCollection.MenuName renderMenuName)
		{
			switch (renderMenuName)
			{
			case SPMenuCollection.MenuName.AddWebPart:
				return WebPartPageResource.GetString("AddWebParts");
			case SPMenuCollection.MenuName.EditPropertiesShared:
				return WebPartPageResource.GetString("ModifySharedWebParts");
			case SPMenuCollection.MenuName.EditPropertiesPersonal:
				return WebPartPageResource.GetString("ModifyMyWebParts");
			case SPMenuCollection.MenuName.AdministrativeSettings:
				return WebPartPageResource.GetString("EditAdminSettings");
			case SPMenuCollection.MenuName.WebPart:
				return WebPartPageResource.GetString("Options");
			default:
				return string.Empty;
			}
		}

		// Token: 0x0401879B RID: 100251
		internal const string MenuQualifier = "MSOMenu_";

		// Token: 0x0401879C RID: 100252
		internal const string SettingsMenuID = "MSOMenu_SettingsMenu";

		// Token: 0x0401879D RID: 100253
		internal const string WebPartMenuID = "MSOMenu_WebPartMenu";

		// Token: 0x0401879E RID: 100254
		internal const string RestoreOptionID = "MSOMenu_Restore";

		// Token: 0x0401879F RID: 100255
		internal const string MinimizeOptionID = "MSOMenu_Minimize";

		// Token: 0x040187A0 RID: 100256
		internal const string EditOptionID = "MSOMenu_Edit";

		// Token: 0x040187A1 RID: 100257
		internal const string ExportOptionID = "MSOMenu_Export";

		// Token: 0x040187A2 RID: 100258
		internal const string HelpOptionID = "MSOMenu_Help";

		// Token: 0x040187A3 RID: 100259
		internal const string CloseOptionID = "MSOMenu_Close";

		// Token: 0x040187A4 RID: 100260
		internal const string DeleteOptionID = "MSOMenu_Delete";

		// Token: 0x040187A5 RID: 100261
		internal const string RestorePartDefaultsOptionID = "MSOMenu_RestorePartDefaults";

		// Token: 0x040187A6 RID: 100262
		internal const string ConnectionsOptionID = "MSOMenu_Connections";

		// Token: 0x040187A7 RID: 100263
		private const string _editPropertiesMenuID = "MSOMenu_EditPropertiesMenu";

		// Token: 0x040187A8 RID: 100264
		private const string _modifyWebPartsSubMenuOptionID = "MSOMenu_ModifyWebParts";

		// Token: 0x040187A9 RID: 100265
		private const string _addWebPartsOptionID = "MSOMenu_AddWebParts";

		// Token: 0x040187AA RID: 100266
		private const string _browseGalleryOptionID = "MSOMenu_BrowseGallery";

		// Token: 0x040187AB RID: 100267
		private const string _searchGalleryOptionID = "MSOMenu_SearchGallery";

		// Token: 0x040187AC RID: 100268
		private const string _importGalleryOptionID = "MSOMenu_ImportGallery";

		// Token: 0x040187AD RID: 100269
		private const string _restoreDefaultsOptionID = "MSOMenu_RestoreDefaults";

		// Token: 0x040187AE RID: 100270
		private const string _layoutToggleID = "MSOMenu_LayoutMenuOption";

		// Token: 0x040187AF RID: 100271
		private const string _changesForAllUsersOptionID = "MSOMenu_ChangesAllUsers";

		// Token: 0x040187B0 RID: 100272
		private const string _changesForOnlyMeOptionID = "MSOMenu_ChangesOnlyMe";

		// Token: 0x040187B1 RID: 100273
		private const string _restoreDefaultsFunctionName = "MSOWebPartPage_RestorePageDefault";

		// Token: 0x040187B2 RID: 100274
		private const int _menuTruncateLength = 41;

		// Token: 0x040187B3 RID: 100275
		internal const string MenuClickAttributeName = "onMenuClick";

		// Token: 0x02002F16 RID: 12054
		internal enum MenuName
		{
			// Token: 0x040187B5 RID: 100277
			Settings,
			// Token: 0x040187B6 RID: 100278
			AddWebPart,
			// Token: 0x040187B7 RID: 100279
			EditPropertiesShared,
			// Token: 0x040187B8 RID: 100280
			EditPropertiesPersonal,
			// Token: 0x040187B9 RID: 100281
			AdministrativeSettings,
			// Token: 0x040187BA RID: 100282
			WebPart,
			// Token: 0x040187BB RID: 100283
			Connections
		}
	}
}
