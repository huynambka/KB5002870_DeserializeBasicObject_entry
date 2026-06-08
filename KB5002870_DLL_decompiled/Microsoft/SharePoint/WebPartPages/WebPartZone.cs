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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(WebPartZoneDesigner))]
public sealed class WebPartZone : System.Web.UI.WebControls.WebParts.WebPartZone, INamingContainer
{
	internal const string ZoneCellIDQualifier = "MSOZoneCell_";

	internal const int MaximumZoneIDLength = 64;

	private int webPartsInZone;

	private string containerWidth;

	private string _headerText = string.Empty;

	private string _displayTitle;

	private bool allowPersonalization = true;

	private bool allowCustomization = true;

	private bool _propertiesLocked;

	private bool _showZoneLines;

	private static IComparer _webPartOrderComparer = new SPWebPartManager.WebPartOrderComparer();

	private WebPartQuickAdd quickAddControl;

	private SPChrome _spChrome;

	private bool _canUseLayout;

	private SPWeb _web;

	private Dictionary<string, SPChunkedStringBuffer> m_webpartRenderBuffer;

	public bool AllowPersonalization
	{
		get
		{
			return allowPersonalization;
		}
		set
		{
			ThrowIfLocked();
			allowPersonalization = value;
		}
	}

	public bool AllowCustomization
	{
		get
		{
			return allowCustomization;
		}
		set
		{
			ThrowIfLocked();
			allowCustomization = value;
		}
	}

	public override string HeaderText
	{
		get
		{
			return Utility.GetMemberString(_headerText);
		}
		set
		{
			ThrowIfLocked();
			_headerText = value;
			_displayTitle = null;
		}
	}

	public override string DisplayTitle
	{
		get
		{
			if (_displayTitle == null)
			{
				_displayTitle = HeaderText;
				if (_displayTitle == null || _displayTitle.Length == 0)
				{
					_displayTitle = "loc:ZONE";
					if (base.WebPartManager != null)
					{
						_displayTitle += (base.WebPartManager.Zones.IndexOf(this) + 1).ToString(CultureInfo.InvariantCulture);
					}
				}
				if (_displayTitle.ToLower(CultureInfo.InvariantCulture).StartsWith("loc:"))
				{
					_displayTitle = _displayTitle.Remove(0, 4);
					string text = WebPartPageResource.GetString(_displayTitle.ToUpper(CultureInfo.InvariantCulture));
					if (text != null)
					{
						_displayTitle = text;
					}
				}
			}
			return _displayTitle;
		}
	}

	public string ContainerWidth
	{
		get
		{
			return Utility.GetMemberString(containerWidth);
		}
		set
		{
			ThrowIfLocked();
			ThrowIfOrientationContainerWidthMismatch(LayoutOrientation, value);
			Utility.SetMemberString(ref containerWidth, value);
		}
	}

	public override bool AllowLayoutChange
	{
		get
		{
			return base.AllowLayoutChange;
		}
		set
		{
			ThrowIfLocked();
			base.AllowLayoutChange = value;
		}
	}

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

	internal bool ShowZoneLines => _showZoneLines;

	private SPWebPartManager SPWebPartManager => base.WebPartManager as SPWebPartManager;

	private bool CurrentWebV4UI
	{
		get
		{
			if (_web == null)
			{
				SPWebPartManager sPWebPartManager = SPWebPartManager;
				if (sPWebPartManager != null)
				{
					_web = sPWebPartManager.Web;
				}
			}
			if (_web != null)
			{
				return _web.UIVersion >= 4;
			}
			return false;
		}
	}

