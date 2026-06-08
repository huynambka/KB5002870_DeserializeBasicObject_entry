using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI.CentralAdmin;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class MSSWelcome : Base
{
	protected Literal pageSection1Text;

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		CssRegistration.Register("searchadmin.css");
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SetUrlInPageSection1();
		if (IsReDirected())
		{
			if (IsSearchApplicationReady())
			{
				SearchConfigurationJobDefinition.ResetWelcomePage();
			}
			else
			{
				SPUtility.Redirect("/default.aspx", (SPRedirectFlags)1, HttpContext.Current);
			}
		}
	}

	private static bool IsSearchApplicationReady()
	{
		if ((SPPersistedObject)(object)SearchService.Local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1714777953u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "MSSWelcome.IsSearchApplicationReady failed: SearchService.Local is null.");
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchService));
		}
		if (SearchService.Local.SearchApplications == null)
		{
			ULS.SendTraceTag(1714777954u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "MSSWelcome.IsSearchApplicationReady failed: SearchService.Local.SearchApplications is null.");
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.Administration_NoSearchApplication));
		}
		return !((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Local.SearchApplications).IsEmpty;
	}

	private bool IsReDirected()
	{
		string text = base.Request.QueryString["redirected"];
		if (text == "true")
		{
			return true;
		}
		return false;
	}

	private void SetUrlInPageSection1()
	{
		string text;
		if (IsSearchApplicationReady() && ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Local.SearchApplications).Count == 1)
		{
			SearchServiceApplication searchServiceApplication = null;
			using (IEnumerator<SPServiceApplication> enumerator = ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Local.SearchApplications).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					SPServiceApplication current = enumerator.Current;
					searchServiceApplication = current as SearchServiceApplication;
				}
			}
			text = string.Format(CultureInfo.InvariantCulture, "/searchadministration.aspx?appid={0}", new object[1] { ((SPPersistedObject)searchServiceApplication).Id });
		}
		else
		{
			text = "/searchfarmdashboard.aspx";
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchWelcomePage_PageSection1Heading_Text1), new object[1] { text });
		pageSection1Text.Text = SPHttpUtility.NoEncode(text2);
	}
}
