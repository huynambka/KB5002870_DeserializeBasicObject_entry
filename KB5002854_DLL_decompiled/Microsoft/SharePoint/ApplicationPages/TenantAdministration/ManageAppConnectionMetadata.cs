using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class ManageAppConnectionMetadata : TenantAdminPageBase
{
	protected TextBox TxtAppConnectionTitle;

	protected TextBox TxtAppConnectionMetadataAddress;

	protected TextBox TxtAppConnectionOnPremSsoId;

	protected RadioButton DoNotUseAuthRadioButton;

	protected RadioButton UseUsersIdRadioButton;

	protected RadioButton SameAsServiceUrlRadioButton;

	protected RadioButton UseOnPremCredRadioButton;

	protected DropDownList DdlAuthMode;

	protected InputFormSection idOnPremCredAuthDescSection;

	protected InputFormSection idTitleDescSection;

	protected InputFormSection idAuthenticationDescSection;

	protected InputFormSection idMetadataAddrDescSection;

	protected InputFormControl idOnPremCredAuthDescSectionLabel;

	private ODataConnectionSettings metadataConnection;

	private ODataConnectionSettings serviceConnection;

	private bool? isOnPremForm;

	protected InputFormRequiredFieldValidator ReqValTxtAppConnectionOnPremSsoId;

	protected InputFormCustomValidator UrlValidatorMetadataAddress;

	protected InputFormCustomValidator UrlChangedAlert;

	protected bool IsOnPremForm
	{
		get
		{
			if (!isOnPremForm.HasValue)
			{
				BDCAdminHelper.ParseConnectionType(((Page)(object)this).Request, out var isOnPrem);
				isOnPremForm = isOnPrem;
			}
			return Convert.ToBoolean(isOnPremForm, CultureInfo.InvariantCulture);
		}
	}

	private bool ErrorShownOnce
	{
		get
		{
			if (((Control)(object)this).ViewState["ErrorShownOnce"] == null)
			{
				return false;
			}
			return (bool)((Control)(object)this).ViewState["ErrorShownOnce"];
		}
		set
		{
			((Control)(object)this).ViewState["ErrorShownOnce"] = value;
		}
	}

	protected virtual void ValidateMetadataAddressUrl(object sender, ServerValidateEventArgs e)
	{
		string error = string.Empty;
		bool isValid = false;
		string urlFormat = TxtAppConnectionMetadataAddress.Text.Trim();
		BDCAdminHelper.ValidateInputUrl(urlFormat, out isValid, out error);
		e.IsValid = isValid;
		((BaseValidator)(object)UrlValidatorMetadataAddress).ErrorMessage = error;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		TxtAppConnectionMetadataAddress.Focus();
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Name");
		if (!IsOnPremForm)
		{
			ReplaceOnlineLabelText();
		}
		else
		{
			DisplayRadioToolTips();
		}
		if (!((Page)(object)this).IsPostBack)
		{
			PopulateValuesInForm(value);
		}
		TxtAppConnectionTitle.Enabled = false;
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		bool flag = false;
		if (((Page)(object)this).IsValid && !UpdateMetadataConnection())
		{
			((Control)(object)this).Page.Response.Clear();
			((Control)(object)this).Page.Response.Write("<script type=\"text/javascript\">window.frameElement.commitPopup();</script>");
			((Control)(object)this).Page.Response.End();
		}
	}

	protected void RadioButton_AuthMode_CheckedChanged(object sender, EventArgs e)
	{
		if (UseOnPremCredRadioButton.Checked)
		{
			DisableOnPremAuthSection(disable: false);
		}
		else
		{
			DisableOnPremAuthSection(disable: true);
		}
	}

	private void ReplaceOnlineLabelText()
	{
		UseOnPremCredRadioButton.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_UseOnlineCred", new object[0]));
		TxtAppConnectionOnPremSsoId.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_Txt_OnPremSsoId_online", new object[0]));
	}

	private void DisplayRadioToolTips()
	{
		DoNotUseAuthRadioButton.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_DoNotUseAuth_title", new object[0]));
		UseUsersIdRadioButton.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAppConnection_UseUsersId_title", new object[0]));
		UseOnPremCredRadioButton.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_UseOnPremCred_title", new object[0]));
		SameAsServiceUrlRadioButton.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_SameAsServiceUrl_title", new object[0]));
	}

	private void DisableOnPremAuthSection(bool disable)
	{
		((Control)(object)idOnPremCredAuthDescSection).Visible = !disable;
		((WebControl)(object)ReqValTxtAppConnectionOnPremSsoId).Enabled = !disable;
	}

	private void PopulateValuesInForm(string connName)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Invalid comparison between Unknown and I4
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected I4, but got Unknown
		try
		{
			serviceConnection = ODataConnectionSettingsUtil.GetODataConnectionSettings(connName);
			metadataConnection = ODataConnectionSettingsUtil.GetMetadataConnectionSettings(connName);
			if (serviceConnection == null || metadataConnection == null)
			{
				return;
			}
			TxtAppConnectionTitle.Text = serviceConnection.Name;
			TxtAppConnectionMetadataAddress.Text = SPHttpUtility.NoEncode((object)metadataConnection.TargetUri);
			if (!metadataConnection.ConnectThroughHybridProxy)
			{
				DdlAuthMode.Enabled = false;
			}
			if (metadataConnection.UseServiceAuth)
			{
				SameAsServiceUrlRadioButton.Checked = true;
				DisableOnPremAuthSection(disable: true);
				return;
			}
			if ((int)metadataConnection.AuthenticationMode == 0)
			{
				UseUsersIdRadioButton.Checked = true;
				DisableOnPremAuthSection(disable: true);
				return;
			}
			if ((int)metadataConnection.AuthenticationMode == 6)
			{
				DoNotUseAuthRadioButton.Checked = true;
				DisableOnPremAuthSection(disable: true);
				return;
			}
			DisableOnPremAuthSection(disable: false);
			UseOnPremCredRadioButton.Checked = true;
			TxtAppConnectionOnPremSsoId.Text = metadataConnection.SsoApplicationId;
			ODataAuthenticationMode authenticationMode = metadataConnection.AuthenticationMode;
			switch (authenticationMode - 2)
			{
			case 0:
				DdlAuthMode.SelectedValue = "Credentials";
				break;
			case 1:
				DdlAuthMode.SelectedValue = "WindowsCredentials";
				break;
			case 2:
				DdlAuthMode.SelectedValue = "DigestCredentials";
				break;
			case 3:
				DdlAuthMode.SelectedValue = "ClientCertificate";
				break;
			}
		}
		catch (Exception e)
		{
			BDCAdminHelper.LogException(e, "TA_ManageAppConnectionMetadata.PopulateValuesInForm");
			throw;
		}
	}

	private bool UpdateMetadataConnection()
	{
		bool result = false;
		try
		{
			serviceConnection = ODataConnectionSettingsUtil.GetODataConnectionSettings(TxtAppConnectionTitle.Text.Trim());
			metadataConnection = ODataConnectionSettingsUtil.GetMetadataConnectionSettings(TxtAppConnectionTitle.Text.Trim());
			if (Uri.Compare(metadataConnection.TargetUri, new Uri(TxtAppConnectionMetadataAddress.Text.Trim()), UriComponents.AbsoluteUri, UriFormat.SafeUnescaped, StringComparison.CurrentCulture) != 0 && !ErrorShownOnce)
			{
				ShowTargetUriAlert();
				ErrorShownOnce = true;
				return true;
			}
			PopulateMetadataConnection();
			ODataConnectionSettingsUtil.UpdateODataConnection(metadataConnection);
			return result;
		}
		catch (Exception e)
		{
			BDCAdminHelper.LogException(e, "TA_ManageAppConnectionMetadata.UpdateODataConnection");
			throw;
		}
	}

	private void PopulateMetadataConnection()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		metadataConnection.TargetUri = new Uri(TxtAppConnectionMetadataAddress.Text.Trim());
		if (SameAsServiceUrlRadioButton.Checked)
		{
			metadataConnection.AuthenticationMode = serviceConnection.AuthenticationMode;
			metadataConnection.SsoApplicationId = serviceConnection.SsoApplicationId;
			metadataConnection.UseServiceAuth = true;
			return;
		}
		metadataConnection.UseServiceAuth = false;
		if (DoNotUseAuthRadioButton.Checked)
		{
			metadataConnection.AuthenticationMode = (ODataAuthenticationMode)6;
			metadataConnection.SsoApplicationId = string.Empty;
			return;
		}
		if (UseUsersIdRadioButton.Checked)
		{
			metadataConnection.AuthenticationMode = (ODataAuthenticationMode)0;
			metadataConnection.SsoApplicationId = string.Empty;
			return;
		}
		metadataConnection.SsoApplicationId = TxtAppConnectionOnPremSsoId.Text.Trim();
		if (DdlAuthMode.Enabled)
		{
			if (string.Compare(DdlAuthMode.SelectedValue, "Credentials", StringComparison.OrdinalIgnoreCase) == 0)
			{
				metadataConnection.AuthenticationMode = (ODataAuthenticationMode)2;
			}
			else if (string.Compare(DdlAuthMode.SelectedValue, "WindowsCredentials", StringComparison.OrdinalIgnoreCase) == 0)
			{
				metadataConnection.AuthenticationMode = (ODataAuthenticationMode)3;
			}
			else if (string.Compare(DdlAuthMode.SelectedValue, "DigestCredentials", StringComparison.OrdinalIgnoreCase) == 0)
			{
				metadataConnection.AuthenticationMode = (ODataAuthenticationMode)4;
			}
			else
			{
				metadataConnection.AuthenticationMode = (ODataAuthenticationMode)5;
			}
		}
		else
		{
			metadataConnection.AuthenticationMode = (ODataAuthenticationMode)2;
		}
	}

	private void ShowTargetUriAlert()
	{
		((BaseValidator)(object)UrlChangedAlert).IsValid = false;
		((BaseValidator)(object)UrlChangedAlert).ErrorMessage = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAppConnection_ConfirmServiceAddressChangeReimportModel", new object[1] { string.Empty }));
	}
}
