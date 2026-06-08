using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WSSProvisioningSettingsAdminPage : PJWebPage
{
	protected string defaultSiteCollection = string.Empty;

	protected Guid currentWSSVServerUid = Guid.Empty;

	protected bool restrictWssCreation;

	protected int templateLCID;

	protected HtmlInputHidden idOperation;

	protected HtmlInputHidden idServerUID;

	protected HtmlInputHidden idSiteCollection;

	protected HtmlInputHidden idTemplateLCID;

	protected HtmlInputHidden idRestrictCreation;

	protected HtmlInputHidden idAddUsers;

	protected HtmlTextArea idWebTemplateInfo;

	protected bool _sharepointPermissionMode;

	protected bool _hasErrors;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.WorkspaceProvisioningSettings;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!base.PjContext.IsCentralAdmin)
		{
			throw new SPException("GENERAL_ERROR_GENERIC_ACCESS_DENIED_PAGE");
		}
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_WORKSPACEPROVISIONINGSETTINGS");
		_sharepointPermissionMode = base.PjContext.Security.PermissionMode == Security.PermissionMode.SharePoint;
		_hasErrors = false;
		AddClientIDReferences();
		if (((Control)(object)this).Page.IsPostBack)
		{
			try
			{
				if (idOperation.Value == "UpdateWSSAdminSettings")
				{
					UpdateWSSAdminSettings();
				}
				else if (idOperation.Value == "Cancel")
				{
					base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
				}
				if (!_hasErrors)
				{
					base.PjContext.RedirectPWAPage("Admin/Admin.aspx?" + base.PjContext.SiteIdParameter);
				}
			}
			catch (SoapException e2)
			{
				PSClientError pSClientError = new PSClientError(e2);
				if (pSClientError.HasErrors)
				{
					PSErrorInfo[] allGeneralErrors = pSClientError.GetAllGeneralErrors();
					for (int i = 0; i < allGeneralErrors.Length; i++)
					{
						switch (allGeneralErrors[i].ErrId)
						{
						case PSErrorID.WSSWebHierarchyDoesNotExist:
							AddPageError(PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_WEB_HIERARCHY_DOES_NOT_EXIST"));
							_hasErrors = true;
							break;
						case PSErrorID.WSSURIInvalidFormat:
							AddPageError(PJUtility.GetLocalizedString("ADMIN_WORKSPACEPROVISIONINGSETTINGS_INVALID_URL_FORMAT_ALERT"));
							_hasErrors = true;
							break;
						case PSErrorID.WSSInvalidWssServerUid:
							AddPageError(PJUtility.GetLocalizedString("ADMIN_MANAGEWSS_INVALID_WSS_SERVER_UID"));
							_hasErrors = true;
							break;
						case PSErrorID.WSSWorkspaceUrlPathTooLong:
							AddPageError(PJUtility.GetLocalizedString("ADMIN_WORKSPACEPROVISIONINGSETTINGS_URL_TOO_LONG_ALERT"));
							_hasErrors = true;
							break;
						case PSErrorID.WSSWorkspaceUrlIsNotUnderPrimaryCollection:
							AddPageError(PJUtility.GetLocalizedString("ADMIN_WORKSPACEPROVISIONINGSETTINGS_URL_NOT_UNDER_PRIMARY_SC"));
							_hasErrors = true;
							break;
						default:
							AddPageError(HttpUtility.HtmlEncode("\n" + allGeneralErrors[i].ErrId.ToString() + "\n"));
							_hasErrors = true;
							break;
						}
					}
				}
			}
		}
		WssSettingsDataSet wssSettingsDataSet = base.PjContext.InProc.WssInterop.ElevatedReadWssSettings();
		WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet.WssAdmin[0];
		restrictWssCreation = Convert.ToBoolean(wssAdminRow.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION, CultureInfo.InvariantCulture);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("WorkspaceProvisioningSettings");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idOperation);
		AddClientIDReference(idServerUID);
		AddClientIDReference(idSiteCollection);
		AddClientIDReference(idTemplateLCID);
		AddClientIDReference(idRestrictCreation);
		AddClientIDReference(idAddUsers);
		AddClientIDReference(idWebTemplateInfo);
	}

	private void UpdateWSSAdminSettings()
	{
		WssSettingsDataSet wssSettingsDataSet = base.PjContext.InProc.WssInterop.ElevatedReadWssSettings();
		WssSettingsDataSet wssSettingsDataSet2 = new WssSettingsDataSet();
		wssSettingsDataSet2.WssAdmin.ImportRow(wssSettingsDataSet.WssAdmin[0]);
		WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet2.WssAdmin[0];
		wssAdminRow.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION = Convert.ToByte(idRestrictCreation.Value, CultureInfo.InvariantCulture);
		wssSettingsDataSet.WssAdmin.Merge(wssSettingsDataSet2.WssAdmin);
		base.PjContext.InProc.WssInterop.ElevatedUpdateWssSettings(wssSettingsDataSet);
	}
}
