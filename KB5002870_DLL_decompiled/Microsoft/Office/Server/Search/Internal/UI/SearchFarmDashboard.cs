using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SearchFarmDashboard : WebPartPage
{
	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		if (((Page)this).IsPostBack && ((Page)this).Request.QueryString["modify"] == "true")
		{
			Guid empty = Guid.Empty;
			SearchServiceApplication currentSearchApplication = SearchApplicationAdminPageBase.GetCurrentSearchApplication(HttpContext.Current.Request, cached: true);
			if (!((SPPersistedObject)(object)currentSearchApplication != (SPPersistedObject)null))
			{
				throw new SearchApplicationNotSelectedException();
			}
			empty = ((SPPersistedObject)currentSearchApplication).Id;
			string text = string.Format(CultureInfo.InvariantCulture, "/_admin/search/searchconfigwizardtopologyconfig.aspx?appid={0}", new object[1] { empty.ToString() });
			SPUtility.Redirect(text, (SPRedirectFlags)1, HttpContext.Current);
		}
		else
		{
			ScriptLink.Register(((Control)(object)this).Page, "spgridview.js", false);
			if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(SearchApplicationAdminPageBase.NtscScriptKey))
			{
				((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), SearchApplicationAdminPageBase.NtscScriptKey, SearchApplicationAdminPageBase.GetNtscJavaScript());
			}
		}
	}
}
