using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("Use SPMobileHomePageRedirection instead.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileUrlRedirection : SPMobileComponent
{
	private string m_PageFileName = string.Empty;

	private string m_Url = string.Empty;

	public string DefaultPageFileName => "default.aspx";

	public string PageFileName
	{
		get
		{
			if (string.IsNullOrEmpty(m_PageFileName))
			{
				m_PageFileName = DefaultPageFileName;
			}
			return m_PageFileName;
		}
		set
		{
			m_PageFileName = value;
		}
	}

	public string Url
	{
		get
		{
			if (string.IsNullOrEmpty(m_Url))
			{
				string url = SPMobileUtility.GetApplicationPath(Web) + PageFileName;
				url = ((!SPMobileUtility.SPMobileShouldBeBypassedForCurrentRequest()) ? SPMobileUtility.AppendMobileQueryString(url, redirectToMobilePage: true) : SPMobileUtility.AppendMobileQueryString(url, redirectToMobilePage: false));
				m_Url = SPHttpUtility.UrlPathEncode(url, allowHashParameter: true, encodeUnicodeCharacters: true);
			}
			return m_Url;
		}
		set
		{
			m_Url = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		SPMobileUtility.Redirect(Url, SPRedirectFlags.DoNotEncodeUrl, Context);
	}
}
