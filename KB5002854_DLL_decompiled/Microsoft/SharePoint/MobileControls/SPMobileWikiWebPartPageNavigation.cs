using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileWikiWebPartPageNavigation : SPMobileLinkNavigation
{
	private string m_targetPageUrl = string.Empty;

	protected override bool DisplayNavigation
	{
		get
		{
			if (AllowView(ListItem))
			{
				return SPMobileUtility.ContainsWebPart(TargetPageUrl, Web);
			}
			return false;
		}
	}

	internal string TargetPageUrl
	{
		get
		{
			if (string.IsNullOrEmpty(m_targetPageUrl) && Web != null && ListItem != null)
			{
				string serverRelativeUrlFromUrl = Web.GetServerRelativeUrlFromUrl(ListItem.Url);
				return SPHttpUtility.UrlPathEncode(serverRelativeUrlFromUrl, allowHashParameter: true, encodeUnicodeCharacters: true);
			}
			return m_targetPageUrl;
		}
	}

	protected override string GenerateUrl()
	{
		string summaryViewPageUrl = WebPartMobileUtility.GetSummaryViewPageUrl(Web);
		return SPMobileUtility.AppendUrlQueryString(summaryViewPageUrl, TargetPageUrl);
	}
}
