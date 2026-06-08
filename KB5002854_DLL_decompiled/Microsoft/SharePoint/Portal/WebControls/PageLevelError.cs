using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PageLevelError : Control, IDesignTimeHtmlProvider
{
	private string m_strEncodedErrorText = string.Empty;

	private ErrorColorType m_errorColor = ErrorColorType.red;

	private string m_strErrorText = string.Empty;

	public PageLevelErrorImage Image;

	public string EncodedErrorText
	{
		get
		{
			return m_strEncodedErrorText;
		}
		set
		{
			m_strEncodedErrorText = value;
			m_strErrorText = string.Empty;
		}
	}

	public ErrorColorType ErrorColor
	{
		get
		{
			return m_errorColor;
		}
		set
		{
			m_errorColor = value;
		}
	}

	public string ErrorText
	{
		get
		{
			return m_strErrorText;
		}
		set
		{
			if (value != null && value.Length > 0 && !m_strErrorText.Contains(value))
			{
				if (m_strErrorText == null)
				{
					m_strErrorText = string.Empty;
				}
				else if (m_strErrorText.Length > 0)
				{
					m_strErrorText += "<br/><br/>";
				}
				m_strErrorText += value;
				m_strEncodedErrorText = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(m_strErrorText);
			}
		}
	}

	public LocStringId ErrorTextLocId
	{
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			ErrorText = StringResourceManager.GetString(value);
		}
	}

	public int ErrorTextLocIdNum
	{
		set
		{
			ErrorTextLocId = (LocStringId)value;
		}
	}

	public new void Init()
	{
		m_strErrorText = string.Empty;
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return DesignTimeHtmlProviderHelper.HtmlToHideControl;
	}

	protected override void OnLoad(EventArgs ea)
	{
		SPContext current = SPContext.Current;
		int num = 0;
		if (current != null)
		{
			num = current.Web.UIVersion;
		}
		if (num == 3)
		{
			CssRegistration.Register("Themable/portal.css");
		}
		base.OnLoad(ea);
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (EncodedErrorText == null || EncodedErrorText.Length <= 0)
		{
			return;
		}
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			output.Write("<div id=\"");
			output.Write(HttpEncodingUtility.HtmlAttributeEncode(ClientID));
			output.Write("\"><table border='0' cellpadding='0' class='ms-pgerr'><tr><td><img alt=\"\"");
			string urlAttributeToEncode = string.Empty;
			switch (Image)
			{
			case PageLevelErrorImage.Error:
				urlAttributeToEncode = ResourceFilePath.SharedOrStsGlobalAdminImageUrl("crit_16.gif");
				break;
			case PageLevelErrorImage.Warning:
				urlAttributeToEncode = ResourceFilePath.SharedOrStsGlobalAdminImageUrl("errlg.GIF");
				break;
			}
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", urlAttributeToEncode, output);
			output.Write(" hspace='2'/></td>");
			output.Write("<td class='ms-errorinl'>");
			output.Write(EncodedErrorText);
			output.Write("</td></tr></table></div>");
		}
		else
		{
			string format = "ExecuteOrDelayUntilScriptLoaded(function() {{var sid = addStatus('', '{0}', false); setStatusPriColor(sid, '{1}');}}, 'strings.js');";
			format = string.Format(CultureInfo.CurrentUICulture, format, new object[2]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(EncodedErrorText),
				Enum.GetName(typeof(ErrorColorType), ErrorColor)
			});
			SPPageContentManager.RegisterStartupScript((Control)this, typeof(PageLevelError), "showErrMsg", format);
		}
	}
}
