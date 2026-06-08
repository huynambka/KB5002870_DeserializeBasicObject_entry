using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class SPEditorPartChrome : EditorPartChrome
{
	private ToolPane _toolPane;

	private SPWebPartManager _spWebPartManager;

	private SPEditorChromeEditorPartSettings m_editorChromeSettings;

	private PartChromeState _effectiveChromeState;

	internal BrowserType BrowserType => SmartControl.GetBrowserType(_spWebPartManager);

	private string ChromeStateFieldName => DomObjectID + "ChromeState";

	private string FrameAttributeName => DomObjectID + "Chrome";

	private string ExpandCollapseAnchorName => DomObjectID + "_ANCHOR";

	private string ExpandCollapseImgName => DomObjectID + "_IMAGE";

	private string ExpandCollapseImgAnchorName => DomObjectID + "_IMAGEANCHOR";

	internal string DomObjectID => "ToolPart" + m_editorChromeSettings.ClientID;

	public SPEditorPartChrome(ToolPane toolPane, WebPartManager webPartManager, SPWeb web)
		: base(toolPane)
	{
		_toolPane = toolPane;
		_spWebPartManager = webPartManager as SPWebPartManager;
	}

	public override void PerformPreRender()
	{
	}

	private bool GetEffectiveIsMinimized()
	{
		return _effectiveChromeState == PartChromeState.Minimized;
	}

	private void SetupForRender()
	{
		if (BrowserType != BrowserType.Type1)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(_spWebPartManager.Page.Request, ChromeStateFieldName, SPRequestParameterSource.Form);
		bool flag = false;
		PartChromeState partChromeState = PartChromeState.Normal;
		if (value != null)
		{
			try
			{
				partChromeState = (PartChromeState)Enum.Parse(typeof(PartChromeState), value, ignoreCase: true);
				flag = true;
			}
			catch (ArgumentException)
			{
			}
		}
		_effectiveChromeState = (flag ? partChromeState : m_editorChromeSettings.ChromeState);
		SPPageContentManager.RegisterHiddenField(_spWebPartManager.Page, ChromeStateFieldName, SPHttpUtility.NoEncode(_effectiveChromeState.ToString()));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderPartContents(HtmlTextWriter output, EditorPart editorPart)
	{
		RenderPartContents(output, new SPEditorChromeEditorPartSettings(editorPart));
	}

	public override void RenderEditorPart(HtmlTextWriter output, EditorPart editorPart)
	{
		if (editorPart == null)
		{
			throw new ArgumentNullException("editorPart");
		}
		RenderPartContents(output, editorPart);
	}

	internal void RenderPartContents(HtmlTextWriter output, SPEditorChromeEditorPartSettings editorChromSettings)
	{
		m_editorChromeSettings = editorChromSettings;
		SetupForRender();
		RenderInternal(output);
	}

	private void RenderFrameTypeStandard(HtmlTextWriter writer)
	{
		SmartControl.RenderBeginTable(writer, "ms-TPBorder", "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-TPHeader", fEncode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		RenderTitleTd(writer);
		RenderMinMaxTd(writer, "images/TPMin1.gif", "images/TPMax1.gif", m_editorChromeSettings.Title);
		writer.RenderEndTag();
		RenderFrameStateAttributes(writer);
		writer.AddAttribute(HtmlTextWriterAttribute.Id, FrameAttributeName);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-WPBorder", fEncode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		RenderToolPartInTd(writer);
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderToolPartInTd(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Colspan, "2");
		writer.AddAttribute("class", "ms-TPSectionTD");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		RenderToolPartInDiv(writer);
		writer.RenderEndTag();
	}

	private void RenderToolPartInDiv(HtmlTextWriter writer)
	{
		writer.Write("<div id=\"" + DomObjectID + "\"");
		if (m_editorChromeSettings.UseDefaultStyles)
		{
			writer.Write(" class=\"ms-TPBody\"");
		}
		writer.Write(">");
		m_editorChromeSettings.RenderControl(writer);
		writer.Write("</div>");
	}

	private void RenderOnCollapseExpand(HtmlTextWriter writer, string title)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Onclick, "javascript:MSOLayout_MinimizeRestoreToolPart('" + DomObjectID + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(title) + "', '" + ExpandCollapseImgName + "', '" + ExpandCollapseAnchorName + "', '" + ExpandCollapseImgAnchorName + "');return false;", fEncode: false);
		writer.AddAttribute("onkeydown", "WebPartMenuKeyboardClick(this, 13, 32, event);", fEndode: false);
		writer.AddStyleAttribute("cursor", "hand");
	}

	private void RenderTitleTd(HtmlTextWriter writer)
	{
		writer.AddStyleAttribute("width", "100%");
		writer.AddAttribute("class", "ms-TPSubHeader");
		writer.AddAttribute(HtmlTextWriterAttribute.Title, SPHttpUtility.HtmlEncode(m_editorChromeSettings.Title), fEncode: false);
		if (m_editorChromeSettings.AllowMinimize && BrowserType == BrowserType.Type1)
		{
			RenderOnCollapseExpand(writer, m_editorChromeSettings.Title);
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ExpandCollapseAnchorName);
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		int num = (_toolPane.InCustomToolPane ? 160 : 200);
		if (_toolPane.ToolPaneMaximized)
		{
			num += Utility.ChangeInToolPaneWidthWhenMaximized;
		}
		writer.AddStyleAttribute("width", num + "px");
		writer.AddStyleAttribute("text-overflow", "ellipsis");
		writer.AddStyleAttribute("overflow", "hidden");
		writer.AddAttribute("class", "ms-TPTitle");
		writer.AddAttribute(Utility.ToolpaneWidenAttribute, "true", fEndode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		SmartControl.RenderTitle(_spWebPartManager, writer, SPHttpUtility.HtmlEncode(m_editorChromeSettings.Title), string.Empty, string.Empty);
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private void RenderMinMaxTd(HtmlTextWriter writer, string imageMin, string imageMax, string partTitle)
	{
		if (m_editorChromeSettings.AllowMinimize && BrowserType == BrowserType.Type1)
		{
			string relativePath = imageMin;
			string valueToEncode = WebPartPageResource.GetString("CollapseToolPart", partTitle);
			if (GetEffectiveIsMinimized())
			{
				valueToEncode = WebPartPageResource.GetString("ExpandToolPart", partTitle);
				relativePath = imageMax;
			}
			string value = SPHttpUtility.HtmlEncode(valueToEncode);
			writer.AddAttribute("class", "ms-TPMinMaxTD");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
			RenderOnCollapseExpand(writer, partTitle);
			writer.AddAttribute(HtmlTextWriterAttribute.Title, value, fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Align, "right");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, ExpandCollapseImgAnchorName);
			writer.AddStyleAttribute("padding", "2px");
			writer.AddStyleAttribute("padding-right", "10px");
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Src, SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(relativePath)), fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, value, fEncode: false);
			writer.AddAttribute(HtmlTextWriterAttribute.Name, ExpandCollapseImgName);
			writer.AddStyleAttribute("border", "0px");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	private void RenderFrameStateAttributes(HtmlTextWriter writer)
	{
		if (BrowserType == BrowserType.Type1)
		{
			SmartControl.RenderDisplayNone(writer, GetEffectiveIsMinimized());
		}
	}

	internal void RenderInternal(HtmlTextWriter writer)
	{
		switch (m_editorChromeSettings.ChromeType)
		{
		case PartChromeType.Default:
		case PartChromeType.TitleAndBorder:
		case PartChromeType.TitleOnly:
		case PartChromeType.BorderOnly:
			RenderFrameTypeStandard(writer);
			break;
		case PartChromeType.None:
			RenderToolPartInDiv(writer);
			break;
		}
	}
}
