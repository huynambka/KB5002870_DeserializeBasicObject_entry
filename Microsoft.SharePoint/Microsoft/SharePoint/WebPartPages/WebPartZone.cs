using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FC9 RID: 12233
	[Designer(typeof(WebPartZoneDesigner))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WebPartZone : WebPartZone, INamingContainer
	{
		// Token: 0x0601D9AD RID: 121261 RVA: 0x00A33F30 File Offset: 0x00A32130
		private void ThrowIfLocked()
		{
			if (this._propertiesLocked)
			{
				throw new ArgumentException(WebPartPageResource.GetString("PropertiesLocked"));
			}
		}

		// Token: 0x0601D9AE RID: 121262 RVA: 0x00A33F4A File Offset: 0x00A3214A
		private void ThrowIfOrientationContainerWidthMismatch(Orientation o, string cw)
		{
			if (o == global::System.Web.UI.WebControls.Orientation.Horizontal && this.containerWidth != null)
			{
				throw new ArgumentException(WebPartPageResource.GetStringTemp("OrientationContainerWidthMismatch", SPHttpUtility.HtmlEncode(this.ID)));
			}
		}

		// Token: 0x0601D9AF RID: 121263 RVA: 0x00A33F72 File Offset: 0x00A32172
		protected override ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this);
		}

		// Token: 0x17009841 RID: 38977
		// (get) Token: 0x0601D9B1 RID: 121265 RVA: 0x00A33F89 File Offset: 0x00A32189
		// (set) Token: 0x0601D9B0 RID: 121264 RVA: 0x00A33F7A File Offset: 0x00A3217A
		public bool AllowPersonalization
		{
			get
			{
				return this.allowPersonalization;
			}
			set
			{
				this.ThrowIfLocked();
				this.allowPersonalization = value;
			}
		}

		// Token: 0x17009842 RID: 38978
		// (get) Token: 0x0601D9B3 RID: 121267 RVA: 0x00A33FA0 File Offset: 0x00A321A0
		// (set) Token: 0x0601D9B2 RID: 121266 RVA: 0x00A33F91 File Offset: 0x00A32191
		public bool AllowCustomization
		{
			get
			{
				return this.allowCustomization;
			}
			set
			{
				this.ThrowIfLocked();
				this.allowCustomization = value;
			}
		}

		// Token: 0x17009843 RID: 38979
		// (get) Token: 0x0601D9B5 RID: 121269 RVA: 0x00A33FBE File Offset: 0x00A321BE
		// (set) Token: 0x0601D9B4 RID: 121268 RVA: 0x00A33FA8 File Offset: 0x00A321A8
		public override string HeaderText
		{
			get
			{
				return Utility.GetMemberString(this._headerText);
			}
			set
			{
				this.ThrowIfLocked();
				this._headerText = value;
				this._displayTitle = null;
			}
		}

		// Token: 0x17009844 RID: 38980
		// (get) Token: 0x0601D9B6 RID: 121270 RVA: 0x00A33FCC File Offset: 0x00A321CC
		public override string DisplayTitle
		{
			get
			{
				if (this._displayTitle == null)
				{
					this._displayTitle = this.HeaderText;
					if (this._displayTitle == null || this._displayTitle.Length == 0)
					{
						this._displayTitle = "loc:ZONE";
						if (base.WebPartManager != null)
						{
							int num = base.WebPartManager.Zones.IndexOf(this) + 1;
							this._displayTitle += num.ToString(CultureInfo.InvariantCulture);
						}
					}
					if (this._displayTitle.ToLower(CultureInfo.InvariantCulture).StartsWith("loc:"))
					{
						this._displayTitle = this._displayTitle.Remove(0, 4);
						string @string = WebPartPageResource.GetString(this._displayTitle.ToUpper(CultureInfo.InvariantCulture));
						if (@string != null)
						{
							this._displayTitle = @string;
						}
					}
				}
				return this._displayTitle;
			}
		}

		// Token: 0x17009845 RID: 38981
		// (get) Token: 0x0601D9B7 RID: 121271 RVA: 0x00A3409E File Offset: 0x00A3229E
		// (set) Token: 0x0601D9B8 RID: 121272 RVA: 0x00A340AB File Offset: 0x00A322AB
		public string ContainerWidth
		{
			get
			{
				return Utility.GetMemberString(this.containerWidth);
			}
			set
			{
				this.ThrowIfLocked();
				this.ThrowIfOrientationContainerWidthMismatch(this.LayoutOrientation, value);
				Utility.SetMemberString(ref this.containerWidth, value);
			}
		}

		// Token: 0x17009846 RID: 38982
		// (get) Token: 0x0601D9B9 RID: 121273 RVA: 0x00A340CC File Offset: 0x00A322CC
		// (set) Token: 0x0601D9BA RID: 121274 RVA: 0x00A340D4 File Offset: 0x00A322D4
		public override bool AllowLayoutChange
		{
			get
			{
				return base.AllowLayoutChange;
			}
			set
			{
				this.ThrowIfLocked();
				base.AllowLayoutChange = value;
			}
		}

		// Token: 0x17009847 RID: 38983
		// (get) Token: 0x0601D9BB RID: 121275 RVA: 0x00A340E3 File Offset: 0x00A322E3
		// (set) Token: 0x0601D9BC RID: 121276 RVA: 0x00A340EB File Offset: 0x00A322EB
		[Category("Important")]
		public override string ID
		{
			get
			{
				return base.ID;
			}
			set
			{
				base.ID = value;
			}
		}

		// Token: 0x17009848 RID: 38984
		// (get) Token: 0x0601D9BD RID: 121277 RVA: 0x00A340F4 File Offset: 0x00A322F4
		internal bool ShowZoneLines
		{
			get
			{
				return this._showZoneLines;
			}
		}

		// Token: 0x0601D9BE RID: 121278 RVA: 0x00A340FC File Offset: 0x00A322FC
		internal static int CompareZoneIDs(string zoneID, string webPartZoneID)
		{
			if (zoneID != null && webPartZoneID != null)
			{
				return string.Compare(zoneID, 0, webPartZoneID, 0, 64, true);
			}
			if (zoneID == webPartZoneID)
			{
				return 0;
			}
			if (webPartZoneID == null || webPartZoneID.Length >= 1)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x0601D9BF RID: 121279 RVA: 0x00A3412B File Offset: 0x00A3232B
		public override void Dispose()
		{
			base.Dispose();
			if (this.quickAddControl != null)
			{
				this.quickAddControl.Dispose();
			}
		}

		// Token: 0x0601D9C0 RID: 121280 RVA: 0x00A34148 File Offset: 0x00A32348
		protected override void OnInit(EventArgs e)
		{
			if (!base.DesignMode)
			{
				SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
				if (spwebPartManager == null)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("NoWebPartManagerForWebPartZone"));
				}
				spwebPartManager.Register(this);
				if (this.ID == null || this.ID.Length == 0)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("NoIDForWebPartZone"));
				}
				this._propertiesLocked = true;
			}
			base.OnInit(e);
		}

		// Token: 0x0601D9C1 RID: 121281 RVA: 0x00A341BD File Offset: 0x00A323BD
		protected override void RenderHeader(HtmlTextWriter output)
		{
			if (base.DesignMode)
			{
				base.RenderHeader(output);
				return;
			}
			if (this._showZoneLines)
			{
				if (this.CanUseLayout)
				{
					this.RenderLayoutHeader(output);
					return;
				}
				this.RenderZoneLinesHeader(output);
			}
		}

		// Token: 0x0601D9C2 RID: 121282 RVA: 0x00A341EE File Offset: 0x00A323EE
		protected override void RenderFooter(HtmlTextWriter output)
		{
			if (base.DesignMode)
			{
				base.RenderFooter(output);
				return;
			}
			if (this._showZoneLines)
			{
				if (this.CanUseLayout)
				{
					this.RenderLayoutFooter(output);
					return;
				}
				this.RenderZoneLinesFooter(output);
			}
		}

		// Token: 0x0601D9C3 RID: 121283 RVA: 0x00A34220 File Offset: 0x00A32420
		public override PartChromeType GetEffectiveChromeType(Part part)
		{
			if (part == null)
			{
				return PartChromeType.Default;
			}
			PartChromeType partChromeType = part.ChromeType;
			if (partChromeType == PartChromeType.Default)
			{
				partChromeType = ((this.PartChromeType == PartChromeType.Default) ? PartChromeType.TitleAndBorder : this.PartChromeType);
			}
			bool flag = false;
			SPWebPartManager spwebPartManager = this.SPWebPartManager;
			if (spwebPartManager != null)
			{
				flag = spwebPartManager.InDesignMode;
			}
			WebPart webPart = part as WebPart;
			if (((flag && this.ShowZoneLines) || this.InWikiEditMode) && spwebPartManager.GetPermissions(webPart) != Permissions.None && (partChromeType == PartChromeType.None || partChromeType == PartChromeType.BorderOnly || part.ChromeState == PartChromeState.Minimized || (webPart != null && webPart.Hidden)))
			{
				partChromeType = PartChromeType.TitleAndBorder;
			}
			return partChromeType;
		}

		// Token: 0x0601D9C4 RID: 121284 RVA: 0x00A342A4 File Offset: 0x00A324A4
		protected override void Render(HtmlTextWriter output)
		{
			if (base.DesignMode)
			{
				base.Render(output);
				return;
			}
			if (WikiEditPage.IsWikiEditMode(this.Page))
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.WebParts)
			{
				Control control = (Control)obj;
				WebPart webPart = control as WebPart;
				if (webPart != null)
				{
					arrayList.Add(control);
				}
			}
			this.webPartsInZone = arrayList.Count;
			bool flag = !this._showZoneLines && arrayList.Count == 0;
			if (flag)
			{
				this.HideTrTdIfNecessary();
				this.SPWebPartManager.RenderDefaultWebPartMenu(output);
				return;
			}
			arrayList.Sort(WebPartZone._webPartOrderComparer);
			this.RenderHeader(output);
			if (!flag && this.BackColor != Color.Empty)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(this.BackColor));
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-zone ms-fullWidth");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", false);
				output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", false);
				output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", false);
				output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
				output.RenderBeginTag(HtmlTextWriterTag.Table);
			}
			this.RenderWebParts(output, arrayList);
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.RenderEndTag();
			}
			else
			{
				output.RenderEndTag();
			}
			this.RenderFooter(output);
		}

		// Token: 0x17009849 RID: 38985
		// (get) Token: 0x0601D9C5 RID: 121285 RVA: 0x00A34424 File Offset: 0x00A32624
		private SPWebPartManager SPWebPartManager
		{
			get
			{
				return base.WebPartManager as SPWebPartManager;
			}
		}

		// Token: 0x1700984A RID: 38986
		// (get) Token: 0x0601D9C6 RID: 121286 RVA: 0x00A34434 File Offset: 0x00A32634
		private bool CurrentWebV4UI
		{
			get
			{
				if (this._web == null)
				{
					SPWebPartManager spwebPartManager = this.SPWebPartManager;
					if (spwebPartManager != null)
					{
						this._web = spwebPartManager.Web;
					}
				}
				return this._web != null && this._web.UIVersion >= 4;
			}
		}

		// Token: 0x1700984B RID: 38987
		// (get) Token: 0x0601D9C7 RID: 121287 RVA: 0x00A3447C File Offset: 0x00A3267C
		internal bool InWikiEditMode
		{
			get
			{
				return this.IsWikiWebPartZone && (WikiEditPage.IsWikiEditMode(this.Page) || (SPContext.Current != null && SPContext.Current.FormContext != null && SPContext.Current.FormContext.FormMode == SPControlMode.Edit));
			}
		}

		// Token: 0x0601D9C8 RID: 121288 RVA: 0x00A344CC File Offset: 0x00A326CC
		private void SetupLayoutVariables()
		{
			if (this.SPWebPartManager != null && HttpContext.Current != null)
			{
				if (this.AllowLayoutChange && !this.SPWebPartManager.ViewMode && (this.AllowPersonalization || !this.SPWebPartManager.PersonalizationMode) && (this.AllowCustomization || !this.SPWebPartManager.CustomizationMode))
				{
					this._showZoneLines = this.SPWebPartManager.InDesignMode;
					this._canUseLayout = !this.DownLevelRender;
					return;
				}
			}
			else
			{
				this._showZoneLines = false;
				this._canUseLayout = false;
			}
		}

		// Token: 0x1700984C RID: 38988
		// (get) Token: 0x0601D9C9 RID: 121289 RVA: 0x00A34556 File Offset: 0x00A32756
		// (set) Token: 0x0601D9CA RID: 121290 RVA: 0x00A34563 File Offset: 0x00A32763
		[Obsolete("Use LayoutOrientation instead.")]
		public Orientation Orientation
		{
			get
			{
				return WebPart.ConvertToWSSOrientation(this.LayoutOrientation);
			}
			set
			{
				this.ThrowIfLocked();
				this.ThrowIfOrientationContainerWidthMismatch(WebPart.ConvertToAspPartOrientation(value), this.containerWidth);
				this.LayoutOrientation = WebPart.ConvertToAspPartOrientation(value);
			}
		}

		// Token: 0x1700984D RID: 38989
		// (get) Token: 0x0601D9CC RID: 121292 RVA: 0x00A34597 File Offset: 0x00A32797
		// (set) Token: 0x0601D9CB RID: 121291 RVA: 0x00A34589 File Offset: 0x00A32789
		[Obsolete("Use PartChromeType instead.")]
		public FrameType FrameType
		{
			get
			{
				return WebPart.ConvertToWSSFrameType(base.PartChromeType);
			}
			set
			{
				base.PartChromeType = WebPart.ConvertToAspPartChromeType(value);
			}
		}

		// Token: 0x1700984E RID: 38990
		// (get) Token: 0x0601D9CE RID: 121294 RVA: 0x00A345AD File Offset: 0x00A327AD
		// (set) Token: 0x0601D9CD RID: 121293 RVA: 0x00A345A4 File Offset: 0x00A327A4
		[Obsolete("Use DisplayTitle instead.")]
		public string Title
		{
			get
			{
				return this.DisplayTitle;
			}
			set
			{
				this.HeaderText = value;
			}
		}

		// Token: 0x1700984F RID: 38991
		// (get) Token: 0x0601D9D0 RID: 121296 RVA: 0x00A345C1 File Offset: 0x00A327C1
		// (set) Token: 0x0601D9CF RID: 121295 RVA: 0x00A345B5 File Offset: 0x00A327B5
		[Obsolete("Use AllowLayoutChange instead.")]
		public bool LockLayout
		{
			get
			{
				return !this.AllowLayoutChange;
			}
			set
			{
				this.AllowLayoutChange = !value;
			}
		}

		// Token: 0x17009850 RID: 38992
		// (get) Token: 0x0601D9D1 RID: 121297 RVA: 0x00A345CC File Offset: 0x00A327CC
		[Obsolete("Use the WebPartAdder control instead.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public WebPartQuickAdd QuickAdd
		{
			get
			{
				this.EnsureChildControls();
				return this.quickAddControl;
			}
		}

		// Token: 0x17009851 RID: 38993
		// (get) Token: 0x0601D9D2 RID: 121298 RVA: 0x00A345DA File Offset: 0x00A327DA
		internal bool CanUseLayout
		{
			get
			{
				return this._canUseLayout;
			}
		}

		// Token: 0x17009852 RID: 38994
		// (get) Token: 0x0601D9D3 RID: 121299 RVA: 0x00A345E2 File Offset: 0x00A327E2
		internal bool DownLevelRender
		{
			get
			{
				if (this.SPWebPartManager != null)
				{
					return this.SPWebPartManager.DownLevelRender;
				}
				return SPWebPartManager.IsDownLevelRender(HttpContext.Current);
			}
		}

		// Token: 0x17009853 RID: 38995
		// (get) Token: 0x0601D9D4 RID: 121300 RVA: 0x00A34602 File Offset: 0x00A32802
		internal bool IE50UpRender
		{
			get
			{
				if (this.SPWebPartManager != null)
				{
					return this.SPWebPartManager.IE50UpRender;
				}
				return SPWebPartManager.IsIE50UpRender(HttpContext.Current);
			}
		}

		// Token: 0x0601D9D5 RID: 121301 RVA: 0x00A34622 File Offset: 0x00A32822
		internal bool ContainsWebPart(WebPart webPart)
		{
			return WebPartZone.CompareZoneIDs(this.ID, webPart.ZoneID) == 0;
		}

		// Token: 0x0601D9D6 RID: 121302 RVA: 0x00A34638 File Offset: 0x00A32838
		protected sealed override void AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl && ((LiteralControl)obj).Text.Trim().Length == 0)
			{
				return;
			}
			throw new WebPartPageUserException(WebPartPageResource.GetString("NoChildrenOfWebPartZoneAllowed"));
		}

		// Token: 0x0601D9D7 RID: 121303 RVA: 0x00A34669 File Offset: 0x00A32869
		private bool HideControlIfNecessary(Control c)
		{
			if (c != null && c.Controls.Count == 1)
			{
				c.Visible = false;
				return true;
			}
			return false;
		}

		// Token: 0x0601D9D8 RID: 121304 RVA: 0x00A34686 File Offset: 0x00A32886
		private void HideTrTdIfNecessary()
		{
			if (this.HideControlIfNecessary(this.Parent as HtmlTableCell))
			{
				this.HideControlIfNecessary(this.Parent.Parent as HtmlTableRow);
			}
		}

		// Token: 0x0601D9D9 RID: 121305 RVA: 0x00A346B4 File Offset: 0x00A328B4
		private void RenderLayoutHeader(HtmlTextWriter output)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPZoneLabel", false);
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-zone-title ms-noWrap", false);
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				output.Write(SPHttpUtility.HtmlEncode(this.DisplayTitle));
				output.RenderEndTag();
				output.RenderEndTag();
			}
			else
			{
				output.AddStyleAttribute("width", "100%");
				output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, ((int)this.BorderWidth.Value).ToString(CultureInfo.InvariantCulture), false);
				output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", false);
				output.AddAttribute(HtmlTextWriterAttribute.Border, "0", false);
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPZoneLabel", false);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPZoneTitle", false);
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				output.Write(SPHttpUtility.HtmlEncode(this.DisplayTitle));
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.AddStyleAttribute("height", "100%");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
			}
			if (this.BackColor != Color.Empty)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(this.BackColor));
			}
			output.AddAttribute("ondragenter", "MSOLayout_MoveWebPartDragZoneEnter(this, event);", false);
			output.AddAttribute("ondragover", "MSOLayout_MoveWebPartStopEventBubble(event);", false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ms-SPZone ");
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				stringBuilder.Append("ms-webpart-zone ms-fullWidth ");
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString(), false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOZone", false);
			output.AddAttribute("zoneID", SPHttpUtility.HtmlEncode(this.ID), false);
			output.AddAttribute("zoneTitle", SPHttpUtility.HtmlEncode(this.DisplayTitle), false);
			output.AddAttribute("orientation", this.LayoutOrientation.ToString(), false);
			output.AddAttribute("onclick", "WzClick(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ID) + "')");
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.AddStyleAttribute("height", "100%");
			}
			if (this.CurrentWebV4UI)
			{
				output.AddAttribute("cellspacing", "10px", false);
			}
		}

		// Token: 0x0601D9DA RID: 121306 RVA: 0x00A3490C File Offset: 0x00A32B0C
		private void RenderZoneLinesHeader(HtmlTextWriter output)
		{
			output.Write("<div width='100%'><div align=\"center\"> <nobr class=\"ms-SPZoneLabel\">");
			output.Write(SPHttpUtility.HtmlEncode(this.DisplayTitle));
			output.Write("</nobr></div><div class='ms-SPZone'");
			Style style = new Style();
			if (this.IE50UpRender)
			{
				style.Width = Unit.Percentage(100.0);
			}
			if (this.BackColor != Color.Empty)
			{
				style.BackColor = this.BackColor;
			}
			output.AddAttribute("onclick", "WzClick(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ID) + "')");
			style.AddAttributesToRender(output);
			output.Write(">");
		}

		// Token: 0x17009854 RID: 38996
		// (get) Token: 0x0601D9DB RID: 121307 RVA: 0x00A349B7 File Offset: 0x00A32BB7
		internal bool IsVerticalZone
		{
			get
			{
				return this.LayoutOrientation == global::System.Web.UI.WebControls.Orientation.Vertical;
			}
		}

		// Token: 0x0601D9DC RID: 121308 RVA: 0x00A349C4 File Offset: 0x00A32BC4
		protected override WebPartChrome CreateWebPartChrome()
		{
			SPWeb spweb = null;
			if (this.Context != null)
			{
				spweb = this.SPWebPartManager.Web;
			}
			if (this._spChrome == null)
			{
				return new SPChrome(this, this.SPWebPartManager, spweb, false);
			}
			return this._spChrome;
		}

		// Token: 0x0601D9DD RID: 121309 RVA: 0x00A34A04 File Offset: 0x00A32C04
		private void RenderLayoutFooter(HtmlTextWriter output)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}

		// Token: 0x0601D9DE RID: 121310 RVA: 0x00A34A1F File Offset: 0x00A32C1F
		private void RenderZoneLinesFooter(HtmlTextWriter output)
		{
			output.Write("</div></div>");
		}

		// Token: 0x0601D9DF RID: 121311 RVA: 0x00A34A2C File Offset: 0x00A32C2C
		private void RenderBeginTr(HtmlTextWriter output)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
		}

		// Token: 0x0601D9E0 RID: 121312 RVA: 0x00A34A36 File Offset: 0x00A32C36
		private void RenderEndTr(HtmlTextWriter output)
		{
			output.RenderEndTag();
		}

		// Token: 0x0601D9E1 RID: 121313 RVA: 0x00A34A40 File Offset: 0x00A32C40
		private void RenderWebParts(HtmlTextWriter output, ArrayList webParts)
		{
			using (new SPMonitoredScope(SPResource.GetString("SPRenderWebPartZoneName", new object[] { this.ID })))
			{
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					this.RenderBeginTr(output);
				}
				if (this._showZoneLines)
				{
					this.RenderAddWebPartZoneCell(output);
					if (this.IsVerticalZone && (webParts.Count > 0 || this._showZoneLines) && !SPUtility.IsCompatibilityLevel15Up)
					{
						this.RenderEndTr(output);
						this.RenderBeginTr(output);
					}
				}
				for (int i = 0; i < webParts.Count; i++)
				{
					WebPart webPart = webParts[i] as WebPart;
					bool flag = i < webParts.Count - 1;
					bool flag2 = this.IsVerticalZone && (flag || this._showZoneLines);
					using (new SPMonitoredScope(SPResource.GetString("SPRenderWebPartName", new object[] { webPart.Title })))
					{
						this.RenderZoneCell(output, flag, webPart);
					}
					if (flag2 && !SPUtility.IsCompatibilityLevel15Up)
					{
						this.RenderEndTr(output);
						this.RenderBeginTr(output);
					}
				}
				if (this._showZoneLines || !this.IsVerticalZone)
				{
					this.RenderEmptyZoneCell(output);
				}
				if (!SPUtility.IsCompatibilityLevel15Up)
				{
					this.RenderEndTr(output);
				}
			}
		}

		// Token: 0x0601D9E2 RID: 121314 RVA: 0x00A34BC0 File Offset: 0x00A32DC0
		private void RenderBeginTd(HtmlTextWriter output)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Td);
		}

		// Token: 0x0601D9E3 RID: 121315 RVA: 0x00A34BCA File Offset: 0x00A32DCA
		private void RenderEndTd(HtmlTextWriter output)
		{
			output.RenderEndTag();
		}

		// Token: 0x0601D9E4 RID: 121316 RVA: 0x00A34BD4 File Offset: 0x00A32DD4
		private void RenderEmptyZoneCell(HtmlTextWriter output)
		{
			if (!this.DownLevelRender)
			{
				if (base.WebPartManager is SPWebPartManager && ((SPWebPartManager)base.WebPartManager).ShowLayoutCanvas)
				{
					output.AddAttribute("orientation", this.LayoutOrientation.ToString(), false);
					output.AddAttribute("ondragenter", "MSOLayout_MoveWebPartDragEnter(this);", false);
					output.AddAttribute("ondragover", "MSOLayout_MoveWebPartDragOver(event, this, 'False');", false);
					output.AddAttribute(HtmlTextWriterAttribute.Align, "center", false);
					output.AddAttribute("valign", "middle", false);
					output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOZone_EmptyZoneCell", false);
					output.AddAttribute("data-iszonecell", "true", false);
					if (this.IsVerticalZone)
					{
						output.AddStyleAttribute("height", "10px");
					}
					else
					{
						output.AddStyleAttribute("width", "10px");
					}
				}
				output.AddStyleAttribute("padding", "0");
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					output.RenderBeginTag(HtmlTextWriterTag.Div);
				}
				else
				{
					this.RenderBeginTd(output);
				}
				output.Write("&#160;");
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-spzonecaption", false);
				output.AddAttribute("name", "MSOZoneCell_emptyZoneText");
				output.AddAttribute("webPartsInZone", this.webPartsInZone.ToString(), false);
				if (this.webPartsInZone != 0)
				{
					output.AddStyleAttribute("display", "none");
				}
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				output.Write("&#160;");
				output.Write("<br>");
				output.RenderEndTag();
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					output.RenderEndTag();
					return;
				}
				this.RenderEndTd(output);
			}
		}

		// Token: 0x0601D9E5 RID: 121317 RVA: 0x00A34D70 File Offset: 0x00A32F70
		private void RenderAddWebPartZoneCell(HtmlTextWriter output)
		{
			Unit unit = ((!this.IsVerticalZone) ? Unit.Pixel(175) : (SPUtility.IsCompatibilityLevel15Up ? Unit.Empty : Unit.Percentage(100.0)));
			if (base.WebPartManager is SPWebPartManager && ((SPWebPartManager)base.WebPartManager).ShowLayoutCanvas)
			{
				output.AddAttribute("orientation", this.LayoutOrientation.ToString(), false);
				output.AddAttribute("ondragenter", "MSOLayout_MoveWebPartDragEnter(this);", false);
				output.AddAttribute("ondragover", "MSOLayout_MoveWebPartDragOver(event, this, 'False');", false);
				output.AddStyleAttribute("vertical-align", "top");
				output.AddStyleAttribute("width", unit.ToString());
				output.AddStyleAttribute("min-width", unit.ToString());
			}
			if (this.SPWebPartManager.Web.UIVersion > 3 && this._showZoneLines)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.Padding, "8px");
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					if (!this.IsVerticalZone)
					{
						output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-cell-horizontal");
					}
					output.RenderBeginTag(HtmlTextWriterTag.Div);
				}
				else
				{
					this.RenderBeginTd(output);
				}
				if (!(this.Page is WikiEditPage) && (!this.SPWebPartManager.PersonalizationMode || this.SPWebPartManager.Web.DoesUserHavePermissions(SPBasePermissions.AddDelPrivateWebParts)))
				{
					output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPButton ms-WPAddButton");
					output.AddAttribute(HtmlTextWriterAttribute.Onclick, "CoreInvoke('ShowWebPartAdder', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ID) + "');return false;");
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:");
					output.AddAttribute(HtmlTextWriterAttribute.Onclick, "CoreInvoke('ShowWebPartAdder', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ID) + "');return false;");
					output.RenderBeginTag(HtmlTextWriterTag.A);
					output.RenderBeginTag(HtmlTextWriterTag.Span);
					output.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("WebPartQuickAdd_AddANewWebPart")));
					output.RenderEndTag();
					output.RenderEndTag();
					output.RenderEndTag();
				}
			}
			else
			{
				this.RenderBeginTd(output);
				if (this.quickAddControl.Visible)
				{
					this.quickAddControl.Width = unit;
					this.quickAddControl.Height = Unit.Pixel(this.IsVerticalZone ? 20 : 42);
					this.quickAddControl.RenderControl(output);
				}
				else
				{
					output.Write("&#160;");
				}
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.RenderEndTag();
				return;
			}
			this.RenderEndTd(output);
		}

		// Token: 0x17009855 RID: 38997
		// (get) Token: 0x0601D9E6 RID: 121318 RVA: 0x00A34FF3 File Offset: 0x00A331F3
		private Dictionary<string, SPChunkedStringBuffer> WebPartRenderBuffer
		{
			get
			{
				if (this.m_webpartRenderBuffer == null)
				{
					this.m_webpartRenderBuffer = new Dictionary<string, SPChunkedStringBuffer>();
				}
				return this.m_webpartRenderBuffer;
			}
		}

		// Token: 0x17009856 RID: 38998
		// (get) Token: 0x0601D9E7 RID: 121319 RVA: 0x00A3500E File Offset: 0x00A3320E
		private bool IsWikiWebPartZone
		{
			get
			{
				return this.SPWebPartManager != null && this.SPWebPartManager.IsWikiWebpartZone(this);
			}
		}

		// Token: 0x0601D9E8 RID: 121320 RVA: 0x00A35028 File Offset: 0x00A33228
		private void DetermineWebpartSelection(HtmlTextWriter output, WebPart part)
		{
			if (part == null || !this.CurrentWebV4UI)
			{
				return;
			}
			bool flag = false;
			SPWebPartManager spwebPartManager = this.SPWebPartManager;
			bool flag2;
			bool flag3;
			if (spwebPartManager != null && spwebPartManager.toolPane != null)
			{
				flag = spwebPartManager.toolPane.SelectedAspWebPart == part;
				flag2 = flag;
				flag3 = flag;
			}
			else
			{
				bool flag4 = spwebPartManager != null && spwebPartManager.InDesignMode;
				flag2 = (flag3 = this.InWikiEditMode || flag4);
				if (!flag3 && !part.Hidden && spwebPartManager != null && spwebPartManager.WebPartContextualInfos.ContainsKey(part) && spwebPartManager.WebPartContextualInfos[part].WebPartContextualInfo != null)
				{
					flag2 = true;
					if (!spwebPartManager.WebPartContextualInfos[part].InitiallyVisible)
					{
						flag3 = true;
					}
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (flag3)
			{
				stringBuilder.Append("s4-wpcell ");
			}
			else
			{
				stringBuilder.Append("s4-wpcell-plain ");
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				stringBuilder.Append("ms-webpartzone-cell ");
				if (this.IsVerticalZone)
				{
					if (!SPKillSwitch.IsActivated(new Guid("8ce496b6-5184-42c5-a8a7-95c3c182cecc"), "10/5/2016", "SPPPLAT_WebPartZoneVertical"))
					{
						stringBuilder.Append("ms-webpart-cell-vertical-inline-table ");
					}
					stringBuilder.Append("ms-webpart-cell-vertical ms-fullWidth ");
				}
				else
				{
					stringBuilder.Append("ms-webpart-cell-horizontal ");
				}
			}
			output.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString(), false);
			if (flag2)
			{
				output.AddAttribute("onkeyup", "WpKeyUp(event)", false);
				output.AddAttribute("onmouseup", "WpClick(event)", false);
			}
			if (flag)
			{
				output.AddAttribute("WPToolPaneOpen", "true", false);
			}
		}

		// Token: 0x0601D9E9 RID: 121321 RVA: 0x00A351A4 File Offset: 0x00A333A4
		internal void RenderZoneCell(HtmlTextWriter output, bool bMoreParts, WebPart part)
		{
			bool flag = this.CanUseLayout && this.ShowZoneLines;
			output.AddAttribute(HtmlTextWriterAttribute.Id, this.GetWebPartZoneCellID(part), false);
			if (flag)
			{
				output.AddAttribute("orientation", this.LayoutOrientation.ToString(), false);
				output.AddAttribute(HtmlTextWriterAttribute.Name, "MSOZoneCell", false);
				output.AddAttribute("relatedwebpart", SPWebPartManager.GetDomObjectID(part), false);
				output.AddAttribute("data-iszonecell", "true", false);
				if (!part.AllowZoneChange)
				{
					output.AddAttribute("allowZoneChange", "0", false);
				}
				output.AddAttribute("ondragenter", "MSOLayout_MoveWebPartDragEnter(this);", false);
				output.AddAttribute("ondragend", "MSOLayout_MoveWebPart(this, MSOLayout_oDropLocation);", false);
				output.AddAttribute("ondragover", "MSOLayout_MoveWebPartDragOver(event, this, 'True');", false);
			}
			if (flag || this.Page is WikiEditPage)
			{
				XsltListViewWebPart xsltListViewWebPart = part as XsltListViewWebPart;
				if (xsltListViewWebPart != null)
				{
					Guid guid = new Guid(xsltListViewWebPart.ListName);
					Guid webId = xsltListViewWebPart.WebId;
					output.AddAttribute(SPWebPartManager.GetDomObjectID(part) + "_RelatedListId", guid.ToString("B"), false);
					if (webId != Guid.Empty)
					{
						output.AddAttribute(SPWebPartManager.GetDomObjectID(part) + "_RelatedWebId", webId.ToString("B"), false);
					}
					output.AddAttribute(SPWebPartManager.GetDomObjectID(part) + "_WebPartStorageKey", WSSProps.GetStorageKeyAsString(part, (this.SPWebPartManager == null) ? null : this.SPWebPartManager.AttachedProperties), false);
				}
			}
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				output.AddAttribute("valign", "top", false);
			}
			this.DetermineWebpartSelection(output, part);
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Div);
			}
			else
			{
				this.RenderBeginTd(output);
			}
			if (this.IsWikiWebPartZone)
			{
				bool flag2 = false;
				if (!this.WebPartRenderBuffer.ContainsKey(part.ID))
				{
					SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
					using (SPTextWriter sptextWriter = new SPTextWriter(spchunkedStringBuffer, CultureInfo.InvariantCulture))
					{
						HtmlTextWriter htmlTextWriter = SPUtility.CreateHtmlTextWriter(this.Context, sptextWriter);
						this._spChrome.RenderWebPart(htmlTextWriter, part);
						htmlTextWriter.Flush();
						htmlTextWriter.Close();
					}
					this.WebPartRenderBuffer[part.ID] = spchunkedStringBuffer;
					flag2 = true;
				}
				if (flag2 || (part.Page is WikiEditPage && SPControlMode.Edit == SPContext.Current.FormContext.FormMode))
				{
					this.WebPartRenderBuffer[part.ID].WriteTo(output);
				}
			}
			else
			{
				this._spChrome.RenderWebPart(output, part);
			}
			if (this.IsVerticalZone && bMoreParts && !flag)
			{
				output.Write("<div class=\"ms-PartSpacingVertical\"></div>");
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.RenderEndTag();
			}
			else
			{
				this.RenderEndTd(output);
			}
			if (!this.IsVerticalZone && bMoreParts && !flag && !SPUtility.IsCompatibilityLevel15Up)
			{
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.Write("<div class=\"ms-PartSpacingHorizontal\"></div>");
				output.RenderEndTag();
			}
		}

		// Token: 0x0601D9EA RID: 121322 RVA: 0x00A354A0 File Offset: 0x00A336A0
		private static bool IsLTR(WebPart part)
		{
			if (part.Direction == ContentDirection.NotSet)
			{
				return !Utility.IsBidiLocale((uint)CultureInfo.CurrentUICulture.LCID);
			}
			return part.Direction == ContentDirection.LeftToRight;
		}

		// Token: 0x0601D9EB RID: 121323 RVA: 0x00A354C8 File Offset: 0x00A336C8
		protected override void OnPreRender(EventArgs e)
		{
			for (int i = this.Controls.Count - 1; i >= 0; i--)
			{
				Control control = this.Controls[i];
				if (control is PlaceHolder)
				{
					this.Controls.RemoveAt(i);
				}
			}
			this._spChrome = this.CreateWebPartChrome() as SPChrome;
			this.SetupLayoutVariables();
			this.EnsureChildControls();
			if (this.SPWebPartManager.Web.UIVersion >= 4 && SPRibbon.GetCurrent(this.Page) != null)
			{
				this.quickAddControl.Visible = false;
			}
			else
			{
				this.quickAddControl.Visible = this._showZoneLines;
			}
			base.OnPreRender(e);
		}

		// Token: 0x0601D9EC RID: 121324 RVA: 0x00A35571 File Offset: 0x00A33771
		protected override void OnCreateVerbs(WebPartVerbsEventArgs e)
		{
		}

		// Token: 0x0601D9ED RID: 121325 RVA: 0x00A35573 File Offset: 0x00A33773
		protected override void CreateChildControls()
		{
			this.quickAddControl = new WebPartQuickAdd();
			this.quickAddControl.Visible = false;
			this.Controls.Add(this.quickAddControl);
			base.CreateChildControls();
		}

		// Token: 0x0601D9EE RID: 121326 RVA: 0x00A355A3 File Offset: 0x00A337A3
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnLoad(e);
		}

		// Token: 0x0601D9EF RID: 121327 RVA: 0x00A355B2 File Offset: 0x00A337B2
		internal string GetWebPartZoneCellID(WebPart part)
		{
			return "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(part);
		}

		// Token: 0x04018C59 RID: 101465
		internal const string ZoneCellIDQualifier = "MSOZoneCell_";

		// Token: 0x04018C5A RID: 101466
		internal const int MaximumZoneIDLength = 64;

		// Token: 0x04018C5B RID: 101467
		private int webPartsInZone;

		// Token: 0x04018C5C RID: 101468
		private string containerWidth;

		// Token: 0x04018C5D RID: 101469
		private string _headerText = string.Empty;

		// Token: 0x04018C5E RID: 101470
		private string _displayTitle;

		// Token: 0x04018C5F RID: 101471
		private bool allowPersonalization = true;

		// Token: 0x04018C60 RID: 101472
		private bool allowCustomization = true;

		// Token: 0x04018C61 RID: 101473
		private bool _propertiesLocked;

		// Token: 0x04018C62 RID: 101474
		private bool _showZoneLines;

		// Token: 0x04018C63 RID: 101475
		private static IComparer _webPartOrderComparer = new SPWebPartManager.WebPartOrderComparer();

		// Token: 0x04018C64 RID: 101476
		private WebPartQuickAdd quickAddControl;

		// Token: 0x04018C65 RID: 101477
		private SPChrome _spChrome;

		// Token: 0x04018C66 RID: 101478
		private bool _canUseLayout;

		// Token: 0x04018C67 RID: 101479
		private SPWeb _web;

		// Token: 0x04018C68 RID: 101480
		private Dictionary<string, SPChunkedStringBuffer> m_webpartRenderBuffer;
	}
}
