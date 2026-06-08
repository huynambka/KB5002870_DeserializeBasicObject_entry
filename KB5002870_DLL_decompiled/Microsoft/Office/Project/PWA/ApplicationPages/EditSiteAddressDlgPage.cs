using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class EditSiteAddressDlgPage : PJWebPage
{
	protected PWADropdown idVirtualServerDropdown;

	protected WssServersDataSet allWSSServerInfoDataSet;

	protected Guid currentWSSVServerUid = Guid.Empty;

	protected string currentWSSVServerURL = string.Empty;

	protected string defaultSiteCollection = string.Empty;

	protected int subwebColumnSize = 128;

	protected bool SiteCreationRestricted;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.EditSiteAddressDlg;
		}
	}

	protected override PWAMasterPageType PWAMasterPage => PWAMasterPageType.PWADlg;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		idVirtualServerDropdown.AccessKey = "W";
		WssSettingsDataSet wssSettingsDataSet = base.PjContext.PSI.WssInteropWebService.ReadWssSettings();
		WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet.WssAdmin[0];
		Guid eptUid = new Guid(GetQS("EPTUid"));
		ProjectSiteCollectionDefaultSettings projectSiteCollectionDefaultSettings = base.PjContext.PSI.PWAWebService.WorkflowReadProjectSiteCollectionDefaultSettings(eptUid);
		defaultSiteCollection = projectSiteCollectionDefaultSettings.GetSiteCollectionUrl();
		currentWSSVServerUid = projectSiteCollectionDefaultSettings.GetSiteCollectionGuid();
		SiteCreationRestricted = wssAdminRow.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION == 1;
		allWSSServerInfoDataSet = base.PjContext.PSI.WssInteropWebService.ReadWssServerInfo();
		WssServersDataSet.WssServersRow wssServersRow = allWSSServerInfoDataSet.WssServers.FindByWSTS_SERVER_UID(currentWSSVServerUid);
		if (wssServersRow != null)
		{
			currentWSSVServerURL = wssServersRow.WSS_SERVER_URL;
		}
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
