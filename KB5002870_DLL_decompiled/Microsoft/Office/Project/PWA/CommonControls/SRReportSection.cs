using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SRReportSection : PJUserControl
{
	private Guid _uid = Guid.Empty;

	private string _sectionName = string.Empty;

	private string _sectionDescription = string.Empty;

	private string _sectionText = string.Empty;

	private string _sentText = string.Empty;

	private bool _isDeletable;

	private int _controlIndex = -1;

	private bool _isCollapsed;

	public Guid Uid
	{
		get
		{
			return _uid;
		}
		set
		{
			_uid = value;
		}
	}

	public string SectionName
	{
		get
		{
			return _sectionName;
		}
		set
		{
			_sectionName = value;
		}
	}

	public string SectionDescription
	{
		get
		{
			return _sectionDescription;
		}
		set
		{
			_sectionDescription = value;
		}
	}

	public string SectionText
	{
		get
		{
			return _sectionText;
		}
		set
		{
			_sectionText = value;
		}
	}

	public string SentText
	{
		get
		{
			return _sentText;
		}
		set
		{
			_sentText = value;
		}
	}

	public bool IsDeletable
	{
		get
		{
			return _isDeletable;
		}
		set
		{
			_isDeletable = value;
		}
	}

	public bool IsCollapsed
	{
		get
		{
			return _isCollapsed;
		}
		set
		{
			_isCollapsed = value;
		}
	}

	public int ControlIndex
	{
		get
		{
			return _controlIndex;
		}
		set
		{
			_controlIndex = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		CssRegistration.Register($"/{PsSharePointUtils.GetWssLayoutsFolder(base.PjContext.Web)}/{SPContext.Current.Web.Language.ToString(CultureInfo.InvariantCulture)}/styles/forms.css");
		PJUtility.GetLocStrings_SRReportSection(Page);
		ScriptLink.Register(Page, PJUtility.PWALibraryPath("VBAlert.js"), false);
		ScriptLink.Register(Page, PJUtility.PWALibraryPath("SRReportSection.js"), false);
		if (-1 != _controlIndex)
		{
			Page.ClientScript.RegisterStartupScript(GetType(), "SRSection_" + _controlIndex.ToString(CultureInfo.InvariantCulture) + "_KEY", PJUtility.FormatString("g_SRSections.Add(unescape(\"{0}\"), unescape(\"{1}\"), \"{2}\", {3});", PJUtility.PJEscape(_sectionName), PJUtility.PJEscape(_sectionDescription), _uid, _controlIndex.ToString(CultureInfo.InvariantCulture)), addScriptTags: true);
			Page.ClientScript.RegisterArrayDeclaration("g_aSRTextAreaControls", PJUtility.Quoted("idSRSectionText_" + _controlIndex));
			Page.ClientScript.RegisterStartupScript(Page.GetType(), "SRTextAreaInit_Key", GetSRTextAreaInitClientScript(), addScriptTags: true);
		}
		base.OnLoad(e);
	}

	private string GetSRTextAreaInitClientScript()
	{
		return PJUtility.FormatString("\r\nfor (var i = 0; i < g_aSRTextAreaControls.length; i++)\r\n{{\r\n   RenderTextAreaAsRichEditControl(g_aSRTextAreaControls[i]);\r\n}}\r\n");
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("\r\n            <div id=\"idSRSectionContainer_{0}\" class=\"ms-mngsubstoolbar-padding\" style=\"display: {1};\">\r\n               <table id=\"idSRSectionTable_{0}\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" style=\"width: 100%;\">\r\n                  <tr>\r\n                     <td colspan=\"3\">&nbsp;</td>\r\n                  </tr>\r\n                  <tr>\r\n                     <td colspan=\"3\"></td>\r\n                  </tr>\r\n                  <tr>\r\n                     <td style=\"width: 100%;\">\r\n                        <div id=\"idSRSectionName_{0}\" style=\"padding-top: 4px; padding-bottom: 4px;\">{4}</div>\r\n                     </td>\r\n                     <td nowrap>&nbsp;</td>\r\n                     <td nowrap style=\"width: 100%; text-align: {12}; vertical-align: top; padding-top: 2px; display: {2}\">\r\n                        <button id=\"idBtnDeleteSection_{0}\" controlIndex=\"{0}\" title=\"{6}\" accesskey=\"{7}\" onclick=\"DeleteSection(this);return false;\" style=\"margin-top: 4px; margin-bottom: 4px;\">{8}</button>\r\n                     </td>\r\n                  </tr>\r\n                  <tr>\r\n                     <td colspan=\"3\" style=\"padding-bottom: 0.5em;\">\r\n                        <div id=\"idSRSectionDescription_{0}\" class=\"ms-italic\" style=\"display: {3};\">{5}</div>\r\n                     </td>\r\n                  </tr>\r\n                  <tr id=\"idSentText_Container\" runat=\"server\" style=\"display: {10};\">\r\n                     <td colspan=\"3\" id=\"idSentText\" runat=\"server\">{9}</td>\r\n                  </tr>\r\n                  <tr>\r\n                     <td colspan=\"3\">\r\n                        <div id=\"idSRSectionTextContainer_{0}\" style=\"width: 100%;\">{11}</div>\r\n                     </td>\r\n                  </tr>\r\n               </table>\r\n            </div>\r\n            ", (-1 != _controlIndex) ? _controlIndex.ToString(CultureInfo.InvariantCulture) : string.Empty, GetDisplayState(), (-1 != _controlIndex) ? "none" : "", (string.Empty != _sectionDescription) ? "" : "none", HttpUtility.HtmlEncode(_sectionName), HttpUtility.HtmlEncode(_sectionDescription), PJUtility.GetLocalizedString("SR_SUBMIT_DELETE_SECTION_ALT"), "$", PJUtility.GetLocalizedString("SR_SUBMIT_DELETE_SECTION_LBL"), _sentText, (_sentText != string.Empty) ? "" : "none", (-1 != _controlIndex) ? GetTextArea() : string.Empty, PJContext.Current.LanguageDirection.right);
		base.Render(writer);
	}

	private string GetDisplayState()
	{
		string result = "";
		if (-1 == _controlIndex || _isCollapsed)
		{
			result = "none";
		}
		return result;
	}

	private string GetTextArea()
	{
		return PJUtility.FormatString("\r\n                           <textarea rows=\"4\" id=\"idSRSectionText_{0}\" controlIndex=\"{0}\" style=\"width: 100%;\">{1}</textarea>\r\n                           ", (-1 != _controlIndex) ? _controlIndex.ToString(CultureInfo.InvariantCulture) : string.Empty, _sectionText);
	}
}
