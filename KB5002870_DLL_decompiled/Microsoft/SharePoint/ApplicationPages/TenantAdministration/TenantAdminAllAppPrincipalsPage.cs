using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class TenantAdminAllAppPrincipalsPage : TenantAdminPageBase
{
	private AppPrincipalListDataSource m_appPrincipalListDataSource;

	protected SPGridView GridApps;

	protected TextBox TxtSearch;

	protected LinkButton BtnShowAll;

	protected ImageButton BtnSearch;

	protected HtmlGenericControl TooManyAppsArea;

	protected string EcmaScriptStringLiteralEncodedConfirmMessage
	{
		get
		{
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalManagementDeleteFromTenantConfirm", new object[0]);
			text = text + "\r\n\r\n" + SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalManagementDeleteFromSiteInstruction", new object[0]);
			return SPHttpUtility.EcmaScriptStringLiteralEncode(text);
		}
	}

	protected override void OnLoad(EventArgs args)
	{
		base.OnLoad(args);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			BtnShowAll.Visible = false;
		}
	}

	protected void DsApps_ObjectCreating(object sender, ObjectDataSourceEventArgs e)
	{
		m_appPrincipalListDataSource = new AppPrincipalListDataSource(((UnsecuredLayoutsPageBase)this).Web, AppPrincipalListDataSourceScope.SiteSubscription);
		e.ObjectInstance = m_appPrincipalListDataSource;
	}

	protected void GridApps_RowCommand(object sender, GridViewCommandEventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (e.CommandName == "Delete")
		{
			string text = (string)e.CommandArgument;
			AppRegistrationAdmin val = new AppRegistrationAdmin(((UnsecuredLayoutsPageBase)this).Web);
			val.RemoveAppPermission(text, (Guid?)null);
			SPUtility.Redirect("TA_AllAppPrincipals.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	protected override void OnPreRenderComplete(EventArgs e)
	{
		((Page)(object)this).OnPreRenderComplete(e);
		TooManyAppsArea.Visible = m_appPrincipalListDataSource != null && m_appPrincipalListDataSource.SelectCount >= AppPrincipalListDataSource.MaxItemCountToFetch;
	}

	protected void BtnSearch_Click(object sender, EventArgs args)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		((GridView)(object)GridApps).EmptyDataText = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPrincipalManagementNoMatchingAppMessage", new object[0]));
		((GridView)(object)GridApps).PageIndex = 0;
		BtnShowAll.Visible = true;
	}

	protected void BtnShowAll_Click(object sender, EventArgs args)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		((GridView)(object)GridApps).PageIndex = 0;
		TxtSearch.Text = string.Empty;
		BtnShowAll.Visible = false;
	}
}
