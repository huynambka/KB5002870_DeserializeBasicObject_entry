using System;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:owapart")]
public class OWAPartBase : WebPartLoc
{
	private enum ExchangeVersion
	{
		Exchange2000,
		Exchange2003,
		Exchange2006
	}

	private UserProfile m_userProfile;

	private string m_strOWAServerAddressRoot = "";

	private string m_strUserMailboxName = "";

	private string m_strEncodedOWALink;

	private string m_strEncodedOWAFullWindowLink;

	protected internal string m_strModuleName = "inbox";

	protected internal string m_strViewName = "";

	protected internal string m_strExchangeFolderName = "inbox";

	protected internal bool m_fExchange2000Mode;

	private bool m_bExchangeAutodiscoveryInitialized;

	private string m_strTemplateMessageEncoded;

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ExchangeAutodiscoveryInitialized
	{
		get
		{
			return m_bExchangeAutodiscoveryInitialized;
		}
		set
		{
			m_bExchangeAutodiscoveryInitialized = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string OWAServerAddressRoot
	{
		get
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Expected O, but got Unknown
			if (!string.IsNullOrEmpty(m_strOWAServerAddressRoot))
			{
				return m_strOWAServerAddressRoot;
			}
			if (HttpContext.Current != null && m_userProfile != null && !m_fExchange2000Mode)
			{
				m_strOWAServerAddressRoot = (string)m_userProfile["SPS-OWAUrl"].Value;
				if (!ExchangeAutodiscoveryInitialized && string.IsNullOrEmpty(m_strOWAServerAddressRoot))
				{
					CodeToRunElevated val = null;
					string userEmailAddress = (string)m_userProfile["WorkEmail"].Value;
					if (!string.IsNullOrEmpty(userEmailAddress))
					{
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								ExchangeAutodiscover exchangeAutodiscover = new ExchangeAutodiscover(userEmailAddress);
								m_strOWAServerAddressRoot = exchangeAutodiscover.GetOutlookWebAccessUrl(CredentialCache.DefaultNetworkCredentials);
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
					}
					SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
					bool allowUnsafeUpdates = contextWeb.AllowUnsafeUpdates;
					try
					{
						contextWeb.AllowUnsafeUpdates = true;
						try
						{
							if (!string.IsNullOrEmpty(userEmailAddress))
							{
								MailboxName = userEmailAddress;
							}
							if (!string.IsNullOrEmpty(m_strOWAServerAddressRoot))
							{
								OWAServerAddressRoot = m_strOWAServerAddressRoot;
							}
							ExchangeAutodiscoveryInitialized = true;
							((WebPart)this).SaveProperties = true;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(946824757u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Error saving OWA auto-discovered web part properties for user '{0}': {1}.", m_userProfile.ID, ex);
						}
						try
						{
							if (!string.IsNullOrEmpty(m_strOWAServerAddressRoot))
							{
								m_userProfile["SPS-OWAUrl"].Value = m_strOWAServerAddressRoot;
								m_userProfile.Commit();
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(946824758u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Error saving OWA Url '{0}' for user '{1}': {2}.", m_strOWAServerAddressRoot, m_userProfile.ID, ex2);
						}
					}
					finally
					{
						contextWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
			}
			if (!string.IsNullOrEmpty(m_strOWAServerAddressRoot))
			{
				return UrlUtility.EnsureNoTrailingSlash(m_strOWAServerAddressRoot);
			}
			return string.Empty;
		}
		set
		{
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			if (((WebPart)this).ShouldValidate)
			{
				bool flag = true;
				try
				{
					if (string.IsNullOrEmpty(value))
					{
						flag = true;
					}
					else
					{
						Uri uri = new Uri(value);
						if (!uri.Scheme.StartsWith("http"))
						{
							flag = false;
						}
					}
				}
				catch (Exception)
				{
					flag = false;
				}
				if (!flag)
				{
					throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)4573));
				}
			}
			m_strOWAServerAddressRoot = UrlUtility.EnsureNoTrailingSlash(value);
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string MailboxName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_strUserMailboxName))
			{
				return m_strUserMailboxName.Trim();
			}
			return string.Empty;
		}
		set
		{
			m_strUserMailboxName = (string.IsNullOrEmpty(value) ? string.Empty : value.Trim());
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual string ViewName
	{
		get
		{
			return m_strViewName;
		}
		set
		{
			m_strViewName = (string.IsNullOrEmpty(value) ? string.Empty : value.Trim());
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual string ExchangeFolderName
	{
		get
		{
			return m_strModuleName;
		}
		set
		{
			m_strModuleName = (string.IsNullOrEmpty(value) ? string.Empty : value.Trim());
		}
	}

	public override string TemplatePageMessage => m_strTemplateMessageEncoded;

	public OWAPartBase()
	{
		((Control)(object)this).PreRender += ValidateOWAPart;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		try
		{
			m_userProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
		}
		catch (UnauthorizedAccessException)
		{
			m_userProfile = null;
		}
		((WebPart)this).OnInit(e);
	}

	private void EnsureOWAUrl()
	{
		if (m_strEncodedOWALink != null)
		{
			return;
		}
		ExchangeVersion exchangeVersion = ((!m_fExchange2000Mode) ? ExchangeVersion.Exchange2003 : ExchangeVersion.Exchange2000);
		if (UrlUtility.EnsureNoTrailingSlash(m_strOWAServerAddressRoot).EndsWith("owa", StringComparison.OrdinalIgnoreCase))
		{
			exchangeVersion = ExchangeVersion.Exchange2006;
		}
		StringBuilder stringBuilder = new StringBuilder("", 2048);
		stringBuilder.Append(HttpEncodingUtility.UrlPathEncode(UrlUtility.EnsureTrailingSlash(OWAServerAddressRoot)));
		if (!string.IsNullOrEmpty(MailboxName))
		{
			stringBuilder.Append(HttpEncodingUtility.UrlPathEncode(UrlUtility.EnsureTrailingSlash(MailboxName)));
		}
		m_strEncodedOWAFullWindowLink = stringBuilder.ToString();
		switch (exchangeVersion)
		{
		case ExchangeVersion.Exchange2000:
			stringBuilder.Append(HttpEncodingUtility.UrlPathEncode(ExchangeFolderName));
			stringBuilder.Append("?cmd=contents&part=1");
			break;
		case ExchangeVersion.Exchange2003:
			stringBuilder.Append("?");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("cmd", "loadmodule"));
			stringBuilder.Append("&");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("part", "1"));
			stringBuilder.Append("&");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("module", ExchangeFolderName));
			if (!string.IsNullOrEmpty(ViewName))
			{
				stringBuilder.Append("&");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("view", ViewName));
			}
			break;
		case ExchangeVersion.Exchange2006:
			stringBuilder.Append("?cmd=contents&part=1&");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("module", ExchangeFolderName));
			if (!string.IsNullOrEmpty(ViewName))
			{
				stringBuilder.Append("&");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("view", ViewName));
			}
			break;
		}
		string text = stringBuilder.ToString();
		try
		{
			text = ServerApplication.GetCanonicalUrl(text);
			text = ServerApplication.GetMappedUrl(text);
		}
		catch
		{
		}
		m_strEncodedOWALink = text;
	}

	private void ValidateOWAPart(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(OWAServerAddressRoot))
		{
			m_strTemplateMessageEncoded = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)4571)), new object[1] { GetModifyWebPartLink() });
			TemplateMode = true;
		}
		else if (string.IsNullOrEmpty(MailboxName) && OWAServerAddressRoot.IndexOf("/owa", StringComparison.OrdinalIgnoreCase) < 0)
		{
			m_strTemplateMessageEncoded = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)4572)), new object[1] { GetModifyWebPartLink() });
			TemplateMode = true;
		}
		else if (string.IsNullOrEmpty(ExchangeFolderName))
		{
			m_strTemplateMessageEncoded = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)4574)), new object[1] { GetModifyWebPartLink() });
			TemplateMode = true;
		}
		else
		{
			if (TemplateMode)
			{
				return;
			}
			EnsureOWAUrl();
			try
			{
				Uri uri = new Uri(m_strEncodedOWALink);
				if (!uri.Scheme.StartsWith("http"))
				{
					throw new Exception();
				}
				((WebPart)(object)this).TitleUrl = m_strEncodedOWAFullWindowLink;
			}
			catch
			{
				m_strTemplateMessageEncoded = string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)4571)), new object[1] { GetModifyWebPartLink() });
				TemplateMode = true;
			}
		}
	}

	private void RenderOWAFrame(HtmlTextWriter writer)
	{
		if (((WebPart)this).Height.Length == 0 && SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "PageView") != "Shared")
		{
			((WebPart)this).Height = "250";
		}
		string text = "<iframe frameborder=\"0\" style=\"width:100%;height:" + HttpEncodingUtility.HtmlAttributeEncode(((WebPart)this).Height) + ";\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(m_strEncodedOWALink) + "\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4570)) + "</iframe>";
		writer.Write("<div id='" + ((Control)(object)this).ClientID + "_div'></div>");
		writer.Write("<script>\r\n                setTimeout('delayLoad_" + ((Control)(object)this).ClientID + "()', 100);\r\n                function delayLoad_" + ((Control)(object)this).ClientID + "() {\r\n                  var f=document.getElementById('" + ((Control)(object)this).ClientID + "_div');\r\n                  f.innerHTML='" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "';\r\n                }\r\n                </script>");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[3]
		{
			new OutlookWebAccessToolPart(exchange2000mode: false),
			(ToolPart)new WebPartToolPart(),
			default(ToolPart)
		};
	}

	private string GetModifyWebPartLink()
	{
		StringBuilder stringBuilder = new StringBuilder(128);
		stringBuilder.Append("<a id=\"owapart_modify_");
		stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(((Control)(object)this).ID));
		stringBuilder.Append("\" href=\"");
		stringBuilder.Append("javascript:MSOTlPn_ShowToolPane('1','");
		stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(((Control)(object)this).ID)));
		stringBuilder.Append("');\">");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4576)));
		stringBuilder.Append("</a>");
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		try
		{
			if (TemplateMode)
			{
				writer.Write("<table width=100%\tcellpadding=0 cellspacing=0 border=0><tr><td valign=top class=\"ms-vb\"><DIV class=\"UserGeneric\" style=\"padding-left: 7px;\">");
				writer.Write(TemplatePageMessage);
				writer.Write("</div></td></tr></table>");
			}
			else
			{
				RenderOWAFrame(writer);
			}
		}
		catch (Exception)
		{
			RenderPartLevelError(writer, StringResourceManager.GetString((LocStringId)4575));
		}
	}
}
