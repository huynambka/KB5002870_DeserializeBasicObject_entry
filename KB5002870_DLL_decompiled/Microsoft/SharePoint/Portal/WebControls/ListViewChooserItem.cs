using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ListViewChooserItem : Control
{
	private string m_strAccesskey;

	private string m_strToolTip;

	private string m_strText;

	private string m_strEncodedText;

	private string m_strID;

	private bool m_bWrapWordToNextLine = true;

	private LocStringId m_lsidText;

	private LocStringId m_lsidToolTip;

	private LocStringId m_lsidAccessKey;

	public LocStringId TextLocId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_lsidText;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			m_lsidText = value;
			m_strText = StringResourceManager.GetString(m_lsidText);
			m_strEncodedText = SPHttpUtility.HtmlEncode(m_strText);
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
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_lsidText = (LocStringId)0;
			m_strText = value;
			m_strEncodedText = SPHttpUtility.HtmlEncode(m_strText);
		}
	}

	public string Html
	{
		get
		{
			return m_strEncodedText;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_lsidText = (LocStringId)0;
			m_strText = null;
			m_strEncodedText = value;
		}
	}

	public LocStringId ToolTipLocId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_lsidToolTip;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			m_lsidToolTip = value;
			m_strToolTip = StringResourceManager.GetString(m_lsidToolTip);
		}
	}

	public string ToolTip
	{
		get
		{
			return m_strToolTip;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_lsidToolTip = (LocStringId)0;
			m_strToolTip = value;
		}
	}

	public LocStringId AccessKeyLocId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_lsidAccessKey;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			m_lsidAccessKey = value;
			m_strAccesskey = StringResourceManager.GetString(m_lsidAccessKey);
		}
	}

	public string ItemID
	{
		get
		{
			return m_strID;
		}
		set
		{
			m_strID = value;
		}
	}

	public bool WrapWordToNextLine
	{
		get
		{
			return m_bWrapWordToNextLine;
		}
		set
		{
			m_bWrapWordToNextLine = value;
		}
	}

	internal bool SupportWss => ((ListViewChooser)Parent).SupportWss;

	public bool Selected(string strID)
	{
		if (strID == null)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)7065), "strID");
		}
		string selectedID = ((ListViewChooser)Parent).SelectedID;
		if (selectedID == null || selectedID == string.Empty)
		{
			return false;
		}
		return strID.Equals(selectedID);
	}

	public bool Selected()
	{
		return Selected(m_strID);
	}

	private void RenderLinkControl(HtmlTextWriter output)
	{
		if (!Selected() || SupportWss)
		{
			CURLBuilder cURLBuilder = new CURLBuilder(HttpEncodingUtility.UrlPathDecode(SPUtility.OriginalServerRelativeRequestUrl.Split('?')[0]));
			cURLBuilder.CopyAllParams();
			cURLBuilder.SetParam(EURLParam.ConsoleView, m_strID);
			output.Write("<a href=\"{0}\" ", SPHttpUtility.HtmlUrlAttributeEncode(cURLBuilder.URL));
			output.Write("accesskey=\"{0}\" ", HttpEncodingUtility.HtmlAttributeEncode(m_strAccesskey));
			output.Write("title=\"{0}\" ", HttpEncodingUtility.HtmlAttributeEncode(m_strToolTip));
		}
		else
		{
			output.Write("<a ");
		}
		output.Write("id=\"{0}\">", HttpEncodingUtility.HtmlAttributeEncode(m_strID));
		if (WrapWordToNextLine)
		{
			output.Write(m_strEncodedText);
		}
		else
		{
			output.Write(m_strEncodedText.Replace(" ", "&nbsp;"));
		}
		output.Write("</a>");
	}

	protected override void Render(HtmlTextWriter output)
	{
		string value = SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "trans.gif"));
		if (SupportWss)
		{
			output.Write("<tr><td width=\"100%\"><table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" width=\"100%\"><tr><td width=\"100%\" class=\"");
			if (Selected())
			{
				output.Write("ms-selectednav");
			}
			else
			{
				output.Write("ms-unselectednav");
			}
			output.Write("\" colspan=\"2\"><table cellpadding=\"0\" cellspacing=\"0\"><tr><td><img width=\"9px\" src=\"");
			output.Write(value);
			output.Write("\" alt=\"\"></td><td style=\"width:110px;");
			output.Write(SearchCommon.IsIE55Plus(Page.Request.Browser) ? "word-wrap:break-word" : "overflow:hidden");
			output.Write("\">");
			RenderLinkControl(output);
			output.Write("</td></tr></table></td></tr></table></td></tr>");
		}
		else
		{
			string text = "";
			if (Selected())
			{
				text = "sel";
			}
			output.Write("<tr><td class=\"ms-viewicon" + text + "\"><img src=\"");
			output.Write(value);
			output.Write("\"></td><td class=\"ms-viewbutton" + text + "\" style=\"width:125px;");
			output.Write(SearchCommon.IsIE55Plus(Page.Request.Browser) ? "word-wrap:break-word" : "overflow:hidden");
			output.Write("\" >");
			RenderLinkControl(output);
			output.Write("</td></tr>");
		}
	}
}
