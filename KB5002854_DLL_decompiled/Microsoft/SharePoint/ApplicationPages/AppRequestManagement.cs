using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppRequestManagement : StorefrontDialogBase
{
	private List<ApprovedAppInfo> m_approvedApps;

	private SortedList<string, object> m_approvedAppsExternal;

	protected CheckBoxList ApprovedCheckBoxList;

	protected Button RemoveApprovals;

	protected SortedList<string, object> ApprovedApps => m_approvedAppsExternal;

	protected Guid GetIdFromApprovedApp(object approvedApp)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ((ApprovedAppInfo)approvedApp).Id;
	}

	protected string GetTitleFromApprovedApp(object approvedApp)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ((ApprovedAppInfo)approvedApp).Title;
	}

	protected override void OnLoad(EventArgs e)
	{
		SQM.DpIncrementOne((SQMDP)11332);
		((LayoutsPageBase)this).OnLoad(e);
		MarketplaceUtilities.DemandAppPermissionFlowEnabled();
		MarketplaceUtilities.DemandCorpGallerySite(((UnsecuredLayoutsPageBase)this).Web);
		RefreshAppApprovals();
	}

	private void RefreshAppApprovals()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		SPServiceContextScope val = new SPServiceContextScope(SPServiceContext.GetContext(((UnsecuredLayoutsPageBase)this).Web.Site));
		try
		{
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(val.Context);
			m_approvedApps = proxy.GetApprovedApps();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		m_approvedAppsExternal = new SortedList<string, object>(StringComparer.CurrentCultureIgnoreCase);
		foreach (ApprovedAppInfo approvedApp in m_approvedApps)
		{
			approvedApp.Title = SPHttpUtility.HtmlEncode(approvedApp.Title);
			m_approvedAppsExternal.Add(approvedApp.Title + approvedApp.Id.ToString("D"), approvedApp);
		}
		if (m_approvedAppsExternal.Count == 0 || !((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin)
		{
			RemoveApprovals.Visible = false;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		ApprovedCheckBoxList.DataSource = new ApprovedAppDataSource(m_approvedApps);
		ApprovedCheckBoxList.DataTextField = "Title";
		ApprovedCheckBoxList.DataValueField = "Id";
		ApprovedCheckBoxList.DataMember = "all";
		ApprovedCheckBoxList.DataBind();
	}

	protected void RemoveApprovals_Click(object sender, EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		MarketplaceUtilities.DemandCorpGallerySite(((UnsecuredLayoutsPageBase)this).Web);
		MarketplaceUtilities.DemandSiteAdmin(((UnsecuredLayoutsPageBase)this).Web);
		SQM.DpIncrementOne((SQMDP)11331);
		SPUserEngagement.WriteLog("AppPermissionRequestRemove", (Dictionary<string, object>)null);
		foreach (ListItem item in ApprovedCheckBoxList.Items)
		{
			if (item.Selected && Guid.TryParse(item.Value, out var result))
			{
				ULS.SendTraceTag(3540834u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)50, "Deleting app approval: {0}:{1}", new object[2] { item.Text, item.Value });
				SPAppApprovalUtility.RemoveApprovedAppById(result, ((UnsecuredLayoutsPageBase)this).Web);
			}
		}
		RefreshAppApprovals();
		ApprovedCheckBoxList.DataBind();
	}
}
