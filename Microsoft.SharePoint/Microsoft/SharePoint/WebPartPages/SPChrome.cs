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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EE9 RID: 12009
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPChrome : WebPartChrome
	{
		// Token: 0x0601D09D RID: 118941 RVA: 0x009F2E9F File Offset: 0x009F109F
		internal SPChrome(WebPartZone zone, WebPartManager webPartManager, SPWeb web, bool designTimeHtml)
			: base(zone, webPartManager)
		{
			this._zone = zone;
			this._spWebPartManager = webPartManager as SPWebPartManager;
			this._web = web;
			this._designTimeHtml = designTimeHtml;
			this._spChromeHelper = new SPChrome.SPChromeHelper(zone, webPartManager, web, designTimeHtml, this);
		}

		// Token: 0x0601D09E RID: 118942 RVA: 0x009F2EDC File Offset: 0x009F10DC
		public SPChromeSettings GetSPChromeSettings(WebPart part)
		{
			SPAttachedProperty spattachedProperty = ((this._spWebPartManager != null) ? this._spWebPartManager.AttachedProperties.Get(part, SPChrome.ChromeSettingsLabel) : null);
			SPChromeSettings spchromeSettings;
			if (spattachedProperty == null)
			{
				spchromeSettings = new SPChromeSettings(part, this);
				spattachedProperty = new SPAttachedProperty(spchromeSettings, false, PersonalizationScope.Shared);
				this._spWebPartManager.AttachedProperties.Set(part, SPChrome.ChromeSettingsLabel, spattachedProperty);
			}
			else
			{
				spchromeSettings = (SPChromeSettings)spattachedProperty.Value;
			}
			return spchromeSettings;
		}

		// Token: 0x0601D09F RID: 118943 RVA: 0x009F2F47 File Offset: 0x009F1147
		public override void PerformPreRender()
		{
		}

		// Token: 0x0601D0A0 RID: 118944 RVA: 0x009F2F4C File Offset: 0x009F114C
		protected override void RenderPartContents(HtmlTextWriter output, WebPart part)
		{
			try
			{
				part.RenderControl(output);
			}
			catch (WebPartException)
			{
				throw;
			}
			catch (Exception ex)
			{
				throw new WebPartException(part, ex.Message, ex);
			}
		}

		// Token: 0x0601D0A1 RID: 118945 RVA: 0x009F2F90 File Offset: 0x009F1190
		public override void RenderWebPart(HtmlTextWriter output, WebPart part)
		{
			this.SetupForRender(part);
			this.RenderHeader(output);
			this.RenderPartContents(output, part);
			this.RenderFooter(output);
		}

		// Token: 0x0601D0A2 RID: 118946 RVA: 0x009F2FAF File Offset: 0x009F11AF
		protected override Style CreateWebPartChromeStyle(WebPart webPart, PartChromeType chromeType)
		{
			return this._spChromeHelper.CreateWebPartChromeStyle(webPart, chromeType);
		}

		// Token: 0x0601D0A3 RID: 118947 RVA: 0x009F2FBE File Offset: 0x009F11BE
		internal void SetupForRender(WebPart part)
		{
			this._spChromeHelper.SetupForRender(part);
		}

		// Token: 0x0601D0A4 RID: 118948 RVA: 0x009F2FCC File Offset: 0x009F11CC
		internal void RenderHeader(HtmlTextWriter writer)
		{
			this._spChromeHelper.RenderHeader(writer);
		}

		// Token: 0x0601D0A5 RID: 118949 RVA: 0x009F2FDA File Offset: 0x009F11DA
		internal void RenderFooter(HtmlTextWriter writer)
		{
			this._spChromeHelper.RenderFooter(writer);
		}

		// Token: 0x0601D0A6 RID: 118950 RVA: 0x009F2FE8 File Offset: 0x009F11E8
		internal Microsoft.SharePoint.WebPartPages.Menu GetMenu(WebPart part, SPChromeSettings spChromeSettings, bool dontUseDefaultMenu)
		{
			return this._spChromeHelper.GetMenu(part, spChromeSettings, dontUseDefaultMenu);
		}

		// Token: 0x0601D0A7 RID: 118951 RVA: 0x009F2FF8 File Offset: 0x009F11F8
		private static string GetTitleUrl(WebPart part)
		{
			IChromeSettings chromeSettings = part as IChromeSettings;
			if (chromeSettings != null)
			{
				return chromeSettings.TitleUrl;
			}
			return part.TitleUrl;
		}

		// Token: 0x0601D0A8 RID: 118952 RVA: 0x009F301C File Offset: 0x009F121C
		private static string GetTitleIconImageUrl(WebPart part)
		{
			IChromeSettings chromeSettings = part as IChromeSettings;
			if (chromeSettings != null)
			{
				return chromeSettings.TitleIconImageUrl;
			}
			return part.TitleIconImageUrl;
		}

		// Token: 0x0601D0A9 RID: 118953 RVA: 0x009F3040 File Offset: 0x009F1240
		private static string GetHelpUrl(WebPart part)
		{
			IChromeSettings chromeSettings = part as IChromeSettings;
			if (chromeSettings != null)
			{
				return chromeSettings.HelpUrl;
			}
			return part.HelpUrl;
		}

		// Token: 0x0601D0AA RID: 118954 RVA: 0x009F3064 File Offset: 0x009F1264
		private static string GetWidth(WebPart part)
		{
			IChromeSettings chromeSettings = part as IChromeSettings;
			Unit unit;
			if (chromeSettings != null)
			{
				unit = chromeSettings.Width;
			}
			else
			{
				unit = part.Width;
			}
			return unit.ToString();
		}

		// Token: 0x0601D0AB RID: 118955 RVA: 0x009F3098 File Offset: 0x009F1298
		private static string GetHeight(WebPart part)
		{
			IChromeSettings chromeSettings = part as IChromeSettings;
			Unit unit;
			if (chromeSettings != null)
			{
				unit = chromeSettings.Height;
			}
			else
			{
				unit = part.Height;
			}
			return unit.ToString();
		}

		// Token: 0x04018717 RID: 100119
		private WebPartZone _zone;

		// Token: 0x04018718 RID: 100120
		private SPWebPartManager _spWebPartManager;

		// Token: 0x04018719 RID: 100121
		private SPWeb _web;

		// Token: 0x0401871A RID: 100122
		private bool _designTimeHtml;

		// Token: 0x0401871B RID: 100123
		internal SPChrome.SPChromeHelper _spChromeHelper;

		// Token: 0x0401871C RID: 100124
		internal static readonly string ChromeSettingsLabel = "ChromeSettings";

		// Token: 0x02002EEA RID: 12010
		internal class SPChromeHelper
		{
			// Token: 0x17009608 RID: 38408
			// (get) Token: 0x0601D0AD RID: 118957 RVA: 0x009F30D8 File Offset: 0x009F12D8
			private string WebPartTitleID
			{
				get
				{
					return "WebPartTitle" + SPWebPartManager.GetQualifier(this._part);
				}
			}

			// Token: 0x17009609 RID: 38409
			// (get) Token: 0x0601D0AE RID: 118958 RVA: 0x009F30EF File Offset: 0x009F12EF
			private string WebPartZoneCellID
			{
				get
				{
					return "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(this._part);
				}
			}

			// Token: 0x0601D0AF RID: 118959 RVA: 0x009F3106 File Offset: 0x009F1306
			internal string GetWebPartMenuID(WebPart argPart)
			{
				return SPWebPartManager.GetDomObjectID(argPart) + "_Menu";
			}

			// Token: 0x1700960A RID: 38410
			// (get) Token: 0x0601D0B0 RID: 118960 RVA: 0x009F3118 File Offset: 0x009F1318
			private string WebPartMenuLinkID
			{
				get
				{
					return SPWebPartManager.GetDomObjectID(this._part) + "_MenuLink";
				}
			}

			// Token: 0x1700960B RID: 38411
			// (get) Token: 0x0601D0B1 RID: 118961 RVA: 0x009F312F File Offset: 0x009F132F
			private string WebPartMenuControlBoxID
			{
				get
				{
					return SPWebPartManager.GetDomObjectID(this._part) + "_MenuControlBox";
				}
			}

			// Token: 0x1700960C RID: 38412
			// (get) Token: 0x0601D0B2 RID: 118962 RVA: 0x009F3146 File Offset: 0x009F1346
			private string WebPartSelectionCbxID
			{
				get
				{
					return "SelectionCbxWebPart" + SPWebPartManager.GetQualifier(this._part);
				}
			}

			// Token: 0x1700960D RID: 38413
			// (get) Token: 0x0601D0B3 RID: 118963 RVA: 0x009F315D File Offset: 0x009F135D
			internal bool DownLevelRender
			{
				get
				{
					return SmartControl.GetDownLevelRender(this._spWebPartManager);
				}
			}

			// Token: 0x1700960E RID: 38414
			// (get) Token: 0x0601D0B4 RID: 118964 RVA: 0x009F316A File Offset: 0x009F136A
			private BrowserType BrowserType
			{
				get
				{
					return SmartControl.GetBrowserType(this._spWebPartManager);
				}
			}

			// Token: 0x1700960F RID: 38415
			// (get) Token: 0x0601D0B5 RID: 118965 RVA: 0x009F3177 File Offset: 0x009F1377
			private SPChrome.CssStyles ChromeStyles
			{
				get
				{
					return this._styles;
				}
			}

			// Token: 0x0601D0B6 RID: 118966 RVA: 0x009F317F File Offset: 0x009F137F
			public SPChromeHelper(WebPartZone zone, WebPartManager webPartManager, SPWeb web, bool designTimeHtml)
			{
				this.SPChromeHelperCore(zone, webPartManager, web, designTimeHtml);
			}

			// Token: 0x0601D0B7 RID: 118967 RVA: 0x009F319E File Offset: 0x009F139E
			public SPChromeHelper(WebPartZone zone, WebPartManager webPartManager, SPWeb web, bool designTimeHtml, WebPartChrome webPartChrome)
			{
				this._webPartChrome = webPartChrome;
				this.SPChromeHelperCore(zone, webPartManager, web, designTimeHtml);
			}

			// Token: 0x0601D0B8 RID: 118968 RVA: 0x009F31C5 File Offset: 0x009F13C5
			private void SPChromeHelperCore(WebPartZone zone, WebPartManager webPartManager, SPWeb web, bool designTimeHtml)
			{
				this._zone = zone;
				this._spWebPartManager = webPartManager as SPWebPartManager;
				this._web = web;
				this._designTimeHtml = designTimeHtml;
			}

			// Token: 0x0601D0B9 RID: 118969 RVA: 0x009F31E9 File Offset: 0x009F13E9
			private SPChrome.CssStyles CreateChromeStylesNone()
			{
				if (SPChrome.SPChromeHelper._stylesNone == null)
				{
					SPChrome.SPChromeHelper._stylesNone = new SPChrome.CssStylesNone();
				}
				return SPChrome.SPChromeHelper._stylesNone;
			}

			// Token: 0x0601D0BA RID: 118970 RVA: 0x009F3201 File Offset: 0x009F1401
			private SPChrome.CssStyles CreateChromeStylesBorderOnly()
			{
				if (SPChrome.SPChromeHelper._stylesBorderOnly == null)
				{
					SPChrome.SPChromeHelper._stylesBorderOnly = new SPChrome.CssStylesBorderOnly();
				}
				return SPChrome.SPChromeHelper._stylesBorderOnly;
			}

			// Token: 0x0601D0BB RID: 118971 RVA: 0x009F3219 File Offset: 0x009F1419
			private SPChrome.CssStyles CreateChromeStylesTitleOnly()
			{
				if (SPChrome.SPChromeHelper._stylesTitleOnly == null)
				{
					SPChrome.SPChromeHelper._stylesTitleOnly = new SPChrome.CssStylesTitleOnly();
				}
				return SPChrome.SPChromeHelper._stylesTitleOnly;
			}

			// Token: 0x0601D0BC RID: 118972 RVA: 0x009F3231 File Offset: 0x009F1431
			private SPChrome.CssStyles CreateChromeStylesStandard()
			{
				if (SPChrome.SPChromeHelper._stylesStandard == null)
				{
					SPChrome.SPChromeHelper._stylesStandard = new SPChrome.CssStyles();
				}
				return SPChrome.SPChromeHelper._stylesStandard;
			}

			// Token: 0x17009610 RID: 38416
			// (get) Token: 0x0601D0BD RID: 118973 RVA: 0x009F324C File Offset: 0x009F144C
			private bool UseV15UpRendering
			{
				get
				{
					if (this.m_use15upRendering != null)
					{
						return this.m_use15upRendering.Value;
					}
					this.m_use15upRendering = new bool?(SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Site.CompatibilityLevel >= 15);
					return this.m_use15upRendering.Value;
				}
			}

			// Token: 0x0601D0BE RID: 118974 RVA: 0x009F32B4 File Offset: 0x009F14B4
			internal Style CreateWebPartChromeStyle(WebPart webPart, PartChromeType chromeType)
			{
				SPChrome.CssStyles cssStyles = null;
				this._effectiveChromeType = chromeType;
				switch (this._effectiveChromeType)
				{
				case PartChromeType.TitleAndBorder:
					cssStyles = this.CreateChromeStylesStandard();
					break;
				case PartChromeType.None:
					cssStyles = this.CreateChromeStylesNone();
					break;
				case PartChromeType.TitleOnly:
					cssStyles = this.CreateChromeStylesTitleOnly();
					break;
				case PartChromeType.BorderOnly:
					cssStyles = this.CreateChromeStylesBorderOnly();
					break;
				}
				if (this.IsSelectedInternal(webPart))
				{
					cssStyles.CopyFrom(new SPChrome.CssStylesSelected());
				}
				return cssStyles;
			}

			// Token: 0x0601D0BF RID: 118975 RVA: 0x009F3324 File Offset: 0x009F1524
			private bool GetUseDefaultStyles(WebPart part, SPChromeSettings spChromeSettings)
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
				return part != null;
			}

			// Token: 0x0601D0C0 RID: 118976 RVA: 0x009F335C File Offset: 0x009F155C
			private bool GetOverflowAuto(WebPart part, SPChromeSettings spChromeSettings)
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
				return part != null;
			}

			// Token: 0x0601D0C1 RID: 118977 RVA: 0x009F3394 File Offset: 0x009F1594
			internal Microsoft.SharePoint.WebPartPages.Menu GetMenu(WebPart part, SPChromeSettings spChromeSettings)
			{
				return this.GetMenu(part, spChromeSettings, false);
			}

			// Token: 0x0601D0C2 RID: 118978 RVA: 0x009F33A0 File Offset: 0x009F15A0
			internal Microsoft.SharePoint.WebPartPages.Menu GetMenu(WebPart part, SPChromeSettings spChromeSettings, bool dontUseDefaultMenu)
			{
				Microsoft.SharePoint.WebPartPages.Menu menu;
				if (spChromeSettings != null && spChromeSettings._menuAccessed)
				{
					menu = spChromeSettings.Menu;
				}
				else
				{
					menu = this.GetMenuToRender(part, dontUseDefaultMenu);
				}
				return menu;
			}

			// Token: 0x0601D0C3 RID: 118979 RVA: 0x009F33CD File Offset: 0x009F15CD
			internal void SetupForRender(WebPart part)
			{
				this._part = part;
				this.SetupLayout();
				this.SetupEffectiveChromeType();
				this._styles = this.CreateWebPartChromeStyle(part, this._effectiveChromeType) as SPChrome.CssStyles;
			}

			// Token: 0x0601D0C4 RID: 118980 RVA: 0x009F33FC File Offset: 0x009F15FC
			internal void RenderHeader(HtmlTextWriter writer)
			{
				string text = ((!this._designTimeHtml && this.BrowserType == BrowserType.Type3 && this._effectiveChromeType != PartChromeType.None && this._part.ChromeState != PartChromeState.Minimized) ? "1" : "0");
				string text2 = string.Empty;
				if (this._hasCustomWidth)
				{
					text2 = text2 + "width:" + SPEncode.HtmlEncode(this._partWidth);
				}
				bool flag = false;
				StringBuilder stringBuilder = new StringBuilder();
				if (!this.EffectiveIsVisible && !this._designTimeHtml)
				{
					if (this.UseV15UpRendering)
					{
						stringBuilder.Append("ms-hide ");
					}
					else
					{
						text2 += "display:none;";
					}
					flag = true;
				}
				if (this.IsSelected && !this.CustomToolPaneShowing)
				{
					stringBuilder.Append(this.ChromeStyles.Selected);
					stringBuilder.Append(" ");
				}
				if (text2.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Style, text2, false);
				}
				if (this.UseV15UpRendering)
				{
					if (this.RenderMenuIn15Mode)
					{
						stringBuilder.Append("ms-webpart-unselected ");
					}
					if (!flag)
					{
						stringBuilder.Append("ms-webpart-chrome ");
						if (this._zone != null && this._zone.IsVerticalZone)
						{
							stringBuilder.Append("ms-webpart-chrome-vertical ");
						}
						if (!this._hasCustomWidth)
						{
							stringBuilder.Append("ms-webpart-chrome-fullWidth ");
						}
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString());
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
				}
				else
				{
					if (!this.IsSelected || this.CustomToolPaneShowing)
					{
						stringBuilder.Append("s4-wpTopTable ");
					}
					SmartControl.RenderBeginTable(writer, stringBuilder.ToString(), text);
				}
				SPWebPartManager spwebPartManager = ((this._part.Page == null) ? null : ((SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this._part.Page)));
				SPAttachedProperty spattachedProperty = ((spwebPartManager == null) ? null : spwebPartManager.AttachedProperties.Get(this._part, SPChrome.ChromeSettingsLabel));
				SPChromeSettings spchromeSettings = ((spattachedProperty == null) ? null : ((SPChromeSettings)spattachedProperty.Value));
				this._menu = this.GetMenu(this._part, spchromeSettings);
				if (this._menu != null && !this.ShouldRenderMenu(this._menu))
				{
					this._menu = null;
				}
				if (this._effectiveChromeType != PartChromeType.None && this._effectiveChromeType != PartChromeType.BorderOnly)
				{
					this.RenderHeaderTitleBar(writer);
				}
				if (!this.UseV15UpRendering)
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					if (this._effectiveChromeType != PartChromeType.None)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, this.ChromeStyles.Border, false);
					}
					this.RenderRtlIfNecessary(writer);
					writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
				}
				writer.Write("<div ");
				writer.Write(SPHttpUtility.NoEncode(this.GetAttributeStringForWebPartDiv(spchromeSettings)));
				writer.Write(">");
			}

			// Token: 0x0601D0C5 RID: 118981 RVA: 0x009F369A File Offset: 0x009F189A
			internal void RenderFooter(HtmlTextWriter writer)
			{
				if (this.UseV15UpRendering)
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

			// Token: 0x0601D0C6 RID: 118982 RVA: 0x009F36D4 File Offset: 0x009F18D4
			private void RenderRtlIfNecessary(HtmlTextWriter writer)
			{
				if (this._part.Direction == ContentDirection.NotSet)
				{
					if (this.IsBidiLocale)
					{
						writer.AddStyleAttribute("direction", "rtl");
						return;
					}
				}
				else
				{
					writer.AddStyleAttribute("direction", (this._part.Direction == ContentDirection.RightToLeft) ? "rtl" : "ltr");
				}
			}

			// Token: 0x0601D0C7 RID: 118983 RVA: 0x009F372C File Offset: 0x009F192C
			private void RenderHeaderTitleBar(HtmlTextWriter writer)
			{
				this.RenderRtlIfNecessary(writer);
				if (this.UseV15UpRendering)
				{
					if (this._hasCustomWidth)
					{
						writer.AddStyleAttribute("width", this._partWidth);
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-chrome-title", false);
					writer.AddAttribute(HtmlTextWriterAttribute.Id, SPWebPartManager.GetDomObjectID(this._part) + "_ChromeTitle", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
				}
				else
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					this.RenderBeginTable(writer);
					writer.AddAttribute(HtmlTextWriterAttribute.Class, this.ChromeStyles.Header, false);
					writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					this.RenderSpacingTd(writer);
				}
				if (this._showLayoutCanvas)
				{
					if (this._part.Zone == null || this._part.Zone.ID != "wpz")
					{
						writer.AddAttribute("onmousedown", string.Concat(new string[]
						{
							"MSOLayout_MoveWebPartStart(event, document.getElementById('",
							this.WebPartZoneCellID,
							"'), ",
							ScriptBuilder.MakeStringLiteral(WebPart.GetEffectiveTitleUnencoded(this._part)),
							", false)"
						}), false);
						writer.AddStyleAttribute(HtmlTextWriterStyle.Cursor, "move");
					}
					writer.AddAttribute("relatedwebpart", SPWebPartManager.GetDomObjectID(this._part), false);
				}
				this.RenderTitleTd(writer);
				if (this.RenderMenuIn15Mode || !this.UseV15UpRendering)
				{
					if (this.UseV15UpRendering)
					{
						if (HttpContext.Current == null || HttpContext.Current.Items["_SPChromeBrowserScriptRegistered"] == null)
						{
							if (this._part.Page != null)
							{
								ScriptManager.RegisterStartupScript(this._part.Page, this._part.GetType(), "_SPChromeBrowserScriptRegistered", "EnsureScript('browserScript', typeof(MSOLayout_ShowWPMenuAndCheckbox), null);", true);
							}
							HttpContext.Current.Items["_SPChromeBrowserScriptRegistered"] = true;
						}
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-controlBox ms-webpart-controlBox-hide", false);
						writer.AddAttribute(HtmlTextWriterAttribute.Id, this.WebPartMenuControlBoxID);
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
					}
					this.RenderBrowserSpecificTitleCells(writer);
					if (this.UseV15UpRendering)
					{
						writer.RenderEndTag();
					}
				}
				if (this.UseV15UpRendering)
				{
					writer.RenderEndTag();
					return;
				}
				this.RenderSpacingTd(writer);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}

			// Token: 0x0601D0C8 RID: 118984 RVA: 0x009F396C File Offset: 0x009F1B6C
			private void RenderTitleIcon(HtmlTextWriter writer)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.HtmlUrlAttributeEncode(SPChrome.GetTitleIconImageUrl(this._part)));
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(this.GetTitleAndOrDescriptionForAltTextNoEncode(this._part, true)));
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "16px");
				writer.AddAttribute(HtmlTextWriterAttribute.Height, "16px");
				writer.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle");
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
			}

			// Token: 0x0601D0C9 RID: 118985 RVA: 0x009F39E0 File Offset: 0x009F1BE0
			private string GetTitleAndOrDescriptionForAltTextNoEncode(WebPart part, bool includeDescription)
			{
				string text = WebPart.GetEffectiveTitleUnencoded(part, true, this._designTimeHtml, this._spWebPartManager);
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

			// Token: 0x0601D0CA RID: 118986 RVA: 0x009F3A21 File Offset: 0x009F1C21
			private void RenderBeginTable(HtmlTextWriter writer)
			{
				SmartControl.RenderBeginTable(writer, null, "0");
			}

			// Token: 0x0601D0CB RID: 118987 RVA: 0x009F3A30 File Offset: 0x009F1C30
			private void RenderTitleTd(HtmlTextWriter writer)
			{
				string titleUrl = SPChrome.GetTitleUrl(this._part);
				bool flag = !this._showLayoutCanvas && titleUrl != null && titleUrl.Length > 0;
				string titleAndOrDescriptionForAltTextNoEncode = this.GetTitleAndOrDescriptionForAltTextNoEncode(this._part, true);
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(titleAndOrDescriptionForAltTextNoEncode), false);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.WebPartTitleID, false);
				if (!this.UseV15UpRendering)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderTd", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "js-webpart-titleCell", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (this._hasCustomWidth && this._part.Page != null && !SmartControl.GetDownLevelRender(this._spWebPartManager))
				{
					if (!this.UseV15UpRendering)
					{
						stringBuilder.Append(" name=\"MSOFixedWidthTitle\" fixedWidth=\"");
						stringBuilder.Append(SPEncode.HtmlEncode(this._partWidth));
						stringBuilder.Append("\"");
					}
					stringBuilder.Append(" style=\"overflow:hidden;text-overflow:ellipsis;text-align:justify;\"");
					if (!this.UseV15UpRendering)
					{
						SPPageContentManager.RegisterStartupScript(this._part.Page, typeof(SPChrome), "FixedWidthSetup", "if (typeof(MSOWebPartPage_SetupFixedWidthWebParts)=='function') MSOWebPartPage_SetupFixedWidthWebParts(); else ExecuteOrDelayUntilBodyLoaded(SetupFixedWidthWebParts);");
					}
				}
				string text = (SPUtility.IsCompatibilityLevel15Up ? "h2" : "h3");
				if (this._designTimeHtml)
				{
					writer.Write("<div class=\"");
				}
				else if (stringBuilder.Length == 0)
				{
					writer.Write("<");
					writer.Write(text);
					writer.Write(" style=\"text-align:justify;\" class=\"");
				}
				else
				{
					writer.Write("<");
					writer.Write(text);
					writer.Write(" class=\"");
				}
				if (this.RenderMenuIn15Mode && this.UseV15UpRendering)
				{
					writer.Write(SPHttpUtility.NoEncode("ms-webpart-titleText-withMenu "));
				}
				writer.Write(SPHttpUtility.NoEncode(this.ChromeStyles.Title) + "\"" + SPHttpUtility.NoEncode(stringBuilder.ToString()) + ">");
				bool flag2 = this._zone == null || this._zone.ShowTitleIcons;
				if (flag2 && !this._designTimeHtml)
				{
					string titleIconImageUrl = SPChrome.GetTitleIconImageUrl(this._part);
					if (!string.IsNullOrEmpty(titleIconImageUrl))
					{
						this.RenderTitleIcon(writer);
						writer.Write("&#160;");
					}
				}
				if (flag)
				{
					SmartControl.RenderAccessKey(writer);
					writer.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(this.ReplaceTokens(titleUrl), true)), false);
					if (this._part is XsltListViewWebPart && DeltaPage.ClassicToModernOnePageNavigationEnabled)
					{
						writer.AddAttribute("onepagenavigationaction", "1", false);
						SPUtility.SetThreadContextValue<bool>("ShouldDeferLoadModuleLinkControl", true);
					}
					if (this._inWikiEditMode)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
					}
					else
					{
						writer.RenderBeginTag(HtmlTextWriterTag.A);
					}
				}
				SmartControl.RenderTitle(this._spWebPartManager, writer, WebPart.GetEffectiveTitle(this._part, this._designTimeHtml), SPEncode.HtmlEncode(this._part.Subtitle), SPWebPartManager.GetQualifier(this._part));
				if (flag)
				{
					writer.RenderEndTag();
				}
				if (this._designTimeHtml)
				{
					writer.Write("</div>");
				}
				else
				{
					writer.Write("</");
					writer.Write(text);
					writer.Write(">");
				}
				writer.RenderEndTag();
			}

			// Token: 0x0601D0CC RID: 118988 RVA: 0x009F3D50 File Offset: 0x009F1F50
			private string ReplaceTokens(string input)
			{
				string text = string.Empty;
				if (this._spWebPartManager != null)
				{
					text = SPWebPartManager.ReplaceTokens(this._spWebPartManager.GetHttpContext(), this._spWebPartManager.Web, this._part, input);
				}
				else if (input != null)
				{
					text = input;
				}
				return text;
			}

			// Token: 0x0601D0CD RID: 118989 RVA: 0x009F3D98 File Offset: 0x009F1F98
			private string GetAttributeStringForWebPartDiv(SPChromeSettings chromeSettings)
			{
				string text = string.Empty;
				string text2 = string.Empty;
				SPWebPartManager spwebPartManager = this._spWebPartManager;
				if (spwebPartManager == null)
				{
					spwebPartManager = ((this._part.Page == null) ? null : ((SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this._part.Page)));
				}
				string text3 = WSSProps.GetStorageKeyAsString(this._part, (spwebPartManager == null) ? null : spwebPartManager.AttachedProperties);
				XsltListViewWebPart xsltListViewWebPart = this._part as XsltListViewWebPart;
				if (xsltListViewWebPart != null && xsltListViewWebPart.realViewID != Guid.Empty)
				{
					text3 = xsltListViewWebPart.realViewID.ToString();
				}
				text = SPMenuCollection.AddAttributeToString(text, "WebPartID", text3);
				if (this._part.Zone != null && this._part.Zone.ID == "wpz")
				{
					text = SPMenuCollection.AddAttributeToString(text, "WebPartID2", Utility.IDToStorageKey(this._part.ID).ToString());
				}
				text = SPMenuCollection.AddAttributeToString(text, "HasPers", (!this._part.IsShared || this._part.HasUserData) ? "true" : "false");
				text = SPMenuCollection.AddAttributeToString(text, "id", SPWebPartManager.GetDomObjectID(this._part));
				if (this._hasCustomWidth)
				{
					text2 = text2 + "width:" + SPHttpUtility.HtmlEncode(this._partWidth) + ";";
				}
				else
				{
					text = SPMenuCollection.AddAttributeToString(text, "width", "100%");
				}
				bool flag = true;
				if (this._part is WebPart)
				{
					flag = ((WebPart)this._part).ConnectionFailed;
				}
				if (!flag && !string.IsNullOrEmpty(this._part.ConnectErrorMessage))
				{
					flag = true;
				}
				StringBuilder stringBuilder = new StringBuilder();
				if (this.GetUseDefaultStyles(this._part, chromeSettings) || (flag && this._spWebPartManager.GetInterfaceGroups(this._part) != null))
				{
					stringBuilder.Append(this.ChromeStyles.Body);
					stringBuilder.Append(" ");
				}
				if (this.UseV15UpRendering && (this._effectiveChromeType == PartChromeType.BorderOnly || this._effectiveChromeType == PartChromeType.TitleAndBorder))
				{
					stringBuilder.Append(this.ChromeStyles.Border);
					stringBuilder.Append(" ");
				}
				if (this._web != null && this._web.ASPXPageIndexMode != WebASPXPageIndexMode.Always && (this._web.ASPXPageIndexMode != WebASPXPageIndexMode.Automatic || (!this._web.AllowAutomaticASPXPageIndexing && (!(this._part is ISupportIndexing) || !(this._part as ISupportIndexing).IsSafeForIndexing()))))
				{
					stringBuilder.Append("noindex ");
				}
				if (this._effectiveChromeType != PartChromeType.None && this._effectiveChromeType != PartChromeType.BorderOnly)
				{
					stringBuilder.Append("ms-wpContentDivSpace ");
				}
				text = SPMenuCollection.AddAttributeToString(text, "class", stringBuilder.ToString());
				if (!this._part.IsShared)
				{
					text = SPMenuCollection.AddAttributeToString(text, "OnlyForMePart", "true");
				}
				if (!this._part.AllowMinimize)
				{
					text = SPMenuCollection.AddAttributeToString(text, "allowMinimize", "false");
				}
				if (!this._part.AllowClose || !SPWebPartManager.GetAllowLayoutChange(this._part))
				{
					text = SPMenuCollection.AddAttributeToString(text, "allowRemove", "false");
				}
				if (spwebPartManager == null || (!spwebPartManager.InDesignMode && !this._inWikiEditMode) || !spwebPartManager.GetAllowDelete(this._part))
				{
					text = SPMenuCollection.AddAttributeToString(text, "allowDelete", "false");
				}
				if (this._part.ExportMode == WebPartExportMode.None)
				{
					text = SPMenuCollection.AddAttributeToString(text, "allowExport", "false");
				}
				if (this.IsSelected)
				{
					text = SPMenuCollection.AddAttributeToString(text, "SelectedWebPart", "true");
				}
				string text4 = ((this._part == null) ? null : SPChrome.GetHelpUrl(this._part));
				if (!string.IsNullOrEmpty(text4))
				{
					text = SPMenuCollection.AddAttributeToString(text, "helpLink", SPEncode.HtmlEncode(this.ReplaceTokens(text4)));
					text = SPMenuCollection.AddAttributeToString(text, "helpMode", ((int)this._part.HelpMode).ToString(CultureInfo.InvariantCulture));
				}
				if (this._part.ChromeState == PartChromeState.Minimized)
				{
					text2 += "display:none;";
				}
				string height = SPChrome.GetHeight(this._part);
				if (height != null && height.Length > 0)
				{
					text2 = text2 + "height:" + SPHttpUtility.HtmlEncode(height) + ";";
				}
				if (((height != null && height.Length > 0) || this._hasCustomWidth) && this.GetOverflowAuto(this._part, chromeSettings))
				{
					text2 += "overflow:auto;";
				}
				return SPMenuCollection.AddAttributeToString(text, "style", text2);
			}

			// Token: 0x17009611 RID: 38417
			// (get) Token: 0x0601D0CE RID: 118990 RVA: 0x009F422C File Offset: 0x009F242C
			private bool EffectiveIsVisible
			{
				get
				{
					bool flag;
					if (this._part.IsStandalone && this._part is WebPart)
					{
						flag = ((WebPart)this._part).IsVisible;
					}
					else
					{
						flag = !this._part.Hidden;
					}
					return flag || this._showZoneLines;
				}
			}

			// Token: 0x17009612 RID: 38418
			// (get) Token: 0x0601D0CF RID: 118991 RVA: 0x009F4280 File Offset: 0x009F2480
			private bool IsSelected
			{
				get
				{
					return this.IsSelectedInternal(this._part);
				}
			}

			// Token: 0x0601D0D0 RID: 118992 RVA: 0x009F4290 File Offset: 0x009F2490
			private void SetupLayout()
			{
				if (this._spWebPartManager == null)
				{
					this._showLayoutCanvas = false;
					this._showZoneLines = false;
					this._inWikiEditMode = false;
				}
				else
				{
					this._showLayoutCanvas = this.CanUseLayout && this._spWebPartManager.ShowLayoutCanvas;
					this._showZoneLines = this._zone != null && this._zone.ShowZoneLines && this._spWebPartManager.GetPermissions(this._part) != Permissions.None;
					this._inWikiEditMode = this._zone != null && this._zone.InWikiEditMode;
				}
				this._partWidth = ((this._part != null) ? SPChrome.GetWidth(this._part) : null);
				this._hasCustomWidth = this._partWidth != null && this._partWidth.Length > 0;
			}

			// Token: 0x17009613 RID: 38419
			// (get) Token: 0x0601D0D1 RID: 118993 RVA: 0x009F4364 File Offset: 0x009F2564
			private bool RenderMenuIn15Mode
			{
				get
				{
					return (this._spWebPartManager != null && this._spWebPartManager.InDesignMode) || this._inWikiEditMode || this._hasCustomizedMenu;
				}
			}

			// Token: 0x0601D0D2 RID: 118994 RVA: 0x009F438C File Offset: 0x009F258C
			private void SetupEffectiveChromeType()
			{
				if (this._zone != null)
				{
					this._effectiveChromeType = this._zone.GetEffectiveChromeType(this._part);
					return;
				}
				if (this._part is WebPart)
				{
					WebPart webPart = this._part as WebPart;
					this._effectiveChromeType = webPart.EffectiveChromeType;
					return;
				}
				this._effectiveChromeType = PartChromeType.TitleAndBorder;
			}

			// Token: 0x17009614 RID: 38420
			// (get) Token: 0x0601D0D3 RID: 118995 RVA: 0x009F43E8 File Offset: 0x009F25E8
			private bool CanUseLayout
			{
				get
				{
					return !(this._part is ErrorWebPart) && (SPWebPartManager.GetAllowLayoutChange(this._part) && this._zone != null && this._zone.CanUseLayout && this._spWebPartManager != null) && this._spWebPartManager.GetPermissions(this._part) != Permissions.None;
				}
			}

			// Token: 0x0601D0D4 RID: 118996 RVA: 0x009F4447 File Offset: 0x009F2647
			private bool IsSelectedInternal(WebPart webPart)
			{
				return this._spWebPartManager != null && this._spWebPartManager.toolPane != null && this._spWebPartManager.toolPane.SelectedAspWebPart == webPart;
			}

			// Token: 0x17009615 RID: 38421
			// (get) Token: 0x0601D0D5 RID: 118997 RVA: 0x009F4473 File Offset: 0x009F2673
			private bool CustomToolPaneShowing
			{
				get
				{
					return this.IsCustomToolPaneShowing(this._part);
				}
			}

			// Token: 0x0601D0D6 RID: 118998 RVA: 0x009F4484 File Offset: 0x009F2684
			private bool IsCustomToolPaneShowing(WebPart argPart)
			{
				bool flag = false;
				if (this._spWebPartManager != null)
				{
					flag = this._spWebPartManager.toolPane != null && this._spWebPartManager.toolPane.InCustomToolPane;
				}
				return flag;
			}

			// Token: 0x17009616 RID: 38422
			// (get) Token: 0x0601D0D7 RID: 118999 RVA: 0x009F44BD File Offset: 0x009F26BD
			private bool IsBidiLocale
			{
				[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
				[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
				get
				{
					return Utility.IsBidiLocale((uint)CultureInfo.CurrentUICulture.LCID);
				}
			}

			// Token: 0x0601D0D8 RID: 119000 RVA: 0x009F44D0 File Offset: 0x009F26D0
			private void RenderMenu(HtmlTextWriter writer, Microsoft.SharePoint.WebPartPages.Menu menu)
			{
				writer.AddStyleAttribute("display", "none");
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				menu.MenuID = this.DetermineWebPartMenuID(menu);
				this.RenderWebPartMenu(writer, menu);
				bool flag = this.ShouldEnableConnectionsMenu();
				if (flag)
				{
					writer.AddStyleAttribute("display", "none");
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					SPMenuCollection.Render(SPMenuCollection.MenuName.Connections, writer, true, this._spWebPartManager, this._part);
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
			}

			// Token: 0x0601D0D9 RID: 119001 RVA: 0x009F454C File Offset: 0x009F274C
			private string DetermineWebPartMenuID(Microsoft.SharePoint.WebPartPages.Menu menu)
			{
				if (!menu.IsWebPartPageDefaultMenu || this._part.Page is WikiEditPage)
				{
					return this.GetWebPartMenuID(this._part);
				}
				return "MSOMenu_WebPartMenu";
			}

			// Token: 0x0601D0DA RID: 119002 RVA: 0x009F457A File Offset: 0x009F277A
			private void RenderWebPartMenu(HtmlTextWriter writer, Microsoft.SharePoint.WebPartPages.Menu menu)
			{
				if (!menu.IsWebPartPageDefaultMenu || this._part.Page is WikiEditPage)
				{
					menu.RenderAsPopup(writer, this._part);
					return;
				}
				this._spWebPartManager.RenderDefaultWebPartMenu(writer);
			}

			// Token: 0x0601D0DB RID: 119003 RVA: 0x009F45B0 File Offset: 0x009F27B0
			private bool ShouldEnableConnectionsMenu()
			{
				return this._spWebPartManager.InDesignMode && this._spWebPartManager.GetPermissions(this._part) != Permissions.None;
			}

			// Token: 0x0601D0DC RID: 119004 RVA: 0x009F45D8 File Offset: 0x009F27D8
			private void EnsureOptionsInMenu(WebPart argPart, ref Microsoft.SharePoint.WebPartPages.Menu menu)
			{
				if ((this._spWebPartManager != null && this._spWebPartManager.InDesignMode) || (this.IsSelectedInternal(argPart) && this._spWebPartManager != null && this._spWebPartManager.DisplayMode == SPWebPartManager.DownLevelWebPartMenuDisplayMode))
				{
					bool flag = this._spWebPartManager == null || this._spWebPartManager.GetAllowDelete(argPart);
					if (menu.MenuItems.ItemFromID("MSOMenu_Delete") == null && flag)
					{
						MenuItem deleteMenuItem = this._spWebPartManager.GetDeleteMenuItem(argPart);
						deleteMenuItem.BeginSection = true;
						menu.MenuItems.Add(deleteMenuItem);
					}
				}
			}

			// Token: 0x0601D0DD RID: 119005 RVA: 0x009F466C File Offset: 0x009F286C
			private void AddVerbsToMenu(WebPart argPart, ref Microsoft.SharePoint.WebPartPages.Menu menu)
			{
				menu.IsWebPartPageDefaultMenu = false;
				menu.MenuID = this.GetWebPartMenuID(argPart);
				bool flag = true;
				int num = 0;
				foreach (object obj in argPart.Verbs)
				{
					WebPartVerb webPartVerb = (WebPartVerb)obj;
					MenuItem menuItem = new MenuItem(webPartVerb.Text, webPartVerb.ClientClickHandler);
					if (flag)
					{
						menuItem.BeginSection = true;
						flag = false;
					}
					menuItem.WebPartVerbServerEvent = webPartVerb.ServerClickHandler;
					menuItem.Enabled = webPartVerb.Enabled;
					menuItem.Checked = webPartVerb.Checked;
					menuItem.Icon = webPartVerb.ImageUrl;
					menuItem.MenuID = SPWebPartManager.GetVerbOptionId(argPart, num, webPartVerb);
					menuItem.PopupText = webPartVerb.Description;
					menu.MenuItems.Add(menuItem);
					num++;
				}
			}

			// Token: 0x0601D0DE RID: 119006 RVA: 0x009F4760 File Offset: 0x009F2960
			internal Microsoft.SharePoint.WebPartPages.Menu GetMenuToRender(WebPart part)
			{
				return this.GetMenuToRender(part, false);
			}

			// Token: 0x0601D0DF RID: 119007 RVA: 0x009F476C File Offset: 0x009F296C
			internal Microsoft.SharePoint.WebPartPages.Menu GetMenuToRender(WebPart argPart, bool dontUseDefaultMenu)
			{
				Microsoft.SharePoint.WebPartPages.Menu menu = null;
				bool flag = argPart.Parent is WebPartPreview;
				if (this._spWebPartManager != null && !this.IsCustomToolPaneShowing(argPart) && !flag)
				{
					dontUseDefaultMenu |= argPart.Verbs != null && argPart.Verbs.Count > 0;
					WebPart webPart = argPart as WebPart;
					if (dontUseDefaultMenu)
					{
						if (webPart != null && !webPart.WebPartMenuReadOnly.IsWebPartPageDefaultMenu)
						{
							menu = webPart.WebPartMenuReadOnly;
						}
						else
						{
							menu = ((this._spWebPartManager != null) ? this._spWebPartManager.GetDefaultWebPartMenu(argPart) : new Microsoft.SharePoint.WebPartPages.Menu());
							menu.MenuID = this.GetWebPartMenuID(argPart);
						}
					}
					else if (webPart != null)
					{
						menu = webPart.WebPartMenuReadOnly;
					}
					else
					{
						menu = this._spWebPartManager.DefaultWebPartMenu;
					}
					if (menu != null)
					{
						if (menu.IsWebPartPageDefaultMenu)
						{
							if (this._spWebPartManager.GetPermissions(argPart) == Permissions.None)
							{
								menu = this._spWebPartManager.GetDefaultWebPartMenu(argPart);
							}
						}
						else
						{
							this.EnsureOptionsInMenu(argPart, ref menu);
						}
						if (argPart.Verbs != null && argPart.Verbs.Count > 0)
						{
							this._hasCustomizedMenu = true;
							this.AddVerbsToMenu(argPart, ref menu);
						}
					}
				}
				return menu;
			}

			// Token: 0x0601D0E0 RID: 119008 RVA: 0x009F4888 File Offset: 0x009F2A88
			private bool ShouldRenderMenu(Microsoft.SharePoint.WebPartPages.Menu menu)
			{
				bool flag = false;
				if (menu.IsParent)
				{
					foreach (object obj in menu.MenuItems)
					{
						MenuItem menuItem = (MenuItem)obj;
						if (menuItem.Visible)
						{
							flag = true;
							break;
						}
					}
				}
				return flag;
			}

			// Token: 0x0601D0E1 RID: 119009 RVA: 0x009F48F4 File Offset: 0x009F2AF4
			private void RenderSelectionTd(HtmlTextWriter writer)
			{
				string @string = WebPartPageResource.GetString("WebPartSelectionCbxAltText", new object[] { this.GetTitleAndOrDescriptionForAltTextNoEncode(this._part, false) });
				if (!this.UseV15UpRendering)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderTdSelection", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderTdSelSpan", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				else
				{
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "checkbox", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.WebPartSelectionCbxID, false);
				if (!this.UseV15UpRendering)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderCbxHidden", false);
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-cursorDefault", false);
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(@string), false);
				if (!this.UseV15UpRendering)
				{
					writer.AddAttribute("onblur", "this.className='ms-WPHeaderCbxHidden'", false);
					writer.AddAttribute("onfocus", "this.className='ms-WPHeaderCbxVisible'", false);
				}
				else
				{
					writer.AddAttribute("onfocus", "SP.SOD.executeFunc('browserScript', 'MSOLayout_ShowWPMenuAndCheckbox', function () { MSOLayout_ShowWPMenuAndCheckbox('" + this.WebPartMenuControlBoxID + "'); });");
					writer.AddAttribute("onblur", string.Concat(new string[] { "SP.SOD.executeFunc('browserScript', 'MSOLayout_HideWPMenuAndCheckbox', function () { MSOLayout_HideWPMenuAndCheckbox('", this.WebPartMenuControlBoxID, "', '", this.WebPartSelectionCbxID, "'); });" }));
				}
				writer.AddAttribute("onkeyup", "WpCbxKeyHandler(event);", false);
				writer.AddAttribute("onmouseup", "WpCbxSelect(event); return false;", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "TrapMenuClick(event); return false;", false);
				writer.RenderBeginTag(HtmlTextWriterTag.Input);
				writer.RenderEndTag();
				if (!this.UseV15UpRendering)
				{
					writer.RenderEndTag();
				}
				writer.RenderEndTag();
			}

			// Token: 0x0601D0E2 RID: 119010 RVA: 0x009F4A94 File Offset: 0x009F2C94
			private void RenderSpacingTd(HtmlTextWriter writer)
			{
				if (this._web.UIVersion >= 4)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Align, "left", false);
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-wpTdSpace", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					writer.Write("&#160;");
					writer.RenderEndTag();
				}
			}

			// Token: 0x0601D0E3 RID: 119011 RVA: 0x009F4AE4 File Offset: 0x009F2CE4
			private void RenderMenuTd(HtmlTextWriter writer, Microsoft.SharePoint.WebPartPages.Menu menu)
			{
				if (menu != null)
				{
					string text = this.DetermineWebPartMenuID(menu);
					bool flag = this.ShouldEnableConnectionsMenu();
					string text2 = string.Concat(new string[]
					{
						"('",
						text,
						"', this, '",
						SPWebPartManager.GetDomObjectID(this._part),
						"','",
						flag.ToString(),
						"');"
					});
					string text3 = "OpenWebPartMenuFromLink" + text2 + " return false;";
					string text4 = "OpenWebPartMenu" + text2 + " TrapMenuClick(event); return false;";
					string titleAndOrDescriptionForAltTextNoEncode = this.GetTitleAndOrDescriptionForAltTextNoEncode(this._part, false);
					string webPartMenuAltText = this.GetWebPartMenuAltText(titleAndOrDescriptionForAltTextNoEncode);
					if (!this.UseV15UpRendering)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Align, "right", false);
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPHeaderTdMenu", false);
					}
					else
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "js-webpart-menuCell", false);
					}
					writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(text4), false);
					if (!this.UseV15UpRendering)
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Td);
					}
					else
					{
						writer.RenderBeginTag(HtmlTextWriterTag.Div);
					}
					this.RenderMenu(writer, menu);
					if (!this.UseV15UpRendering)
					{
						writer.Write("<div class=\"ms-WPMenuDiv\"");
						writer.Write(" onmouseout=\"this.className='ms-WPMenuDiv'\"");
						writer.Write(" onmouseover=\"this.className='ms-WPMenuDivHover'\">");
					}
					this.RenderLinkTagBeginForAccessibility(writer, text3, webPartMenuAltText, text);
					if (this.UseV15UpRendering)
					{
						writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-menuArrowSpan");
						writer.RenderBeginTag(HtmlTextWriterTag.Span);
					}
					Image image = new Image();
					image.BorderWidth = 0;
					if (!this.UseV15UpRendering)
					{
						image.CssClass = "ms-WPHeaderMenuImg";
					}
					image.AlternateText = SPHttpUtility.NoEncode(webPartMenuAltText);
					if (this._web.UIVersion == 4)
					{
						image.ImageUrl = SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(this.ChromeStyles.MenuSrc));
					}
					else
					{
						image.ImageUrl = SPHttpUtility.NoEncode(this.ChromeStyles.MenuSrcCluster);
						image.CssClass = "ms-webpart-menuArrowImg";
					}
					image.RenderControl(writer);
					if (this.UseV15UpRendering)
					{
						writer.RenderEndTag();
					}
					this.RenderLinkTagEndForAccessibility(writer);
					if (!this.UseV15UpRendering)
					{
						writer.Write("</div>");
					}
					writer.RenderEndTag();
				}
			}

			// Token: 0x0601D0E4 RID: 119012 RVA: 0x009F4D08 File Offset: 0x009F2F08
			private string GetWebPartMenuAltText(string webPartTitle)
			{
				string @string = WebPartPageResource.GetString("WebPartMenuAltText");
				int num = 0;
				for (int i = 0; i < webPartTitle.Length; i++)
				{
					if (webPartTitle[i] == @string[num])
					{
						num++;
					}
					else
					{
						num = 0;
					}
				}
				return webPartTitle.Substring(0, webPartTitle.Length - num).TrimEnd(new char[] { ' ' }) + " " + @string.TrimStart(new char[] { ' ' });
			}

			// Token: 0x0601D0E5 RID: 119013 RVA: 0x009F4D8C File Offset: 0x009F2F8C
			private void RenderLinkTagBeginForAccessibility(HtmlTextWriter writer, string openMenuString, string webPartMenuLinkTitle, string webPartMenuId)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.HtmlEncode(openMenuString), false);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.WebPartMenuLinkID, false);
				writer.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(document.getElementById('" + this.WebPartMenuLinkID + "'), 13, 40, event)", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "#");
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(webPartMenuLinkTitle), false);
				if (!this.UseV15UpRendering)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-wpselectlink");
					writer.AddAttribute("onblur", "UpdateWebPartMenuFocus(this, 'ms-wpselectlink', 'ms-WPEditText');", false);
					writer.AddAttribute("onfocus", "UpdateWebPartMenuFocus(this, 'ms-wpselectlinkfocus', 'ms-WPEditTextVisible');", false);
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-menuLink");
					writer.AddAttribute("onfocus", "SP.SOD.executeFunc('browserScript', 'MSOLayout_ShowWPMenuAndCheckbox', function () { MSOLayout_ShowWPMenuAndCheckbox('" + this.WebPartMenuControlBoxID + "'); });");
				}
				writer.AddAttribute("menuid", SPHttpUtility.HtmlEncode(webPartMenuId), false);
				writer.RenderBeginTag(HtmlTextWriterTag.A);
			}

			// Token: 0x0601D0E6 RID: 119014 RVA: 0x009F4E74 File Offset: 0x009F3074
			private void RenderLinkTagEndForAccessibility(HtmlTextWriter writer)
			{
				writer.RenderEndTag();
			}

			// Token: 0x0601D0E7 RID: 119015 RVA: 0x009F4E7C File Offset: 0x009F307C
			private void RenderMinMaxCell(HtmlTextWriter writer)
			{
				SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this._part.Page);
				if (spwebPartManager != null && !spwebPartManager.ViewMode && this._part.AllowMinimize && spwebPartManager.GetPermissions(this._part) != Permissions.None)
				{
					string text = WebPartPageResource.GetString("MinimizeWebPartAltText", new object[] { this.GetTitleAndOrDescriptionForAltTextNoEncode(this._part, false) });
					string text2 = "images/DLMin.gif";
					string text3 = "Minimized";
					string text4 = SPWebPartManager.GetDomObjectID(this._part) + "_Minimize";
					if (this._part.ChromeState == PartChromeState.Minimized)
					{
						text = WebPartPageResource.GetString("RestoreWebPartAltText", new object[] { this.GetTitleAndOrDescriptionForAltTextNoEncode(this._part, false) });
						text2 = "images/DLMax.gif";
						text3 = "Normal";
						text4 = SPWebPartManager.GetDomObjectID(this._part) + "_Restore";
					}
					string storageKeyAsString = WSSProps.GetStorageKeyAsString(this._part, (spwebPartManager == null) ? null : spwebPartManager.AttachedProperties);
					string text5 = "MSOLayout_MinimizeRestoreDownLevel";
					string text6 = string.Concat(new string[]
					{
						text5,
						"('",
						SPEncode.ScriptEncode(storageKeyAsString),
						"','",
						text3,
						"');"
					});
					string text7 = "javascript:" + Utility.BuildSODEnsureScriptFuncCommand("browserScript", text5, text6);
					this.RenderTitleCell(writer, text7, text2, text, text4);
				}
			}

			// Token: 0x0601D0E8 RID: 119016 RVA: 0x009F4FFC File Offset: 0x009F31FC
			private void RenderRemoveCell(HtmlTextWriter writer)
			{
				SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this._part.Page);
				if (this._part.AllowClose && SPWebPartManager.GetAllowLayoutChange(this._part) && spwebPartManager != null && spwebPartManager.GetPermissions(this._part) != Permissions.None)
				{
					string text = string.Empty;
					if (this.DownLevelRender)
					{
						string storageKeyAsString = WSSProps.GetStorageKeyAsString(this._part, (spwebPartManager == null) ? null : spwebPartManager.AttachedProperties);
						text = string.Concat(new string[]
						{
							"javascript:MSOLayout_RemoveWebPartDownLevel('",
							storageKeyAsString,
							"',",
							this.IsSelected ? "true" : "false",
							")"
						});
					}
					else
					{
						text = "javascript:MSOLayout_RemoveWebPart(document.getElementById('" + SPWebPartManager.GetDomObjectID(this._part) + "'))";
					}
					string @string = WebPartPageResource.GetString("CloseWebPartAltText", new object[] { this.GetTitleAndOrDescriptionForAltTextNoEncode(this._part, false) });
					string text2 = "images/ptclose.gif";
					this.RenderTitleCell(writer, text, text2, @string, SPWebPartManager.GetDomObjectID(this._part) + "_Close");
				}
			}

			// Token: 0x0601D0E9 RID: 119017 RVA: 0x009F5130 File Offset: 0x009F3330
			private void RenderDownLevelMenuCell(HtmlTextWriter writer, Microsoft.SharePoint.WebPartPages.Menu menu)
			{
				if (menu != null)
				{
					this.RenderTitleCell(writer, ToolPane.GetShowToolPaneEventInternal(this._part, SPWebPartManager.DownLevelWebPartMenuDisplayMode, PostbackSource.Unknown), "images/wpmenuarrow.png", WebPartPageResource.GetString("WebPartMenuAltText", new object[] { this.GetTitleAndOrDescriptionForAltTextNoEncode(this._part, false) }), this.WebPartMenuLinkID);
				}
			}

			// Token: 0x0601D0EA RID: 119018 RVA: 0x009F5188 File Offset: 0x009F3388
			private void RenderTitleCell(HtmlTextWriter writer, string onClick, string src, string localizedTitle, string linkID)
			{
				if (this.UseV15UpRendering)
				{
					string text = "ms-webpart-chrome-title-pad" + (this.IsBidiLocale ? "left" : "right");
					writer.AddAttribute(HtmlTextWriterAttribute.Class, text + " ms-webpart-chrome-title", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
				}
				else
				{
					writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "10px");
					writer.AddStyleAttribute(this.IsBidiLocale ? HtmlTextWriterStyle.PaddingLeft : HtmlTextWriterStyle.PaddingRight, "2px");
					writer.AddAttribute(HtmlTextWriterAttribute.Valign, "middle", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
				}
				writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(localizedTitle), false);
				writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClick, false);
				if (linkID != null && linkID.Length > 0)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Id, linkID, false);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-HoverCellInActive", false);
				writer.AddAttribute("onmouseout", "this.className='ms-HoverCellInActive'", false);
				writer.AddAttribute("onmouseover", "this.className='ms-HoverCellActiveDark'", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Align, "absmiddle", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
				writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(src)), false);
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, SPHttpUtility.HtmlEncode(localizedTitle), false);
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}

			// Token: 0x0601D0EB RID: 119019 RVA: 0x009F52E8 File Offset: 0x009F34E8
			private void RenderBrowserSpecificTitleCells(HtmlTextWriter writer)
			{
				if (this._part.Page != null && !this._designTimeHtml)
				{
					if (HttpContext.Current == null)
					{
						this.RenderMenuTd(writer, this._menu);
						this.RenderSelectionTd(writer);
						return;
					}
					switch (this.BrowserType)
					{
					case BrowserType.Type1:
						this.RenderMenuTd(writer, this._menu);
						this.RenderSelectionTd(writer);
						if (this._showZoneLines && this._web.UIVersion < 4)
						{
							this.RenderRemoveCell(writer);
							return;
						}
						break;
					case BrowserType.Type2:
						if (Utility.GetBrowserTier(HttpContext.Current) <= 2)
						{
							this.RenderMenuTd(writer, this._menu);
						}
						else
						{
							this.RenderDownLevelMenuCell(writer, this._menu);
						}
						this.RenderSelectionTd(writer);
						if (this._showZoneLines && this._web.UIVersion < 4)
						{
							this.RenderRemoveCell(writer);
							return;
						}
						break;
					case BrowserType.Type3:
						this.RenderMinMaxCell(writer);
						break;
					default:
						return;
					}
				}
			}

			// Token: 0x0401871D RID: 100125
			private WebPartZone _zone;

			// Token: 0x0401871E RID: 100126
			private WebPart _part;

			// Token: 0x0401871F RID: 100127
			private Microsoft.SharePoint.WebPartPages.Menu _menu;

			// Token: 0x04018720 RID: 100128
			private SPWebPartManager _spWebPartManager;

			// Token: 0x04018721 RID: 100129
			private SPWeb _web;

			// Token: 0x04018722 RID: 100130
			private bool _designTimeHtml;

			// Token: 0x04018723 RID: 100131
			private WebPartChrome _webPartChrome;

			// Token: 0x04018724 RID: 100132
			private string _partWidth;

			// Token: 0x04018725 RID: 100133
			private bool _showLayoutCanvas;

			// Token: 0x04018726 RID: 100134
			private bool _showZoneLines;

			// Token: 0x04018727 RID: 100135
			private bool _inWikiEditMode;

			// Token: 0x04018728 RID: 100136
			private bool _hasCustomizedMenu;

			// Token: 0x04018729 RID: 100137
			private bool _hasCustomWidth;

			// Token: 0x0401872A RID: 100138
			private PartChromeType _effectiveChromeType;

			// Token: 0x0401872B RID: 100139
			private SPChrome.CssStyles _styles;

			// Token: 0x0401872C RID: 100140
			private static SPChrome.CssStyles _stylesStandard;

			// Token: 0x0401872D RID: 100141
			private static SPChrome.CssStyles _stylesTitleOnly;

			// Token: 0x0401872E RID: 100142
			private static SPChrome.CssStyles _stylesBorderOnly;

			// Token: 0x0401872F RID: 100143
			private static SPChrome.CssStyles _stylesNone;

			// Token: 0x04018730 RID: 100144
			private bool? m_use15upRendering = null;
		}

		// Token: 0x02002EEB RID: 12011
		internal class CssStyles : Style
		{
			// Token: 0x0601D0EC RID: 119020 RVA: 0x009F53CD File Offset: 0x009F35CD
			public CssStyles()
			{
				this._selectedCssClass = "";
			}

			// Token: 0x0601D0ED RID: 119021 RVA: 0x009F53E0 File Offset: 0x009F35E0
			public CssStyles(string selectedCssClass)
			{
				this._selectedCssClass = selectedCssClass;
			}

			// Token: 0x0601D0EE RID: 119022 RVA: 0x009F53F0 File Offset: 0x009F35F0
			public override void CopyFrom(Style s)
			{
				SPChrome.CssStyles cssStyles = s as SPChrome.CssStyles;
				this._selectedCssClass = cssStyles._selectedCssClass;
			}

			// Token: 0x17009617 RID: 38423
			// (get) Token: 0x0601D0EF RID: 119023 RVA: 0x009F5410 File Offset: 0x009F3610
			public virtual string Header
			{
				get
				{
					return "ms-WPHeader";
				}
			}

			// Token: 0x17009618 RID: 38424
			// (get) Token: 0x0601D0F0 RID: 119024 RVA: 0x009F5417 File Offset: 0x009F3617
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

			// Token: 0x17009619 RID: 38425
			// (get) Token: 0x0601D0F1 RID: 119025 RVA: 0x009F542B File Offset: 0x009F362B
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

			// Token: 0x1700961A RID: 38426
			// (get) Token: 0x0601D0F2 RID: 119026 RVA: 0x009F543F File Offset: 0x009F363F
			public virtual string Border
			{
				get
				{
					return "ms-WPBorder";
				}
			}

			// Token: 0x1700961B RID: 38427
			// (get) Token: 0x0601D0F3 RID: 119027 RVA: 0x009F5446 File Offset: 0x009F3646
			public virtual string Body
			{
				get
				{
					return "ms-WPBody";
				}
			}

			// Token: 0x1700961C RID: 38428
			// (get) Token: 0x0601D0F4 RID: 119028 RVA: 0x009F544D File Offset: 0x009F364D
			public virtual string Selected
			{
				get
				{
					return this._selectedCssClass;
				}
			}

			// Token: 0x1700961D RID: 38429
			// (get) Token: 0x0601D0F5 RID: 119029 RVA: 0x009F5455 File Offset: 0x009F3655
			public virtual string MenuSrc
			{
				get
				{
					return "images/wpmenuarrow.png";
				}
			}

			// Token: 0x1700961E RID: 38430
			// (get) Token: 0x0601D0F6 RID: 119030 RVA: 0x009F545C File Offset: 0x009F365C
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

			// Token: 0x04018731 RID: 100145
			private string _selectedCssClass;
		}

		// Token: 0x02002EEC RID: 12012
		internal class CssStylesSelected : SPChrome.CssStyles
		{
			// Token: 0x0601D0F7 RID: 119031 RVA: 0x009F5484 File Offset: 0x009F3684
			public CssStylesSelected()
				: base(SPUtility.IsCompatibilityLevel15Up ? "ms-webpart-selected" : "ms-WPSelected")
			{
			}
		}

		// Token: 0x02002EED RID: 12013
		private class CssStylesNone : SPChrome.CssStyles
		{
			// Token: 0x1700961F RID: 38431
			// (get) Token: 0x0601D0F8 RID: 119032 RVA: 0x009F549F File Offset: 0x009F369F
			public override string Border
			{
				get
				{
					return "";
				}
			}
		}

		// Token: 0x02002EEE RID: 12014
		private class CssStylesBorderOnly : SPChrome.CssStyles
		{
			// Token: 0x17009620 RID: 38432
			// (get) Token: 0x0601D0FA RID: 119034 RVA: 0x009F54AE File Offset: 0x009F36AE
			public override string Border
			{
				get
				{
					return "ms-WPBorderBorderOnly";
				}
			}
		}

		// Token: 0x02002EEF RID: 12015
		private class CssStylesTitleOnly : SPChrome.CssStyles
		{
			// Token: 0x17009621 RID: 38433
			// (get) Token: 0x0601D0FC RID: 119036 RVA: 0x009F54BD File Offset: 0x009F36BD
			public override string Border
			{
				get
				{
					return "";
				}
			}
		}
	}
}
