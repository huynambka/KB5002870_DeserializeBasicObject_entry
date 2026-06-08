using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class SPChrome : WebPartChrome
{
	internal class SPChromeHelper
	{
		private WebPartZone _zone;

		private System.Web.UI.WebControls.WebParts.WebPart _part;

		private Menu _menu;

		private SPWebPartManager _spWebPartManager;

		private SPWeb _web;

		private bool _designTimeHtml;

		private WebPartChrome _webPartChrome;

		private string _partWidth;

		private bool _showLayoutCanvas;

		private bool _showZoneLines;

		private bool _inWikiEditMode;

		private bool _hasCustomizedMenu;

		private bool _hasCustomWidth;

		private PartChromeType _effectiveChromeType;

		private CssStyles _styles;

		private static CssStyles _stylesStandard;

		private static CssStyles _stylesTitleOnly;

		private static CssStyles _stylesBorderOnly;

		private static CssStyles _stylesNone;

		private bool? m_use15upRendering = null;

		private string WebPartTitleID => "WebPartTitle" + SPWebPartManager.GetQualifier(_part);

		private string WebPartZoneCellID => "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(_part);

		private string WebPartMenuLinkID => SPWebPartManager.GetDomObjectID(_part) + "_MenuLink";

		private string WebPartMenuControlBoxID => SPWebPartManager.GetDomObjectID(_part) + "_MenuControlBox";

		private string WebPartSelectionCbxID => "SelectionCbxWebPart" + SPWebPartManager.GetQualifier(_part);

		internal bool DownLevelRender => SmartControl.GetDownLevelRender(_spWebPartManager);

		private BrowserType BrowserType => SmartControl.GetBrowserType(_spWebPartManager);

		private CssStyles ChromeStyles => _styles;

		private bool UseV15UpRendering
		{
			get
			{
				if (m_use15upRendering.HasValue)
				{
					return m_use15upRendering.Value;
				}
				m_use15upRendering = SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Site.CompatibilityLevel >= 15;
				return m_use15upRendering.Value;
			}
		}

		private bool EffectiveIsVisible
		{
			get
			{
				if (!((!_part.IsStandalone || !(_part is WebPart)) ? (!_part.Hidden) : ((WebPart)_part).IsVisible))
				{
					return _showZoneLines;
				}
				return true;
			}
		}

		private bool IsSelected => IsSelectedInternal(_part);

		private bool RenderMenuIn15Mode
		{
			get
			{
				if ((_spWebPartManager == null || !_spWebPartManager.InDesignMode) && !_inWikiEditMode)
				{
					return _hasCustomizedMenu;
				}
				return true;
			}
		}

		private bool CanUseLayout
		{
			get
			{
				if (_part is ErrorWebPart)
				{
					return false;
				}
				if (SPWebPartManager.GetAllowLayoutChange(_part) && _zone != null && _zone.CanUseLayout && _spWebPartManager != null)
				{
					return _spWebPartManager.GetPermissions(_part) != Permissions.None;
				}
				return false;
			}
		}

		private bool CustomToolPaneShowing => IsCustomToolPaneShowing(_part);

		private bool IsBidiLocale
		{
			[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
			[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
			get
			{
				return Utility.IsBidiLocale((uint)CultureInfo.CurrentUICulture.LCID);
			}
		}

		internal string GetWebPartMenuID(System.Web.UI.WebControls.WebParts.WebPart argPart)
		{
			return SPWebPartManager.GetDomObjectID(argPart) + "_Menu";
		}

		public SPChromeHelper(WebPartZone zone, WebPartManager webPartManager, SPWeb web, bool designTimeHtml)
		{
			SPChromeHelperCore(zone, webPartManager, web, designTimeHtml);
		}

		public SPChromeHelper(WebPartZone zone, WebPartManager webPartManager, SPWeb web, bool designTimeHtml, WebPartChrome webPartChrome)
		{
			_webPartChrome = webPartChrome;
			SPChromeHelperCore(zone, webPartManager, web, designTimeHtml);
		}

		private void SPChromeHelperCore(WebPartZone zone, WebPartManager webPartManager, SPWeb web, bool designTimeHtml)
		{
			_zone = zone;
			_spWebPartManager = webPartManager as SPWebPartManager;
			_web = web;
			_designTimeHtml = designTimeHtml;
		}

		private CssStyles CreateChromeStylesNone()
		{
			if (_stylesNone == null)
			{
				_stylesNone = new CssStylesNone();
			}
			return _stylesNone;
		}

		private CssStyles CreateChromeStylesBorderOnly()
		{
			if (_stylesBorderOnly == null)
			{
				_stylesBorderOnly = new CssStylesBorderOnly();
			}
			return _stylesBorderOnly;
		}

		private CssStyles CreateChromeStylesTitleOnly()
		{
			if (_stylesTitleOnly == null)
			{
				_stylesTitleOnly = new CssStylesTitleOnly();
			}
			return _stylesTitleOnly;
		}

		private CssStyles CreateChromeStylesStandard()
		{
			if (_stylesStandard == null)
			{
				_stylesStandard = new CssStyles();
			}
			return _stylesStandard;
		}

		internal Style CreateWebPartChromeStyle(System.Web.UI.WebControls.WebParts.WebPart webPart, PartChromeType chromeType)
		{
			CssStyles cssStyles = null;
			_effectiveChromeType = chromeType;
			switch (_effectiveChromeType)
			{
			case PartChromeType.None:
				cssStyles = CreateChromeStylesNone();
				break;
			case PartChromeType.BorderOnly:
				cssStyles = CreateChromeStylesBorderOnly();
				break;
			case PartChromeType.TitleOnly:
				cssStyles = CreateChromeStylesTitleOnly();
				break;
			case PartChromeType.TitleAndBorder:
				cssStyles = CreateChromeStylesStandard();
				break;
			}
			if (IsSelectedInternal(webPart))
			{
				cssStyles.CopyFrom(new CssStylesSelected());
			}
			return cssStyles;
		}

		private bool GetUseDefaultStyles(System.Web.UI.WebControls.WebParts.WebPart part, SPChromeSettings spChromeSettings)
		{
			WebPart webPart = part as WebPart;
			if (spChromeSettings != null && spChromeSettings._useDefaultStylesSet)
			{
				return spChromeSettings.UseDefaultStyles;
			}
			if (webPart != null)
			{
				return webPart.UseDefaultStyles;
			}
			if (part != null)
			{
				return true;
			}
			return false;
		}

		private bool GetOverflowAuto(System.Web.UI.WebControls.WebParts.WebPart part, SPChromeSettings spChromeSettings)
		{
			WebPart webPart = part as WebPart;
			if (spChromeSettings != null && spChromeSettings._overflowAutoSet)
			{
				return spChromeSettings.OverflowAuto;
			}
			if (webPart != null)
			{
				return webPart.OverFlowAutoInternal;
			}
			if (part != null)
			{
				return true;
			}
			return false;
		}

		internal Menu GetMenu(System.Web.UI.WebControls.WebParts.WebPart part, SPChromeSettings spChromeSettings)
		{
			return GetMenu(part, spChromeSettings, dontUseDefaultMenu: false);
		}

		internal Menu GetMenu(System.Web.UI.WebControls.WebParts.WebPart part, SPChromeSettings spChromeSettings, bool dontUseDefaultMenu)
		{
			Menu menu = null;
			if (spChromeSettings != null && spChromeSettings._menuAccessed)
			{
				return spChromeSettings.Menu;
			}
			return GetMenuToRender(part, dontUseDefaultMenu);
		}

		internal void SetupForRender(System.Web.UI.WebControls.WebParts.WebPart part)
		{
			_part = part;
			SetupLayout();
			SetupEffectiveChromeType();
			_styles = CreateWebPartChromeStyle(part, _effectiveChromeType) as CssStyles;
		}

		internal void RenderHeader(HtmlTextWriter writer)
		{
			string border = ((!_designTimeHtml && BrowserType == BrowserType.Type3 && _effectiveChromeType != PartChromeType.None && _part.ChromeState != PartChromeState.Minimized) ? "1" : "0");
			string text = string.Empty;
			if (_hasCustomWidth)
			{
				text = text + "width:" + SPEncode.HtmlEncode(_partWidth);
			}
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			if (!EffectiveIsVisible && !_designTimeHtml)
			{
				if (UseV15UpRendering)
				{
					stringBuilder.Append("ms-hide ");
				}
				else
				{
					text += "display:none;";
				}
				flag = true;
			}
			if (IsSelected && !CustomToolPaneShowing)
			{
				stringBuilder.Append(ChromeStyles.Selected);
				stringBuilder.Append(" ");
			}
			if (text.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Style, text, fEncode: false);
			}
			if (UseV15UpRendering)
			{
				if (RenderMenuIn15Mode)
				{
					stringBuilder.Append("ms-webpart-unselected ");
				}
				if (!flag)
				{
					stringBuilder.Append("ms-webpart-chrome ");
					if (_zone != null && _zone.IsVerticalZone)
					{
						stringBuilder.Append("ms-webpart-chrome-vertical ");
					}
					if (!_hasCustomWidth)
					{
						stringBuilder.Append("ms-webpart-chrome-fullWidth ");
					}
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString());
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
			}
			else
			{
				if (!IsSelected || CustomToolPaneShowing)
				{
					stringBuilder.Append("s4-wpTopTable ");
				}
				SmartControl.RenderBeginTable(writer, stringBuilder.ToString(), border);
			}
			SPAttachedProperty sPAttachedProperty = ((_part.Page == null) ? null : ((SPWebPartManager)WebPartManager.GetCurrentWebPartManager(_part.Page)))?.AttachedProperties.Get(_part, ChromeSettingsLabel);
			SPChromeSettings sPChromeSettings = ((sPAttachedProperty == null) ? null : ((SPChromeSettings)sPAttachedProperty.Value));
			_menu = GetMenu(_part, sPChromeSettings);
			if (_menu != null && !ShouldRenderMenu(_menu))
			{
				_menu = null;
			}
			if (_effectiveChromeType != PartChromeType.None && _effectiveChromeType != PartChromeType.BorderOnly)
			{
				RenderHeaderTitleBar(writer);
			}
			if (!UseV15UpRendering)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				if (_effectiveChromeType != PartChromeType.None)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, ChromeStyles.Border, fEncode: false);
				}
				RenderRtlIfNecessary(writer);
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			writer.Write("<div ");
			writer.Write(SPHttpUtility.NoEncode(GetAttributeStringForWebPartDiv(sPChromeSettings)));
			writer.Write(">");
		}

		internal void RenderFooter(HtmlTextWriter writer)
		{
			if (UseV15UpRendering)
			{
				writer.Write("<div class=\"ms-clear\"></div></div>");
				writer.RenderEndTag();
				return;
			}
			writer.Write("</div>");
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		private void RenderRtlIfNecessary(HtmlTextWriter writer)
		{
			if (_part.Direction == ContentDirection.NotSet)
			{
				if (IsBidiLocale)
				{
					writer.AddStyleAttribute("direction", "rtl");
				}
			}
			else
			{
				writer.AddStyleAttribute("direction", (_part.Direction == ContentDirection.RightToLeft) ? "rtl" : "ltr");
			}
		}

		private void RenderHeaderTitleBar(HtmlTextWriter writer)
		{
			RenderRtlIfNecessary(writer);
			if (UseV15UpRendering)
			{
				if (_hasCustomWidth)
				{
					writer.AddStyleAttribute("width", _partWidth);
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-chrome-title", fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, SPWebPartManager.GetDomObjectID(_part) + "_ChromeTitle", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
			}
			else
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				RenderBeginTable(writer);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, ChromeStyles.Header, fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				RenderSpacingTd(writer);
			}
			if (_showLayoutCanvas)
			{
				if (_part.Zone == null || _part.Zone.ID != "wpz")
				{
					writer.AddAttribute("onmousedown", "MSOLayout_MoveWebPartStart(event, document.getElementById('" + WebPartZoneCellID + "'), " + ScriptBuilder.MakeStringLiteral(WebPart.GetEffectiveTitleUnencoded(_part)) + ", false)", fEndode: false);
					writer.AddStyleAttribute(HtmlTextWriterStyle.Cursor, "move");
				}
				writer.AddAttribute("relatedwebpart", SPWebPartManager.GetDomObjectID(_part), fEndode: false);
			}
			RenderTitleTd(writer);
			if (RenderMenuIn15Mode || !UseV15UpRendering)
			{
				if (UseV15UpRendering)
				{
					if (HttpContext.Current == null || HttpContext.Current.Items["_SPChromeBrowserScriptRegistered"] == null)
					{
						if (_part.Page != null)
						{
							ScriptManager.RegisterStartupScript(_part.Page, _part.GetType(), "_SPChromeBrowserScriptRegistered", "EnsureScript('browserScript', typeof(MSOLayout_ShowWPMenuAndCheckbox), null);", addScriptTags: true);
						}
						HttpContext.Current.Items["_SPChromeBrowserScriptRegistered"] = true;
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-controlBox ms-webpart-controlBox-hide", fEncode: false);
					writer.AddAttribute(HtmlTextWriterAttribute.Id, WebPartMenuControlBoxID);
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				RenderBrowserSpecificTitleCells(writer);
				if (UseV15UpRendering)
				{
					writer.RenderEndTag();
				}
			}
			if (UseV15UpRendering)
			{
				writer.RenderEndTag();
				return;
			}
			RenderSpacingTd(writer);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		private void RenderTitleIcon(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.HtmlUrlAttributeEncode(GetTitleIconImageUrl(_part)));
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(GetTitleAndOrDescriptionForAltTextNoEncode(_part, includeDescription: true)));
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "16px");
			writer.AddAttribute(HtmlTextWriterAttribute.Height, "16px");
			writer.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
		}

		private string GetTitleAndOrDescriptionForAltTextNoEncode(System.Web.UI.WebControls.WebParts.WebPart part, bool includeDescription)
		{
			string text = WebPart.GetEffectiveTitleUnencoded(part, bForToolTip: true, _designTimeHtml, _spWebPartManager);
			if (includeDescription)
			{
				string description = part.Description;
				if (!string.IsNullOrEmpty(description))
				{
					text = text + " - " + description;
				}
			}
			return text;
		}

		private void RenderBeginTable(HtmlTextWriter writer)
		{
			SmartControl.RenderBeginTable(writer, null, "0");
		}

		private void RenderTitleTd(HtmlTextWriter writer)
		{
			string titleUrl = GetTitleUrl(_part);
			bool flag = !_showLayoutCanvas && titleUrl != null && titleUrl.Length > 0;
			string titleAndOrDescriptionForAltTextNoEncode = GetTitleAndOrDescriptionForAltTextNoEncode(_part, includeDescription: true);
			writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(titleAndOrDescriptionForAltTextNoEncode), fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, WebPartTitleID, fEncode: false);
			if (!UseV15UpRendering)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderTd", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "js-webpart-titleCell", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (_hasCustomWidth && _part.Page != null && !SmartControl.GetDownLevelRender(_spWebPartManager))
			{
				if (!UseV15UpRendering)
				{
					stringBuilder.Append(" name=\"MSOFixedWidthTitle\" fixedWidth=\"");
					stringBuilder.Append(SPEncode.HtmlEncode(_partWidth));
					stringBuilder.Append("\"");
				}
				stringBuilder.Append(" style=\"overflow:hidden;text-overflow:ellipsis;text-align:justify;\"");
				if (!UseV15UpRendering)
				{
					SPPageContentManager.RegisterStartupScript(_part.Page, typeof(SPChrome), "FixedWidthSetup", "if (typeof(MSOWebPartPage_SetupFixedWidthWebParts)=='function') MSOWebPartPage_SetupFixedWidthWebParts(); else ExecuteOrDelayUntilBodyLoaded(SetupFixedWidthWebParts);");
				}
			}
			string value = (SPUtility.IsCompatibilityLevel15Up ? "h2" : "h3");
			if (_designTimeHtml)
			{
				writer.Write("<div class=\"");
			}
			else if (stringBuilder.Length == 0)
			{
				writer.Write("<");
				writer.Write(value);
				writer.Write(" style=\"text-align:justify;\" class=\"");
			}
			else
			{
				writer.Write("<");
				writer.Write(value);
				writer.Write(" class=\"");
			}
			if (RenderMenuIn15Mode && UseV15UpRendering)
			{
				writer.Write(SPHttpUtility.NoEncode("ms-webpart-titleText-withMenu "));
			}
			writer.Write(SPHttpUtility.NoEncode(ChromeStyles.Title) + "\"" + SPHttpUtility.NoEncode(stringBuilder.ToString()) + ">");
			bool flag2 = _zone == null || _zone.ShowTitleIcons;
			string text = null;
			if (flag2 && !_designTimeHtml)
			{
				text = GetTitleIconImageUrl(_part);
				if (!string.IsNullOrEmpty(text))
				{
					RenderTitleIcon(writer);
					writer.Write("&#160;");
				}
			}
			if (flag)
			{
				SmartControl.RenderAccessKey(writer);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(ReplaceTokens(titleUrl), allowHashParameter: true)), fEncode: false);
				if (_part is XsltListViewWebPart && DeltaPage.ClassicToModernOnePageNavigationEnabled)
				{
					writer.AddAttribute("onepagenavigationaction", "1", fEndode: false);
					SPUtility.SetThreadContextValue("ShouldDeferLoadModuleLinkControl", value: true);
				}
				if (_inWikiEditMode)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				else
				{
					writer.RenderBeginTag(HtmlTextWriterTag.A);
				}
			}
			SmartControl.RenderTitle(_spWebPartManager, writer, WebPart.GetEffectiveTitle(_part, _designTimeHtml), SPEncode.HtmlEncode(_part.Subtitle), SPWebPartManager.GetQualifier(_part));
			if (flag)
			{
				writer.RenderEndTag();
			}
			if (_designTimeHtml)
			{
				writer.Write("</div>");
			}
			else
			{
				writer.Write("</");
				writer.Write(value);
				writer.Write(">");
			}
			writer.RenderEndTag();
		}

		private string ReplaceTokens(string input)
		{
			string result = string.Empty;
			if (_spWebPartManager != null)
			{
				result = SPWebPartManager.ReplaceTokens(_spWebPartManager.GetHttpContext(), _spWebPartManager.Web, _part, input);
			}
			else if (input != null)
			{
				result = input;
			}
			return result;
		}

		private string GetAttributeStringForWebPartDiv(SPChromeSettings chromeSettings)
		{
			string empty = string.Empty;
			string text = string.Empty;
			SPWebPartManager sPWebPartManager = _spWebPartManager;
			if (sPWebPartManager == null)
			{
				sPWebPartManager = ((_part.Page == null) ? null : ((SPWebPartManager)WebPartManager.GetCurrentWebPartManager(_part.Page)));
			}
			string newValue = WSSProps.GetStorageKeyAsString(_part, sPWebPartManager?.AttachedProperties);
			if (_part is XsltListViewWebPart xsltListViewWebPart && xsltListViewWebPart.realViewID != Guid.Empty)
			{
				newValue = xsltListViewWebPart.realViewID.ToString();
			}
			empty = SPMenuCollection.AddAttributeToString(empty, "WebPartID", newValue);
			if (_part.Zone != null && _part.Zone.ID == "wpz")
			{
				empty = SPMenuCollection.AddAttributeToString(empty, "WebPartID2", Utility.IDToStorageKey(_part.ID).ToString());
			}
			empty = SPMenuCollection.AddAttributeToString(empty, "HasPers", (!_part.IsShared || _part.HasUserData) ? "true" : "false");
			empty = SPMenuCollection.AddAttributeToString(empty, "id", SPWebPartManager.GetDomObjectID(_part));
			if (_hasCustomWidth)
			{
				text = text + "width:" + SPHttpUtility.HtmlEncode(_partWidth) + ";";
			}
			else
			{
				empty = SPMenuCollection.AddAttributeToString(empty, "width", "100%");
			}
			bool flag = true;
			if (_part is WebPart)
			{
				flag = ((WebPart)_part).ConnectionFailed;
			}
			if (!flag && !string.IsNullOrEmpty(_part.ConnectErrorMessage))
			{
				flag = true;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (GetUseDefaultStyles(_part, chromeSettings) || (flag && _spWebPartManager.GetInterfaceGroups(_part) != null))
			{
				stringBuilder.Append(ChromeStyles.Body);
				stringBuilder.Append(" ");
			}
			if (UseV15UpRendering && (_effectiveChromeType == PartChromeType.BorderOnly || _effectiveChromeType == PartChromeType.TitleAndBorder))
			{
				stringBuilder.Append(ChromeStyles.Border);
				stringBuilder.Append(" ");
			}
			if (_web != null && _web.ASPXPageIndexMode != WebASPXPageIndexMode.Always && (_web.ASPXPageIndexMode != WebASPXPageIndexMode.Automatic || (!_web.AllowAutomaticASPXPageIndexing && (!(_part is ISupportIndexing) || !(_part as ISupportIndexing).IsSafeForIndexing()))))
			{
				stringBuilder.Append("noindex ");
			}
			if (_effectiveChromeType != PartChromeType.None && _effectiveChromeType != PartChromeType.BorderOnly)
			{
				stringBuilder.Append("ms-wpContentDivSpace ");
			}
			empty = SPMenuCollection.AddAttributeToString(empty, "class", stringBuilder.ToString());
			if (!_part.IsShared)
			{
				empty = SPMenuCollection.AddAttributeToString(empty, "OnlyForMePart", "true");
			}
			if (!_part.AllowMinimize)
			{
				empty = SPMenuCollection.AddAttributeToString(empty, "allowMinimize", "false");
			}
			if (!_part.AllowClose || !SPWebPartManager.GetAllowLayoutChange(_part))
			{
				empty = SPMenuCollection.AddAttributeToString(empty, "allowRemove", "false");
			}
			if (sPWebPartManager == null || (!sPWebPartManager.InDesignMode && !_inWikiEditMode) || !sPWebPartManager.GetAllowDelete(_part))
			{
				empty = SPMenuCollection.AddAttributeToString(empty, "allowDelete", "false");
			}
			if (_part.ExportMode == WebPartExportMode.None)
			{
				empty = SPMenuCollection.AddAttributeToString(empty, "allowExport", "false");
			}
			if (IsSelected)
			{
				empty = SPMenuCollection.AddAttributeToString(empty, "SelectedWebPart", "true");
			}
			string text2 = ((_part == null) ? null : GetHelpUrl(_part));
			if (!string.IsNullOrEmpty(text2))
			{
				empty = SPMenuCollection.AddAttributeToString(empty, "helpLink", SPEncode.HtmlEncode(ReplaceTokens(text2)));
				empty = SPMenuCollection.AddAttributeToString(empty, "helpMode", ((int)_part.HelpMode).ToString(CultureInfo.InvariantCulture));
			}
			if (_part.ChromeState == PartChromeState.Minimized)
			{
				text += "display:none;";
			}
			string height = GetHeight(_part);
			if (height != null && height.Length > 0)
			{
				text = text + "height:" + SPHttpUtility.HtmlEncode(height) + ";";
			}
			if (((height != null && height.Length > 0) || _hasCustomWidth) && GetOverflowAuto(_part, chromeSettings))
			{
				text += "overflow:auto;";
			}
			return SPMenuCollection.AddAttributeToString(empty, "style", text);
		}

		private void SetupLayout()
		{
			if (_spWebPartManager == null)
			{
				_showLayoutCanvas = false;
				_showZoneLines = false;
				_inWikiEditMode = false;
			}
			else
			{
				_showLayoutCanvas = CanUseLayout && _spWebPartManager.ShowLayoutCanvas;
				_showZoneLines = _zone != null && _zone.ShowZoneLines && _spWebPartManager.GetPermissions(_part) != Permissions.None;
				_inWikiEditMode = _zone != null && _zone.InWikiEditMode;
			}
			_partWidth = ((_part != null) ? GetWidth(_part) : null);
			_hasCustomWidth = _partWidth != null && _partWidth.Length > 0;
		}

		private void SetupEffectiveChromeType()
		{
			if (_zone != null)
			{
				_effectiveChromeType = _zone.GetEffectiveChromeType(_part);
			}
			else if (_part is WebPart)
			{
				WebPart webPart = _part as WebPart;
				_effectiveChromeType = webPart.EffectiveChromeType;
			}
			else
			{
				_effectiveChromeType = PartChromeType.TitleAndBorder;
			}
		}

		private bool IsSelectedInternal(System.Web.UI.WebControls.WebParts.WebPart webPart)
		{
			if (_spWebPartManager != null && _spWebPartManager.toolPane != null)
			{
				return _spWebPartManager.toolPane.SelectedAspWebPart == webPart;
			}
			return false;
		}

		private bool IsCustomToolPaneShowing(System.Web.UI.WebControls.WebParts.WebPart argPart)
		{
			bool result = false;
			if (_spWebPartManager != null)
			{
				result = _spWebPartManager.toolPane != null && _spWebPartManager.toolPane.InCustomToolPane;
			}
			return result;
		}

		private void RenderMenu(HtmlTextWriter writer, Menu menu)
		{
			writer.AddStyleAttribute("display", "none");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			menu.MenuID = DetermineWebPartMenuID(menu);
			RenderWebPartMenu(writer, menu);
			if (ShouldEnableConnectionsMenu())
			{
				writer.AddStyleAttribute("display", "none");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				SPMenuCollection.Render(SPMenuCollection.MenuName.Connections, writer, renderPopup: true, _spWebPartManager, _part);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		private string DetermineWebPartMenuID(Menu menu)
		{
			if (!menu.IsWebPartPageDefaultMenu || _part.Page is WikiEditPage)
			{
				return GetWebPartMenuID(_part);
			}
			return "MSOMenu_WebPartMenu";
		}

		private void RenderWebPartMenu(HtmlTextWriter writer, Menu menu)
		{
			if (!menu.IsWebPartPageDefaultMenu || _part.Page is WikiEditPage)
			{
				menu.RenderAsPopup(writer, _part);
			}
			else
			{
				_spWebPartManager.RenderDefaultWebPartMenu(writer);
			}
		}

		private bool ShouldEnableConnectionsMenu()
		{
			if (_spWebPartManager.InDesignMode)
			{
				return _spWebPartManager.GetPermissions(_part) != Permissions.None;
			}
			return false;
		}

		private void EnsureOptionsInMenu(System.Web.UI.WebControls.WebParts.WebPart argPart, ref Menu menu)
		{
			if ((_spWebPartManager != null && _spWebPartManager.InDesignMode) || (IsSelectedInternal(argPart) && _spWebPartManager != null && _spWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode))
			{
				bool flag = _spWebPartManager == null || _spWebPartManager.GetAllowDelete(argPart);
				if (menu.MenuItems.ItemFromID("MSOMenu_Delete") == null && flag)
				{
					MenuItem deleteMenuItem = _spWebPartManager.GetDeleteMenuItem(argPart);
					deleteMenuItem.BeginSection = true;
					menu.MenuItems.Add(deleteMenuItem);
				}
			}
		}

		private void AddVerbsToMenu(System.Web.UI.WebControls.WebParts.WebPart argPart, ref Menu menu)
		{
			menu.IsWebPartPageDefaultMenu = false;
			menu.MenuID = GetWebPartMenuID(argPart);
			bool flag = true;
			int num = 0;
			foreach (WebPartVerb verb in argPart.Verbs)
			{
				MenuItem menuItem = new MenuItem(verb.Text, verb.ClientClickHandler);
				if (flag)
				{
					menuItem.BeginSection = true;
					flag = false;
				}
				menuItem.WebPartVerbServerEvent = verb.ServerClickHandler;
				menuItem.Enabled = verb.Enabled;
				menuItem.Checked = verb.Checked;
				menuItem.Icon = verb.ImageUrl;
				menuItem.MenuID = SPWebPartManager.GetVerbOptionId(argPart, num, verb);
				menuItem.PopupText = verb.Description;
				menu.MenuItems.Add(menuItem);
				num++;
			}
		}

		internal Menu GetMenuToRender(System.Web.UI.WebControls.WebParts.WebPart part)
		{
			return GetMenuToRender(part, dontUseDefaultMenu: false);
		}

		internal Menu GetMenuToRender(System.Web.UI.WebControls.WebParts.WebPart argPart, bool dontUseDefaultMenu)
		{
			Menu menu = null;
			bool flag = argPart.Parent is WebPartPreview;
			if (_spWebPartManager != null && !IsCustomToolPaneShowing(argPart) && !flag)
			{
				dontUseDefaultMenu |= argPart.Verbs != null && argPart.Verbs.Count > 0;
				WebPart webPart = argPart as WebPart;
				if (!dontUseDefaultMenu)
				{
					menu = ((webPart == null) ? _spWebPartManager.DefaultWebPartMenu : webPart.WebPartMenuReadOnly);
				}
				else if (webPart != null && !webPart.WebPartMenuReadOnly.IsWebPartPageDefaultMenu)
				{
					menu = webPart.WebPartMenuReadOnly;
				}
				else
				{
					menu = ((_spWebPartManager != null) ? _spWebPartManager.GetDefaultWebPartMenu(argPart) : new Menu());
					menu.MenuID = GetWebPartMenuID(argPart);
				}
				if (menu != null)
				{
					if (menu.IsWebPartPageDefaultMenu)
					{
						if (_spWebPartManager.GetPermissions(argPart) == Permissions.None)
						{
							menu = _spWebPartManager.GetDefaultWebPartMenu(argPart);
						}
					}
					else
					{
						EnsureOptionsInMenu(argPart, ref menu);
					}
					if (argPart.Verbs != null && argPart.Verbs.Count > 0)
					{
						_hasCustomizedMenu = true;
						AddVerbsToMenu(argPart, ref menu);
					}
				}
			}
			return menu;
		}

		private bool ShouldRenderMenu(Menu menu)
		{
			bool result = false;
			if (menu.IsParent)
			{
				foreach (MenuItem menuItem in menu.MenuItems)
				{
					if (menuItem.Visible)
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		private void RenderSelectionTd(HtmlTextWriter writer)
		{
			string valueToEncode = WebPartPageResource.GetString("WebPartSelectionCbxAltText", GetTitleAndOrDescriptionForAltTextNoEncode(_part, includeDescription: false));
			if (!UseV15UpRendering)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderTdSelection", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderTdSelSpan", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
			}
			else
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "checkbox", fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, WebPartSelectionCbxID, fEncode: false);
			if (!UseV15UpRendering)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderCbxHidden", fEncode: false);
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-cursorDefault", fEncode: false);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
			if (!UseV15UpRendering)
			{
				writer.AddAttribute("onblur", "this.className='ms-WPHeaderCbxHidden'", fEndode: false);
				writer.AddAttribute("onfocus", "this.className='ms-WPHeaderCbxVisible'", fEndode: false);
			}
			else
			{
				writer.AddAttribute("onfocus", "SP.SOD.executeFunc('browserScript', 'MSOLayout_ShowWPMenuAndCheckbox', function () { MSOLayout_ShowWPMenuAndCheckbox('" + WebPartMenuControlBoxID + "'); });");
				writer.AddAttribute("onblur", "SP.SOD.executeFunc('browserScript', 'MSOLayout_HideWPMenuAndCheckbox', function () { MSOLayout_HideWPMenuAndCheckbox('" + WebPartMenuControlBoxID + "', '" + WebPartSelectionCbxID + "'); });");
			}
			writer.AddAttribute("onkeyup", "WpCbxKeyHandler(event);", fEndode: false);
			writer.AddAttribute("onmouseup", "WpCbxSelect(event); return false;", fEndode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "TrapMenuClick(event); return false;", fEncode: false);
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			if (!UseV15UpRendering)
			{
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		private void RenderSpacingTd(HtmlTextWriter writer)
		{
			if (_web.UIVersion >= 4)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Align, "left", fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-wpTdSpace", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.Write("&#160;");
				writer.RenderEndTag();
			}
		}

		private void RenderMenuTd(HtmlTextWriter writer, Menu menu)
		{
			if (menu != null)
			{
				string text = DetermineWebPartMenuID(menu);
				bool flag = ShouldEnableConnectionsMenu();
				string text2 = "('" + text + "', this, '" + SPWebPartManager.GetDomObjectID(_part) + "','" + flag + "');";
				string openMenuString = "OpenWebPartMenuFromLink" + text2 + " return false;";
				string valueToEncode = "OpenWebPartMenu" + text2 + " TrapMenuClick(event); return false;";
				string titleAndOrDescriptionForAltTextNoEncode = GetTitleAndOrDescriptionForAltTextNoEncode(_part, includeDescription: false);
				string webPartMenuAltText = GetWebPartMenuAltText(titleAndOrDescriptionForAltTextNoEncode);
				if (!UseV15UpRendering)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Align, "right", fEncode: false);
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderTdMenu", fEncode: false);
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "js-webpart-menuCell", fEncode: false);
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(valueToEncode), fEncode: false);
				if (!UseV15UpRendering)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
				}
				else
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
				}
				RenderMenu(writer, menu);
				if (!UseV15UpRendering)
				{
					writer.Write("<div class=\"ms-WPMenuDiv\"");
					writer.Write(" onmouseout=\"this.className='ms-WPMenuDiv'\"");
					writer.Write(" onmouseover=\"this.className='ms-WPMenuDivHover'\">");
				}
				RenderLinkTagBeginForAccessibility(writer, openMenuString, webPartMenuAltText, text);
				if (UseV15UpRendering)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-menuArrowSpan");
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				Image image = new Image();
				image.BorderWidth = 0;
				if (!UseV15UpRendering)
				{
					image.CssClass = "ms-WPHeaderMenuImg";
				}
				image.AlternateText = SPHttpUtility.NoEncode(webPartMenuAltText);
				if (_web.UIVersion == 4)
				{
					image.ImageUrl = SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(ChromeStyles.MenuSrc));
				}
				else
				{
					image.ImageUrl = SPHttpUtility.NoEncode(ChromeStyles.MenuSrcCluster);
					image.CssClass = "ms-webpart-menuArrowImg";
				}
				image.RenderControl(writer);
				if (UseV15UpRendering)
				{
					writer.RenderEndTag();
				}
				RenderLinkTagEndForAccessibility(writer);
				if (!UseV15UpRendering)
				{
					writer.Write("</div>");
				}
				writer.RenderEndTag();
			}
		}

		private string GetWebPartMenuAltText(string webPartTitle)
		{
			string text = WebPartPageResource.GetString("WebPartMenuAltText");
			int num = 0;
			for (int i = 0; i < webPartTitle.Length; i++)
			{
				num = ((webPartTitle[i] == text[num]) ? (num + 1) : 0);
			}
			return webPartTitle.Substring(0, webPartTitle.Length - num).TrimEnd(' ') + " " + text.TrimStart(' ');
		}

		private void RenderLinkTagBeginForAccessibility(HtmlTextWriter writer, string openMenuString, string webPartMenuLinkTitle, string webPartMenuId)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(openMenuString), fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, WebPartMenuLinkID, fEncode: false);
			writer.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(document.getElementById('" + WebPartMenuLinkID + "'), 13, 40, event)", fEndode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, "#");
			writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(webPartMenuLinkTitle), fEncode: false);
			if (!UseV15UpRendering)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-wpselectlink");
				writer.AddAttribute("onblur", "UpdateWebPartMenuFocus(this, 'ms-wpselectlink', 'ms-WPEditText');", fEndode: false);
				writer.AddAttribute("onfocus", "UpdateWebPartMenuFocus(this, 'ms-wpselectlinkfocus', 'ms-WPEditTextVisible');", fEndode: false);
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-menuLink");
				writer.AddAttribute("onfocus", "SP.SOD.executeFunc('browserScript', 'MSOLayout_ShowWPMenuAndCheckbox', function () { MSOLayout_ShowWPMenuAndCheckbox('" + WebPartMenuControlBoxID + "'); });");
			}
			writer.AddAttribute("menuid", SPHttpUtility.HtmlEncode(webPartMenuId), fEndode: false);
			writer.RenderBeginTag(HtmlTextWriterTag.A);
		}

		private void RenderLinkTagEndForAccessibility(HtmlTextWriter writer)
		{
			writer.RenderEndTag();
		}

		private void RenderMinMaxCell(HtmlTextWriter writer)
		{
			SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(_part.Page);
			if (sPWebPartManager != null && !sPWebPartManager.ViewMode && _part.AllowMinimize && sPWebPartManager.GetPermissions(_part) != Permissions.None)
			{
				string localizedTitle = WebPartPageResource.GetString("MinimizeWebPartAltText", GetTitleAndOrDescriptionForAltTextNoEncode(_part, includeDescription: false));
				string src = "images/DLMin.gif";
				string text = "Minimized";
				string linkID = SPWebPartManager.GetDomObjectID(_part) + "_Minimize";
				if (_part.ChromeState == PartChromeState.Minimized)
				{
					localizedTitle = WebPartPageResource.GetString("RestoreWebPartAltText", GetTitleAndOrDescriptionForAltTextNoEncode(_part, includeDescription: false));
					src = "images/DLMax.gif";
					text = "Normal";
					linkID = SPWebPartManager.GetDomObjectID(_part) + "_Restore";
				}
				string storageKeyAsString = WSSProps.GetStorageKeyAsString(_part, sPWebPartManager?.AttachedProperties);
				string text2 = "MSOLayout_MinimizeRestoreDownLevel";
				string script = text2 + "('" + SPEncode.ScriptEncode(storageKeyAsString) + "','" + text + "');";
				string onClick = "javascript:" + Utility.BuildSODEnsureScriptFuncCommand("browserScript", text2, script);
				RenderTitleCell(writer, onClick, src, localizedTitle, linkID);
			}
		}

		private void RenderRemoveCell(HtmlTextWriter writer)
		{
			SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(_part.Page);
			if (_part.AllowClose && SPWebPartManager.GetAllowLayoutChange(_part) && sPWebPartManager != null && sPWebPartManager.GetPermissions(_part) != Permissions.None)
			{
				string empty = string.Empty;
				if (DownLevelRender)
				{
					string storageKeyAsString = WSSProps.GetStorageKeyAsString(_part, sPWebPartManager?.AttachedProperties);
					empty = "javascript:MSOLayout_RemoveWebPartDownLevel('" + storageKeyAsString + "'," + (IsSelected ? "true" : "false") + ")";
				}
				else
				{
					empty = "javascript:MSOLayout_RemoveWebPart(document.getElementById('" + SPWebPartManager.GetDomObjectID(_part) + "'))";
				}
				string localizedTitle = WebPartPageResource.GetString("CloseWebPartAltText", GetTitleAndOrDescriptionForAltTextNoEncode(_part, includeDescription: false));
				string src = "images/ptclose.gif";
				RenderTitleCell(writer, empty, src, localizedTitle, SPWebPartManager.GetDomObjectID(_part) + "_Close");
			}
		}

		private void RenderDownLevelMenuCell(HtmlTextWriter writer, Menu menu)
		{
			if (menu != null)
			{
				RenderTitleCell(writer, ToolPane.GetShowToolPaneEventInternal(_part, SPWebPartManager.DownLevelWebPartMenuDisplayMode, PostbackSource.Unknown), "images/wpmenuarrow.png", WebPartPageResource.GetString("WebPartMenuAltText", GetTitleAndOrDescriptionForAltTextNoEncode(_part, includeDescription: false)), WebPartMenuLinkID);
			}
		}

		private void RenderTitleCell(HtmlTextWriter writer, string onClick, string src, string localizedTitle, string linkID)
		{
			if (UseV15UpRendering)
			{
				string text = "ms-webpart-chrome-title-pad" + (IsBidiLocale ? "left" : "right");
				writer.AddAttribute(HtmlTextWriterAttribute.Class, text + " ms-webpart-chrome-title", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "10px");
				writer.AddStyleAttribute(IsBidiLocale ? HtmlTextWriterStyle.PaddingLeft : HtmlTextWriterStyle.PaddingRight, "2px");
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "middle", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(localizedTitle), fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClick, fEncode: false);
			if (linkID != null && linkID.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, linkID, fEncode: false);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-HoverCellInActive", fEncode: false);
			writer.AddAttribute("onmouseout", "this.className='ms-HoverCellInActive'", fEndode: false);
			writer.AddAttribute("onmouseover", "this.className='ms-HoverCellActiveDark'", fEndode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(src)), fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(localizedTitle), fEncode: false);
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		private void RenderBrowserSpecificTitleCells(HtmlTextWriter writer)
		{
			if (_part.Page == null || _designTimeHtml)
			{
				return;
			}
			if (HttpContext.Current == null)
			{
				RenderMenuTd(writer, _menu);
				RenderSelectionTd(writer);
				return;
			}
			switch (BrowserType)
			{
			case BrowserType.Type1:
				RenderMenuTd(writer, _menu);
				RenderSelectionTd(writer);
				if (_showZoneLines && _web.UIVersion < 4)
				{
					RenderRemoveCell(writer);
				}
				break;
			case BrowserType.Type2:
				if (Utility.GetBrowserTier(HttpContext.Current) <= 2)
				{
					RenderMenuTd(writer, _menu);
				}
				else
				{
					RenderDownLevelMenuCell(writer, _menu);
				}
				RenderSelectionTd(writer);
				if (_showZoneLines && _web.UIVersion < 4)
				{
					RenderRemoveCell(writer);
				}
				break;
			case BrowserType.Type3:
				RenderMinMaxCell(writer);
				break;
			}
		}
	}

	internal class CssStyles : Style
	{
		private string _selectedCssClass;

		public virtual string Header => "ms-WPHeader";

		public virtual string Title
		{
			get
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					return "ms-WPTitle";
				}
				return "ms-webpart-titleText";
			}
		}

		public virtual string MenuArea
		{
			get
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					return "ms-WPMenuArea";
				}
				return "ms-webpart-menuBox";
			}
		}

		public virtual string Border => "ms-WPBorder";

		public virtual string Body => "ms-WPBody";

		public virtual string Selected => _selectedCssClass;

		public virtual string MenuSrc => "images/wpmenuarrow.png";

		public virtual string MenuSrcCluster
		{
			get
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					return "images/spcommon.png";
				}
				return SPUtility.GetThemedImageUrl(SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "spcommon.png"), "spcommon");
			}
		}

		public CssStyles()
		{
			_selectedCssClass = "";
		}

		public CssStyles(string selectedCssClass)
		{
			_selectedCssClass = selectedCssClass;
		}

		public override void CopyFrom(Style s)
		{
			CssStyles cssStyles = s as CssStyles;
			_selectedCssClass = cssStyles._selectedCssClass;
		}
	}

	internal class CssStylesSelected : CssStyles
	{
		public CssStylesSelected()
			: base(SPUtility.IsCompatibilityLevel15Up ? "ms-webpart-selected" : "ms-WPSelected")
		{
		}
	}

	private class CssStylesNone : CssStyles
	{
		public override string Border => "";
	}

	private class CssStylesBorderOnly : CssStyles
	{
		public override string Border => "ms-WPBorderBorderOnly";
	}

	private class CssStylesTitleOnly : CssStyles
	{
		public override string Border => "";
	}

	private WebPartZone _zone;

	private SPWebPartManager _spWebPartManager;

	private SPWeb _web;

	private bool _designTimeHtml;

	internal SPChromeHelper _spChromeHelper;

	internal static readonly string ChromeSettingsLabel = "ChromeSettings";

	internal SPChrome(WebPartZone zone, WebPartManager webPartManager, SPWeb web, bool designTimeHtml)
		: base(zone, webPartManager)
	{
		_zone = zone;
		_spWebPartManager = webPartManager as SPWebPartManager;
		_web = web;
		_designTimeHtml = designTimeHtml;
		_spChromeHelper = new SPChromeHelper(zone, webPartManager, web, designTimeHtml, this);
	}

	public SPChromeSettings GetSPChromeSettings(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		SPChromeSettings sPChromeSettings = null;
		SPAttachedProperty sPAttachedProperty = ((_spWebPartManager != null) ? _spWebPartManager.AttachedProperties.Get(part, ChromeSettingsLabel) : null);
		if (sPAttachedProperty == null)
		{
			sPChromeSettings = new SPChromeSettings(part, this);
			sPAttachedProperty = new SPAttachedProperty(sPChromeSettings, isPersonalizable: false, PersonalizationScope.Shared);
			_spWebPartManager.AttachedProperties.Set(part, ChromeSettingsLabel, sPAttachedProperty);
		}
		else
		{
			sPChromeSettings = (SPChromeSettings)sPAttachedProperty.Value;
		}
		return sPChromeSettings;
	}

	public override void PerformPreRender()
	{
	}

	protected override void RenderPartContents(HtmlTextWriter output, System.Web.UI.WebControls.WebParts.WebPart part)
	{
		try
		{
			part.RenderControl(output);
		}
		catch (WebPartException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			throw new WebPartException(part, ex2.Message, ex2);
		}
	}

	public override void RenderWebPart(HtmlTextWriter output, System.Web.UI.WebControls.WebParts.WebPart part)
	{
		SetupForRender(part);
		RenderHeader(output);
		RenderPartContents(output, part);
		RenderFooter(output);
	}

	protected override Style CreateWebPartChromeStyle(System.Web.UI.WebControls.WebParts.WebPart webPart, PartChromeType chromeType)
	{
		return _spChromeHelper.CreateWebPartChromeStyle(webPart, chromeType);
	}

	internal void SetupForRender(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		_spChromeHelper.SetupForRender(part);
	}

	internal void RenderHeader(HtmlTextWriter writer)
	{
		_spChromeHelper.RenderHeader(writer);
	}

	internal void RenderFooter(HtmlTextWriter writer)
	{
		_spChromeHelper.RenderFooter(writer);
	}

	internal Menu GetMenu(System.Web.UI.WebControls.WebParts.WebPart part, SPChromeSettings spChromeSettings, bool dontUseDefaultMenu)
	{
		return _spChromeHelper.GetMenu(part, spChromeSettings, dontUseDefaultMenu);
	}

	private static string GetTitleUrl(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (part is IChromeSettings chromeSettings)
		{
			return chromeSettings.TitleUrl;
		}
		return part.TitleUrl;
	}

	private static string GetTitleIconImageUrl(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (part is IChromeSettings chromeSettings)
		{
			return chromeSettings.TitleIconImageUrl;
		}
		return part.TitleIconImageUrl;
	}

	private static string GetHelpUrl(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (part is IChromeSettings chromeSettings)
		{
			return chromeSettings.HelpUrl;
		}
		return part.HelpUrl;
	}

	private static string GetWidth(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		return ((!(part is IChromeSettings chromeSettings)) ? part.Width : chromeSettings.Width).ToString();
	}

	private static string GetHeight(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		return ((!(part is IChromeSettings chromeSettings)) ? part.Height : chromeSettings.Height).ToString();
	}
}
