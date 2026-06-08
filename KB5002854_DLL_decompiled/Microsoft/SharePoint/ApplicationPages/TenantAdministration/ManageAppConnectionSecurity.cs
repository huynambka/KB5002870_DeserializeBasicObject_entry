using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class ManageAppConnectionSecurity : TenantAdminPageBase
{
	protected TextBox TxtAppConnectionTitle;

	protected TextBox TxtAppConnectionCustomAuthProvider;

	private ODataConnectionSettings serviceConnection;

	private ODataConnectionSettings metadataConnection;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		TxtAppConnectionCustomAuthProvider.Focus();
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Name");
		if (!((Page)(object)this).IsPostBack)
		{
			PopulateValuesInForm(value);
		}
		TxtAppConnectionTitle.Enabled = false;
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		if (((Page)(object)this).IsValid)
		{
			UpdateODataConnection();
			((Control)(object)this).Page.Response.Clear();
			((Control)(object)this).Page.Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
			((Control)(object)this).Page.Response.End();
		}
	}

	private void PopulateValuesInForm(string connectionName)
	{
		try
		{
			serviceConnection = ODataConnectionSettingsUtil.GetODataConnectionSettings(connectionName);
			if (serviceConnection != null)
			{
				TxtAppConnectionTitle.Text = serviceConnection.Name;
				TxtAppConnectionCustomAuthProvider.Text = ((string.Compare(serviceConnection.SsoProviderImplementationId, "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", StringComparison.OrdinalIgnoreCase) == 0) ? string.Empty : serviceConnection.SsoProviderImplementationId);
			}
		}
		catch (Exception e)
		{
			BDCAdminHelper.LogException(e, "TA_ManageAppConnectionSecurity.PopulateValuesInForm");
			throw;
		}
	}

	private void UpdateODataConnection()
	{
		try
		{
			serviceConnection = ODataConnectionSettingsUtil.GetODataConnectionSettings(TxtAppConnectionTitle.Text.Trim());
			if (serviceConnection != null)
			{
				metadataConnection = ODataConnectionSettingsUtil.GetMetadataConnectionSettings(TxtAppConnectionTitle.Text.Trim());
				UpdateServiceConnection();
				UpdateMetadataConnection();
			}
		}
		catch (Exception e)
		{
			BDCAdminHelper.LogException(e, "TA_ManageAppConnectionSecurity.UpdateODataConnection");
			throw;
		}
	}

	private void UpdateServiceConnection()
	{
		serviceConnection.SsoProviderImplementationId = (string.IsNullOrEmpty(TxtAppConnectionCustomAuthProvider.Text.Trim()) ? "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c" : TxtAppConnectionCustomAuthProvider.Text.Trim());
		ODataConnectionSettingsUtil.UpdateODataConnection(serviceConnection);
	}

	private void UpdateMetadataConnection()
	{
		metadataConnection.SsoProviderImplementationId = TxtAppConnectionCustomAuthProvider.Text.Trim();
		ODataConnectionSettingsUtil.UpdateODataConnection(metadataConnection);
	}
}
