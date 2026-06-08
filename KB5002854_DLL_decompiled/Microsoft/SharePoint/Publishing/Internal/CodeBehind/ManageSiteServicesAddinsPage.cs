using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ManageSiteServicesAddinsPage : BasePublishingPage
{
	protected ToolBarButton addAddinsButton;

	protected Repeater addinsSettingsRepeater;

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected override void OnLoad(EventArgs e)
	{
		ULS.SendTraceTag(2127246u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "ManageSiteServicesAddinsPage.OnLoad");
		base.OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			addAddinsButton.NavigateUrl = "storefront.aspx?sname=" + SPHttpUtility.UrlKeyValueEncode(((UnsecuredLayoutsPageBase)this).Web.Title);
			addinsSettingsRepeater.DataSource = GetSiteServicesAddinsDataTable();
			addinsSettingsRepeater.DataBind();
		}
	}

	protected void DeleteAddinCommand(object source, RepeaterCommandEventArgs e)
	{
		if (e.CommandName == "DeleteAddin")
		{
			HtmlInputHidden htmlInputHidden = (HtmlInputHidden)e.Item.FindControl("addinId");
			if (Guid.TryParse(htmlInputHidden.Value, out var result))
			{
				AddinSettings settings = SiteServicesAddins.GetSettings(SPContext.Current.Site, result);
				SiteServicesAddins.DeleteSettings(SPContext.Current.Site, settings.Id);
				SPUtility.Redirect("ManageSiteServicesAddins.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
			}
		}
	}

	private static DataTable GetSiteServicesAddinsDataTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataTable dataTable2 = dataTable;
		dataTable2.Columns.Add(new DataColumn("Id"));
		dataTable2.Columns.Add(new DataColumn("Title"));
		dataTable2.Columns.Add(new DataColumn("Description"));
		dataTable2.Columns.Add(new DataColumn("ButtonText"));
		dataTable2.Columns.Add(new DataColumn("AddinStatus"));
		dataTable2.Columns.Add(new DataColumn("StatusBarVisible"));
		List<AddinSettings> allSettings = SiteServicesAddins.GetAllSettings(SPContext.Current.Site);
		foreach (AddinSettings item in allSettings)
		{
			DataRow dataRow = dataTable2.NewRow();
			dataRow["Id"] = item.Id.ToString();
			dataRow["Title"] = SPHttpUtility.HtmlEncode(item.Title);
			dataRow["Description"] = SPHttpUtility.HtmlEncode(item.Description);
			dataRow["ButtonText"] = Resources.GetString("SiteServicesAddinsDeleteButtonText");
			if (item.Enabled)
			{
				dataRow["AddinStatus"] = Resources.GetString("SiteServicesAddinsEnabledStatusText");
				dataRow["StatusBarVisible"] = "inline";
			}
			else
			{
				dataRow["AddinStatus"] = string.Empty;
				dataRow["StatusBarVisible"] = "none";
			}
			dataTable2.Rows.Add(dataRow);
		}
		return dataTable2;
	}
}
