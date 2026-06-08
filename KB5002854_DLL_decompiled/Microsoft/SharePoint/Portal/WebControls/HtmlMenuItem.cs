using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class HtmlMenuItem : WebControl
{
	private bool m_fSeparator;

	private string m_strTargetURL;

	private string m_strImageURL;

	private string m_strText;

	private string m_strParameters;

	private string m_strScriptFunc;

	private bool m_fScriptFuncReplaceMode;

	private string m_strLanguage;

	private string strMenuUIItemTableCell = "ms-MenuUIItemTableCell";

	private string strMenuUIIcon = "ms-MenuUIIcon";

	private string strMenuUISeparator = "ms-MenuUISeparator";

	private string strMenuUiLabelWithFont = "ms-MenuUILabel";

	private string strMenuUIAccessKey = "ms-MenuUIAccessKey";

	public bool Separator
	{
		get
		{
			return m_fSeparator;
		}
		set
		{
			m_fSeparator = value;
		}
	}

	public string TargetURL
	{
		get
		{
			return m_strTargetURL;
		}
		set
		{
			m_strTargetURL = value;
		}
	}

	public string ImageURL
	{
		get
		{
			return m_strImageURL;
		}
		set
		{
			m_strImageURL = value;
		}
	}

	public string Text
	{
		get
		{
			return m_strText;
		}
		set
		{
			m_strText = value;
		}
	}

	public string Parameters
	{
		get
		{
			return m_strParameters;
		}
		set
		{
			m_strParameters = value;
		}
	}

	public string ScriptFunc
	{
		get
		{
			return m_strScriptFunc;
		}
		set
		{
			m_strScriptFunc = value;
		}
	}

	public bool ScriptFuncReplaceMode
	{
		get
		{
			return m_fScriptFuncReplaceMode;
		}
		set
		{
			m_fScriptFuncReplaceMode = value;
		}
	}

	public string Language
	{
		get
		{
			return m_strLanguage;
		}
		set
		{
			m_strLanguage = value;
		}
	}

	public HtmlMenuItem()
	{
		if (SiteInfo.IsUICultureRTL)
		{
			strMenuUIIcon = "ms-MenuUIIconRtL";
			strMenuUISeparator = "ms-MenuUISeparatorRtL";
			strMenuUiLabelWithFont = "ms-MenuUILabelRtL";
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.AddAttribute("CLASS", strMenuUIItemTableCell);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		output.AddAttribute("CLASS", "ms-MenuUIItemTable");
		output.AddAttribute("CELLSPACING", "0");
		output.AddAttribute("CELLPADDING", "0");
		output.AddAttribute("width", "100%");
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag("TBody");
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		if (Separator)
		{
			output.Write("<td class=\"" + strMenuUIIcon + "\" nowrap=\"true\" height=1 style=\"height: 1px;\"></td>");
			output.Write("<td width=100% class=\"" + strMenuUISeparator + "\" height=1></td>");
		}
		else
		{
			output.AddAttribute("CLASS", strMenuUIIcon);
			output.AddAttribute("NOWRAP", "true");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			if (ImageURL != null)
			{
				output.Write("<img border=0 ");
				if (Text != null)
				{
					HttpEncodingUtility.HtmlAttributeEncode("alt", Text, output);
				}
				else
				{
					HttpEncodingUtility.HtmlAttributeEncode("alt", "", output);
				}
				HttpEncodingUtility.HtmlUrlAttributeEncode("src", ImageURL, output);
				output.Write("/>");
			}
			else
			{
				output.Write("&nbsp;");
			}
			output.RenderEndTag();
			output.AddAttribute("CLASS", strMenuUiLabelWithFont);
			output.AddAttribute("NOWRAP", "true");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddAttribute("id", UniqueID);
			if (Parameters != null)
			{
				output.AddAttribute("parms", HttpEncodingUtility.HtmlAttributeEncode(Parameters), fEndode: false);
			}
			if (ScriptFunc != null)
			{
				if (Language != null)
				{
					output.AddAttribute("language", HttpEncodingUtility.HtmlAttributeEncode(Language), fEndode: false);
				}
				output.AddAttribute("scriptFunc", HttpEncodingUtility.HtmlAttributeEncode(ScriptFunc), fEndode: false);
				if (ScriptFuncReplaceMode)
				{
					output.AddAttribute("scriptFuncReplaceMode", "true");
				}
			}
			else if (TargetURL != null)
			{
				output.AddAttribute("targetURL", HttpEncodingUtility.HtmlAttributeEncode(TargetURL), fEndode: false);
			}
			output.AddStyleAttribute("text-decoration", "none");
			if (Text != null)
			{
				output.AddAttribute("name", HttpEncodingUtility.HtmlAttributeEncode(Text), fEndode: false);
				output.AddAttribute("title", HttpEncodingUtility.HtmlAttributeEncode(Text), fEndode: false);
			}
			output.RenderBeginTag(HtmlTextWriterTag.A);
			output.Write("&nbsp;");
			output.RenderEndTag();
			if (Text != null)
			{
				SPHttpUtility.HtmlEncode(Text, (TextWriter)output);
			}
			output.RenderEndTag();
			output.AddAttribute("CLASS", strMenuUIAccessKey);
			output.AddAttribute("NOWRAP", "true");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.RenderEndTag();
			output.AddAttribute("CLASS", "ms-MenuUISubmenuNoArrow");
			output.AddAttribute("NOWRAP", "true");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.RenderEndTag();
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
	}
}
