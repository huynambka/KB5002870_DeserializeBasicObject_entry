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
public class SPMobileHomePageRedirection : SPMobileComponent
{
	public string PageFileName { get; set; }

	private string DefaultPageFileName => WebPartMobileUtility.WebPartSummaryViewPage;

	private string Url
	{
		get
		{
			string empty = string.Empty;
			if (!string.IsNullOrEmpty(PageFileName))
			{
				empty = SPMobileUtility.GetPageUrl(PageFileName, Web);
			}
			else
			{
				string pageUrl = SPMobileUtility.GetPageUrl(DefaultPageFileName, Web);
				string serverRelativeUrlFromUrl = Web.GetServerRelativeUrlFromUrl("default.aspx");
				empty = SPMobileUtility.AppendUrlQueryString(pageUrl, serverRelativeUrlFromUrl);
			}
			return SPMobileUtility.AppendRequestQueryStrings(empty);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		SPMobileUtility.Redirect(Url, SPRedirectFlags.DoNotEncodeUrl, Context);
	}
}
