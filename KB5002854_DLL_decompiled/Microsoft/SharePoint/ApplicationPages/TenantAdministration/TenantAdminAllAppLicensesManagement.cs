using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class TenantAdminAllAppLicensesManagement : TenantAdminPageBase
{
	private const string DataRowPropertyAppName = "AppName";

	protected SPGridView allAppsGridView;

	protected HtmlInputHidden appSpecificPage;

	protected TextBox searchTextBox;

	protected LinkButton showAllButton;

	protected ImageButton searchButton;

	protected HtmlGenericControl tooManyLicensesArea;

	protected override void OnLoad(EventArgs args)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		base.OnLoad(args);
		appSpecificPage.Value = "TA_SpecificAppLicenseManagement.aspx";
		allAppsGridView.AllowGrouping = (int)((UnsecuredLayoutsPageBase)this).Web.Site.AdministrationSiteType == 1 || SPFarm.Local.CurrentUserIsAdministrator();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			showAllButton.Visible = false;
		}
	}

	protected override void OnPreRenderComplete(EventArgs e)
	{
		((Page)(object)this).OnPreRenderComplete(e);
		if ((int)HttpContext.Current.Items["TotalLicenses"] <= 2000)
		{
			((Control)(object)allAppsGridView).Visible = true;
			tooManyLicensesArea.Visible = false;
		}
		else
		{
			((Control)(object)allAppsGridView).Visible = false;
			tooManyLicensesArea.Visible = true;
		}
	}

	protected void SearchLicenseByName(object sender, EventArgs args)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(1148450u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Canary check failed for post back to all app licenses management UI.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		((GridView)(object)allAppsGridView).EmptyDataText = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLicenseManagementNoMatchingAppLicenseMessage", new object[0]);
		((GridView)(object)allAppsGridView).PageIndex = 0;
		showAllButton.Visible = true;
	}

	protected void ShowAllLicenses(object sender, EventArgs args)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			ULS.SendTraceTag(1148451u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Canary check failed for post back to all app licenses management UI.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
		}
		((GridView)(object)allAppsGridView).PageIndex = 0;
		searchTextBox.Text = string.Empty;
		showAllButton.Visible = false;
	}
}
