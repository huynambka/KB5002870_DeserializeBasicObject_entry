using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ReportCenterHomePage : PJWebPage
{
	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ReportCenter;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		PageDescription = PJUtility.GetLocalizedString("REPORT_CENTER_PAGE_ERROR_MESSAGE");
		PageTitle = PJUtility.GetLocalizedString("REPORT_CENTER_NOT_FOUND_PAGE_TITLE");
		string text = HttpContext.Current.Request.QueryString["ShowList"] ?? "";
		string bICenterListUrl;
		string newListUrl;
		if (text.Equals("Reports", StringComparison.OrdinalIgnoreCase))
		{
			bICenterListUrl = "Sample Reports";
			newListUrl = "PWAReports";
		}
		else if (text.Equals("DataConnections", StringComparison.OrdinalIgnoreCase))
		{
			bICenterListUrl = "Data Connections";
			newListUrl = "PWADataConnections";
		}
		else if (text.Equals("Templates", StringComparison.OrdinalIgnoreCase))
		{
			bICenterListUrl = "Templates";
			newListUrl = "PWATemplates";
		}
		else
		{
			bICenterListUrl = "";
			newListUrl = "PWAReports";
		}
		SPSite val = new SPSite(SPContext.Current.Site.ID, SPContext.Current.Site.Zone, SPUserToken.SystemAccount);
		try
		{
			SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb web)
			{
				if (web.Features[ReportingConstants.PWABIDocLibsFeatureId] == null)
				{
					SPWeb val2 = web.Webs["ProjectBICenter"];
					try
					{
						if (val2.Exists)
						{
							string text2 = (string.IsNullOrEmpty(bICenterListUrl) ? val2.Url : SPUrlUtility.CombineUrl(val2.Url, bICenterListUrl));
							SPUtility.Redirect(text2, (SPRedirectFlags)16, HttpContext.Current);
						}
						return;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				string text3 = SPUrlUtility.CombineUrl(web.Url, newListUrl);
				SPUtility.Redirect(text3, (SPRedirectFlags)16, HttpContext.Current);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		LogUserEngagement("ReportCenter");
	}
}
