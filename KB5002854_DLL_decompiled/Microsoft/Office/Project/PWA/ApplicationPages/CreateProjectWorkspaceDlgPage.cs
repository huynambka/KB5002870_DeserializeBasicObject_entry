using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class CreateProjectWorkspaceDlgPage : PJWebPage
{
	protected PWADropdown idVirtualServerDropdown;

	protected bool SiteCreationRestricted;

	protected string defaultSiteCollection = string.Empty;

	protected Guid currentWSSVServerUid = Guid.Empty;

	protected WssServersDataSet allWSSServerInfoDataSet;

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		WssSettingsDataSet wssSettingsDataSet = base.PjContext.PSI.WssInteropWebService.ReadWssSettings();
		WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet.WssAdmin[0];
		SiteCreationRestricted = wssAdminRow.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION == 1;
		Guid eptUid = new Guid(GetQS("EPTUid"));
		ProjectSiteCollectionDefaultSettings projectSiteCollectionDefaultSettings = base.PjContext.PSI.PWAWebService.WorkflowReadProjectSiteCollectionDefaultSettings(eptUid);
		defaultSiteCollection = projectSiteCollectionDefaultSettings.GetSiteCollectionUrl();
		currentWSSVServerUid = projectSiteCollectionDefaultSettings.GetSiteCollectionGuid();
		allWSSServerInfoDataSet = base.PjContext.PSI.WssInteropWebService.ReadWssServerInfo();
		idVirtualServerDropdown.AccessKey = "W";
		idVirtualServerDropdown.DataSource = allWSSServerInfoDataSet.WssServers;
		idVirtualServerDropdown.DataTextField = "WSS_SERVER_URL";
		idVirtualServerDropdown.DataValueField = "WSTS_SERVER_UID";
		idVirtualServerDropdown.DataBind();
		AddClientIDReference(idVirtualServerDropdown);
		idVirtualServerDropdown.SelectedValue = currentWSSVServerUid.ToString();
		idVirtualServerDropdown.Enabled = !SiteCreationRestricted;
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
	}
}
