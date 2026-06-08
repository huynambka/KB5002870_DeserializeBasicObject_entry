using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WebPartMobilePageNavigation : SPMobileLinkNavigation
{
	private bool m_linkToDetailView;

	public bool LinkToDetailView
	{
		get
		{
			return m_linkToDetailView;
		}
		set
		{
			m_linkToDetailView = value;
		}
	}

	protected override string GenerateUrl()
	{
		string result = string.Empty;
		if (LinkToDetailView)
		{
			if (base.MobilePage is WebPartMobilePage { SelectedWebPartId: var selectedWebPartId })
			{
				result = WebPartMobileUtility.GetDetailViewPageUrl(Web, selectedWebPartId);
			}
		}
		else
		{
			string targetWebPartPageUrl = WebPartMobileUtility.GetTargetWebPartPageUrl();
			string webRelativeUrlFromUrl = Web.GetWebRelativeUrlFromUrl(targetWebPartPageUrl, includeQueryString: false, canonicalizeUrl: false);
			string urlToEncode = Web.Url + '/' + webRelativeUrlFromUrl;
			string url = SPHttpUtility.UrlPathEncodeEx(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
			result = SPMobileUtility.AppendMobileQueryString(url, redirectToMobilePage: true);
		}
		return result;
	}
}