	internal bool InWikiEditMode
	{
		get
		{
			if (IsWikiWebPartZone)
			{
				if (!WikiEditPage.IsWikiEditMode(Page))
				{
					if (SPContext.Current != null && SPContext.Current.FormContext != null)
					{
						return SPContext.Current.FormContext.FormMode == SPControlMode.Edit;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	[Obsolete("Use LayoutOrientation instead.")]
	public Orientation Orientation
	{
		get
		{
			return WebPart.ConvertToWSSOrientation(LayoutOrientation);
		}
		set
		{
			ThrowIfLocked();
			ThrowIfOrientationContainerWidthMismatch(WebPart.ConvertToAspPartOrientation(value), containerWidth);
			LayoutOrientation = WebPart.ConvertToAspPartOrientation(value);
		}
	}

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

	[Obsolete("Use DisplayTitle instead.")]
	public string Title
	{
		get
		{
			return DisplayTitle;
		}
		set
		{
			HeaderText = value;
		}
	}

	[Obsolete("Use AllowLayoutChange instead.")]
	public bool LockLayout
	{
		get
		{
			return !AllowLayoutChange;
		}
		set
		{
			AllowLayoutChange = !value;
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[Obsolete("Use the WebPartAdder control instead.")]
	public WebPartQuickAdd QuickAdd
	{
		get
		{
			EnsureChildControls();
			return quickAddControl;
		}
	}

	internal bool CanUseLayout => _canUseLayout;

	internal bool DownLevelRender
	{
		get
		{
			if (SPWebPartManager != null)
			{
				return SPWebPartManager.DownLevelRender;
			}
			return SPWebPartManager.IsDownLevelRender(HttpContext.Current);
		}
	}

	internal bool IE50UpRender
	{
		get
		{
			if (SPWebPartManager != null)
			{
				return SPWebPartManager.IE50UpRender;
			}
			return SPWebPartManager.IsIE50UpRender(HttpContext.Current);
		}
	}

	internal bool IsVerticalZone => LayoutOrientation == System.Web.UI.WebControls.Orientation.Vertical;

	private Dictionary<string, SPChunkedStringBuffer> WebPartRenderBuffer
	{
		get
		{
			if (m_webpartRenderBuffer == null)
			{
				m_webpartRenderBuffer = new Dictionary<string, SPChunkedStringBuffer>();
			}
			return m_webpartRenderBuffer;
		}
	}

	private bool IsWikiWebPartZone
	{
		get
		{
			if (SPWebPartManager != null)
			{
				return SPWebPartManager.IsWikiWebpartZone(this);
			}
			return false;
		}
	}

	private void ThrowIfLocked()
	{
		if (_propertiesLocked)
		{
			throw new ArgumentException(WebPartPageResource.GetString("PropertiesLocked"));
		}
	}

	private void ThrowIfOrientationContainerWidthMismatch(System.Web.UI.WebControls.Orientation o, string cw)
	{
		if (o == System.Web.UI.WebControls.Orientation.Horizontal && containerWidth != null)
		{
			throw new ArgumentException(WebPartPageResource.GetStringTemp("OrientationContainerWidthMismatch", SPHttpUtility.HtmlEncode(ID)));
		}
	}

	protected override ControlCollection CreateControlCollection()
	{
		return new ControlCollection(this);
	}

	internal static int CompareZoneIDs(string zoneID, string webPartZoneID)
	{
		if (zoneID == null || webPartZoneID == null)
		{
			if (!(zoneID == webPartZoneID))
			{
				if (webPartZoneID == null || webPartZoneID.Length >= 1)
				{
					return -1;
				}
				return 0;
			}
			return 0;
		}
		return string.Compare(zoneID, 0, webPartZoneID, 0, 64, ignoreCase: true);
	}

	public override void Dispose()
	{
		base.Dispose();
		if (quickAddControl != null)
		{
			quickAddControl.Dispose();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		SPWebPartManager sPWebPartManager = null;
		if (!base.DesignMode)
		{
			if (!(WebPartManager.GetCurrentWebPartManager(Page) is SPWebPartManager sPWebPartManager2))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("NoWebPartManagerForWebPartZone"));
			}
			sPWebPartManager2.Register(this);
			if (ID == null || ID.Length == 0)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("NoIDForWebPartZone"));
			}
			_propertiesLocked = true;
		}
		base.OnInit(e);
	}

	protected override void RenderHeader(HtmlTextWriter output)
	{
		if (base.DesignMode)
		{
			base.RenderHeader(output);
		}
		else if (_showZoneLines)
		{
			if (CanUseLayout)
			{
				RenderLayoutHeader(output);
			}
			else
			{
				RenderZoneLinesHeader(output);
			}
		}
	}

	protected override void RenderFooter(HtmlTextWriter output)
	{
		if (base.DesignMode)
		{
			base.RenderFooter(output);
		}
		else if (_showZoneLines)
		{
			if (CanUseLayout)
			{
				RenderLayoutFooter(output);
			}
			else
			{
				RenderZoneLinesFooter(output);
			}
		}
	}

	public override PartChromeType GetEffectiveChromeType(Part part)
	{
		if (part == null)
		{
			return PartChromeType.Default;
		}
		PartChromeType partChromeType = part.ChromeType;
		if (partChromeType == PartChromeType.Default)
		{
			partChromeType = ((PartChromeType == PartChromeType.Default) ? PartChromeType.TitleAndBorder : PartChromeType);
		}
		bool flag = false;
		SPWebPartManager sPWebPartManager = SPWebPartManager;
		if (sPWebPartManager != null)
		{
			flag = sPWebPartManager.InDesignMode;
		}
		System.Web.UI.WebControls.WebParts.WebPart webPart = part as System.Web.UI.WebControls.WebParts.WebPart;
		if (((flag && ShowZoneLines) || InWikiEditMode) && sPWebPartManager.GetPermissions(webPart) != Permissions.None && (partChromeType == PartChromeType.None || partChromeType == PartChromeType.BorderOnly || part.ChromeState == PartChromeState.Minimized || (webPart != null && webPart.Hidden)))
		{
			partChromeType = PartChromeType.TitleAndBorder;
		}
		return partChromeType;
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (base.DesignMode)
		{
			base.Render(output);
		}
		else
		{
			if (WikiEditPage.IsWikiEditMode(Page))
			{
				return;
			}
			ArrayList arrayList = new ArrayList();
			foreach (Control webPart2 in base.WebParts)
			{
				if (webPart2 is System.Web.UI.WebControls.WebParts.WebPart)
				{
					arrayList.Add(webPart2);
				}
			}
			webPartsInZone = arrayList.Count;
			bool flag = !_showZoneLines && arrayList.Count == 0;
			if (flag)
			{
				HideTrTdIfNecessary();
				SPWebPartManager.RenderDefaultWebPartMenu(output);
				return;
			}
			arrayList.Sort(_webPartOrderComparer);
			RenderHeader(output);
			if (!flag && BackColor != Color.Empty)
			{
				output.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(BackColor));
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-zone ms-fullWidth");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
			}
			else
			{
				output.AddAttribute(HtmlTextWriterAttribute.Width, "100%", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", fEncode: false);
				output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
				output.RenderBeginTag(HtmlTextWriterTag.Table);
			}
			RenderWebParts(output, arrayList);
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				output.RenderEndTag();
			}
			else
			{
				output.RenderEndTag();
			}
			RenderFooter(output);
		}
	}

	private void SetupLayoutVariables()
	{
		if (SPWebPartManager != null && HttpContext.Current != null)
		{
			if (AllowLayoutChange && !SPWebPartManager.ViewMode && (AllowPersonalization || !SPWebPartManager.PersonalizationMode) && (AllowCustomization || !SPWebPartManager.CustomizationMode))
			{
				_showZoneLines = SPWebPartManager.InDesignMode;
				_canUseLayout = !DownLevelRender;
			}
		}
		else
		{
			_showZoneLines = false;
			_canUseLayout = false;
		}
	}

	internal bool ContainsWebPart(WebPart webPart)
	{
		return CompareZoneIDs(ID, webPart.ZoneID) == 0;
	}

	protected sealed override void AddParsedSubObject(object obj)
	{
		if (obj is LiteralControl && ((LiteralControl)obj).Text.Trim().Length == 0)
		{
			return;
		}
		throw new WebPartPageUserException(WebPartPageResource.GetString("NoChildrenOfWebPartZoneAllowed"));
	}

	private bool HideControlIfNecessary(Control c)
	{
		if (c != null && c.Controls.Count == 1)
		{
			c.Visible = false;
			return true;
		}
		return false;
	}

	private void HideTrTdIfNecessary()
	{
		if (HideControlIfNecessary(Parent as HtmlTableCell))
		{
			HideControlIfNecessary(Parent.Parent as HtmlTableRow);
		}
	}

	private void RenderLayoutHeader(HtmlTextWriter output)
	{
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPZoneLabel", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Div);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-zone-title ms-noWrap", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.Write(SPHttpUtility.HtmlEncode(DisplayTitle));
			output.RenderEndTag();
			output.RenderEndTag();
		}
		else
		{
			output.AddStyleAttribute("width", "100%");
			output.AddAttribute(HtmlTextWriterAttribute.Cellpadding, ((int)BorderWidth.Value).ToString(CultureInfo.InvariantCulture), fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0", fEncode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Border, "0", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPZoneLabel", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPZoneTitle", fEncode: false);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.Write(SPHttpUtility.HtmlEncode(DisplayTitle));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddStyleAttribute("height", "100%");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
		}
		if (BackColor != Color.Empty)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, ColorTranslator.ToHtml(BackColor));
		}
		output.AddAttribute("ondragenter", "MSOLayout_MoveWebPartDragZoneEnter(this, event);", fEndode: false);
		output.AddAttribute("ondragover", "MSOLayout_MoveWebPartStopEventBubble(event);", fEndode: false);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ms-SPZone ");
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			stringBuilder.Append("ms-webpart-zone ms-fullWidth ");
		}
		output.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString(), fEncode: false);
		output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOZone", fEncode: false);
		output.AddAttribute("zoneID", SPHttpUtility.HtmlEncode(ID), fEndode: false);
		output.AddAttribute("zoneTitle", SPHttpUtility.HtmlEncode(DisplayTitle), fEndode: false);
		output.AddAttribute("orientation", LayoutOrientation.ToString(), fEndode: false);
		output.AddAttribute("onclick", "WzClick(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ID) + "')");
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.AddStyleAttribute("height", "100%");
		}
		if (CurrentWebV4UI)
		{
			output.AddAttribute("cellspacing", "10px", fEndode: false);
		}
	}

	private void RenderZoneLinesHeader(HtmlTextWriter output)
	{
		output.Write("<div width='100%'><div align=\"center\"> <nobr class=\"ms-SPZoneLabel\">");
		output.Write(SPHttpUtility.HtmlEncode(DisplayTitle));
		output.Write("</nobr></div><div class='ms-SPZone'");
		Style style = new Style();
		if (IE50UpRender)
		{
			style.Width = Unit.Percentage(100.0);
		}
		if (BackColor != Color.Empty)
		{
			style.BackColor = BackColor;
		}
		output.AddAttribute("onclick", "WzClick(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ID) + "')");
		style.AddAttributesToRender(output);
		output.Write(">");
	}

	protected override WebPartChrome CreateWebPartChrome()
	{
		SPWeb web = null;
		if (Context != null)
		{
			web = SPWebPartManager.Web;
		}
		if (_spChrome == null)
		{
			return new SPChrome(this, SPWebPartManager, web, designTimeHtml: false);
		}
		return _spChrome;
	}

	private void RenderLayoutFooter(HtmlTextWriter output)
	{
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}
	}

	private void RenderZoneLinesFooter(HtmlTextWriter output)
	{
		output.Write("</div></div>");
	}

	private void RenderBeginTr(HtmlTextWriter output)
	{
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
	}

	private void RenderEndTr(HtmlTextWriter output)
	{
		output.RenderEndTag();
	}

	private void RenderWebParts(HtmlTextWriter output, ArrayList webParts)
	{
		using (new SPMonitoredScope(SPResource.GetString("SPRenderWebPartZoneName", ID)))
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				RenderBeginTr(output);
			}
			if (_showZoneLines)
			{
				RenderAddWebPartZoneCell(output);
				if (IsVerticalZone && (webParts.Count > 0 || _showZoneLines) && !SPUtility.IsCompatibilityLevel15Up)
				{
					RenderEndTr(output);
					RenderBeginTr(output);
				}
			}
			for (int i = 0; i < webParts.Count; i++)
			{
				System.Web.UI.WebControls.WebParts.WebPart webPart = webParts[i] as System.Web.UI.WebControls.WebParts.WebPart;
				bool flag = i < webParts.Count - 1;
				bool flag2 = IsVerticalZone && (flag || _showZoneLines);
				using (new SPMonitoredScope(SPResource.GetString("SPRenderWebPartName", webPart.Title)))
				{
					RenderZoneCell(output, flag, webPart);
				}
				if (flag2 && !SPUtility.IsCompatibilityLevel15Up)
				{
					RenderEndTr(output);
					RenderBeginTr(output);
				}
			}
			if (_showZoneLines || !IsVerticalZone)
			{
				RenderEmptyZoneCell(output);
			}
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				RenderEndTr(output);
			}
		}
	}

	private void RenderBeginTd(HtmlTextWriter output)
	{
		output.RenderBeginTag(HtmlTextWriterTag.Td);
	}

	private void RenderEndTd(HtmlTextWriter output)
	{
		output.RenderEndTag();
	}

	private void RenderEmptyZoneCell(HtmlTextWriter output)
	{
		if (DownLevelRender)
		{
			return;
		}
		if (base.WebPartManager is SPWebPartManager && ((SPWebPartManager)base.WebPartManager).ShowLayoutCanvas)
		{
			output.AddAttribute("orientation", LayoutOrientation.ToString(), fEndode: false);
			output.AddAttribute("ondragenter", "MSOLayout_MoveWebPartDragEnter(this);", fEndode: false);
			output.AddAttribute("ondragover", "MSOLayout_MoveWebPartDragOver(event, this, 'False');", fEndode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Align, "center", fEncode: false);
			output.AddAttribute("valign", "middle", fEndode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Id, "MSOZone_EmptyZoneCell", fEncode: false);
			output.AddAttribute("data-iszonecell", "true", fEndode: false);
			if (IsVerticalZone)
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
			RenderBeginTd(output);
		}
		output.Write("&#160;");
		output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-spzonecaption", fEncode: false);
		output.AddAttribute("name", "MSOZoneCell_emptyZoneText");
		output.AddAttribute("webPartsInZone", webPartsInZone.ToString(), fEndode: false);
		if (webPartsInZone != 0)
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
		}
		else
		{
			RenderEndTd(output);
		}
	}

	private void RenderAddWebPartZoneCell(HtmlTextWriter output)
	{
		Unit width = ((!IsVerticalZone) ? Unit.Pixel(175) : (SPUtility.IsCompatibilityLevel15Up ? Unit.Empty : Unit.Percentage(100.0)));
		if (base.WebPartManager is SPWebPartManager && ((SPWebPartManager)base.WebPartManager).ShowLayoutCanvas)
		{
			output.AddAttribute("orientation", LayoutOrientation.ToString(), fEndode: false);
			output.AddAttribute("ondragenter", "MSOLayout_MoveWebPartDragEnter(this);", fEndode: false);
			output.AddAttribute("ondragover", "MSOLayout_MoveWebPartDragOver(event, this, 'False');", fEndode: false);
			output.AddStyleAttribute("vertical-align", "top");
			output.AddStyleAttribute("width", width.ToString());
			output.AddStyleAttribute("min-width", width.ToString());
		}
		if (SPWebPartManager.Web.UIVersion > 3 && _showZoneLines)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.Padding, "8px");
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				if (!IsVerticalZone)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-cell-horizontal");
				}
				output.RenderBeginTag(HtmlTextWriterTag.Div);
			}
			else
			{
				RenderBeginTd(output);
			}
			if (!(Page is WikiEditPage) && (!SPWebPartManager.PersonalizationMode || SPWebPartManager.Web.DoesUserHavePermissions(SPBasePermissions.AddDelPrivateWebParts)))
			{
				output.AddAttribute(HtmlTextWriterAttribute.Class, "ms-SPButton ms-WPAddButton");
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, "CoreInvoke('ShowWebPartAdder', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ID) + "');return false;");
				output.RenderBeginTag(HtmlTextWriterTag.Div);
				output.AddAttribute(HtmlTextWriterAttribute.Href, "javascript:");
				output.AddAttribute(HtmlTextWriterAttribute.Onclick, "CoreInvoke('ShowWebPartAdder', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(ID) + "');return false;");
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
			RenderBeginTd(output);
			if (quickAddControl.Visible)
			{
				quickAddControl.Width = width;
				quickAddControl.Height = Unit.Pixel(IsVerticalZone ? 20 : 42);
				quickAddControl.RenderControl(output);
			}
			else
			{
				output.Write("&#160;");
			}
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			output.RenderEndTag();
		}
		else
		{
			RenderEndTd(output);
		}
	}

	private void DetermineWebpartSelection(HtmlTextWriter output, System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (part == null || !CurrentWebV4UI)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		SPWebPartManager sPWebPartManager = SPWebPartManager;
		if (sPWebPartManager != null && sPWebPartManager.toolPane != null)
		{
			flag3 = sPWebPartManager.toolPane.SelectedAspWebPart == part;
			flag = flag3;
			flag2 = flag3;
		}
		else
		{
			bool flag4 = sPWebPartManager?.InDesignMode ?? false;
			flag2 = (flag = InWikiEditMode || flag4);
			if (!flag2 && !part.Hidden && sPWebPartManager != null && sPWebPartManager.WebPartContextualInfos.ContainsKey(part) && sPWebPartManager.WebPartContextualInfos[part].WebPartContextualInfo != null)
			{
				flag = true;
				if (!sPWebPartManager.WebPartContextualInfos[part].InitiallyVisible)
				{
					flag2 = true;
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (flag2)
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
			if (IsVerticalZone)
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
		output.AddAttribute(HtmlTextWriterAttribute.Class, stringBuilder.ToString(), fEncode: false);
		if (flag)
		{
			output.AddAttribute("onkeyup", "WpKeyUp(event)", fEndode: false);
			output.AddAttribute("onmouseup", "WpClick(event)", fEndode: false);
		}
		if (flag3)
		{
			output.AddAttribute("WPToolPaneOpen", "true", fEndode: false);
		}
	}

	internal void RenderZoneCell(HtmlTextWriter output, bool bMoreParts, System.Web.UI.WebControls.WebParts.WebPart part)
	{
		bool flag = CanUseLayout && ShowZoneLines;
		output.AddAttribute(HtmlTextWriterAttribute.Id, GetWebPartZoneCellID(part), fEncode: false);
		if (flag)
		{
			output.AddAttribute("orientation", LayoutOrientation.ToString(), fEndode: false);
			output.AddAttribute(HtmlTextWriterAttribute.Name, "MSOZoneCell", fEncode: false);
			output.AddAttribute("relatedwebpart", SPWebPartManager.GetDomObjectID(part), fEndode: false);
			output.AddAttribute("data-iszonecell", "true", fEndode: false);
			if (!part.AllowZoneChange)
			{
				output.AddAttribute("allowZoneChange", "0", fEndode: false);
			}
			output.AddAttribute("ondragenter", "MSOLayout_MoveWebPartDragEnter(this);", fEndode: false);
			output.AddAttribute("ondragend", "MSOLayout_MoveWebPart(this, MSOLayout_oDropLocation);", fEndode: false);
			output.AddAttribute("ondragover", "MSOLayout_MoveWebPartDragOver(event, this, 'True');", fEndode: false);
		}
		if ((flag || Page is WikiEditPage) && part is XsltListViewWebPart xsltListViewWebPart)
		{
			Guid guid = new Guid(xsltListViewWebPart.ListName);
			Guid webId = xsltListViewWebPart.WebId;
			output.AddAttribute(SPWebPartManager.GetDomObjectID(part) + "_RelatedListId", guid.ToString("B"), fEndode: false);
			if (webId != Guid.Empty)
			{
				output.AddAttribute(SPWebPartManager.GetDomObjectID(part) + "_RelatedWebId", webId.ToString("B"), fEndode: false);
			}
			output.AddAttribute(SPWebPartManager.GetDomObjectID(part) + "_WebPartStorageKey", WSSProps.GetStorageKeyAsString(part, (SPWebPartManager == null) ? null : SPWebPartManager.AttachedProperties), fEndode: false);
		}
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			output.AddAttribute("valign", "top", fEndode: false);
		}
		DetermineWebpartSelection(output, part);
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Div);
		}
		else
		{
			RenderBeginTd(output);
		}
		if (IsWikiWebPartZone)
		{
			bool flag2 = false;
			if (!WebPartRenderBuffer.ContainsKey(part.ID))
			{
				SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
				using (SPTextWriter textWriter = new SPTextWriter(sPChunkedStringBuffer, CultureInfo.InvariantCulture))
				{
					HtmlTextWriter htmlTextWriter = SPUtility.CreateHtmlTextWriter(Context, textWriter);
					_spChrome.RenderWebPart(htmlTextWriter, part);
					htmlTextWriter.Flush();
					htmlTextWriter.Close();
				}
				WebPartRenderBuffer[part.ID] = sPChunkedStringBuffer;
				flag2 = true;
			}
			if (flag2 || (part.Page is WikiEditPage && SPControlMode.Edit == SPContext.Current.FormContext.FormMode))
			{
				WebPartRenderBuffer[part.ID].WriteTo(output);
			}
		}
		else
		{
			_spChrome.RenderWebPart(output, part);
		}
		if (IsVerticalZone && bMoreParts && !flag)
		{
			output.Write("<div class=\"ms-PartSpacingVertical\"></div>");
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			output.RenderEndTag();
		}
		else
		{
			RenderEndTd(output);
		}
		if (!IsVerticalZone && bMoreParts && !flag && !SPUtility.IsCompatibilityLevel15Up)
		{
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.Write("<div class=\"ms-PartSpacingHorizontal\"></div>");
			output.RenderEndTag();
		}
	}

	private static bool IsLTR(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		if (part.Direction == ContentDirection.NotSet)
		{
			return !Utility.IsBidiLocale((uint)CultureInfo.CurrentUICulture.LCID);
		}
		return part.Direction == ContentDirection.LeftToRight;
	}

	protected override void OnPreRender(EventArgs e)
	{
		for (int num = Controls.Count - 1; num >= 0; num--)
		{
			Control control = Controls[num];
			if (control is PlaceHolder)
			{
				Controls.RemoveAt(num);
			}
		}
		_spChrome = CreateWebPartChrome() as SPChrome;
		SetupLayoutVariables();
		EnsureChildControls();
		if (SPWebPartManager.Web.UIVersion >= 4 && SPRibbon.GetCurrent(Page) != null)
		{
			quickAddControl.Visible = false;
		}
		else
		{
			quickAddControl.Visible = _showZoneLines;
		}
		base.OnPreRender(e);
	}

	protected override void OnCreateVerbs(WebPartVerbsEventArgs e)
	{
	}

	protected override void CreateChildControls()
	{
		quickAddControl = new WebPartQuickAdd();
		quickAddControl.Visible = false;
		Controls.Add(quickAddControl);
		base.CreateChildControls();
	}

	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
	}

	internal string GetWebPartZoneCellID(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		return "MSOZoneCell_" + SPWebPartManager.GetDomObjectID(part);
	}
}
