using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

public class AddAppConnection : TenantAdminPageBase
{
	protected TextBox TxtAppConnectionTitle;

	protected TextBox TxtAppConnectionServiceAddress;

	protected TextBox TxtAppConnectionOnPremSsoId;

	protected TextBox TxtAppConnectionCustExtProviderId;

	protected TextBox TxtAppConnectionInternetFacingURL;

	protected TextBox TxtAppConnectionClientCertificate;

	protected RadioButton UseUsersIdRadioButton;

	protected RadioButton UseOnPremCredRadioButton;

	protected RadioButton DoNotUseAuthRadioButton;

	protected RadioButton UseCustomExtProviderRadioButton;

	protected DropDownList DdlAuthMode;

	protected Button BtnAddAppConnection;

	protected InputFormSection idCustExtProviderAuthDescSection;

	protected InputFormSection idOnPremCredAuthDescSection;

	protected InputFormSection idInternetFacingUrlDescSection;

	protected InputFormSection idClientCertificateDescSection;

	protected InputFormSection idTitleDescSection;

	protected InputFormSection idServiceAddrDescSection;

	protected InputFormSection idSingleSignInDescSection;

	protected InputFormControl idCustExtProviderAuthDescSectionLabel;

	protected InputFormControl idOnPremCredAuthDescSectionLabel;

	protected EncodedLiteral idAddAppConnectionTitle;

	private ODataConnectionSettings serviceConnection;

	private ODataConnectionSettings metadataConnection;

	private bool isCreateForm;

	private bool? isOnPremForm;

	protected InputFormRequiredFieldValidator ReqValTxtAppConnectionCustExtProviderId;

	protected InputFormRequiredFieldValidator ReqValTxtAppConnectionOnPremSsoId;

	protected InputFormRequiredFieldValidator ReqValTxtAppConnectionInternetFacingURL;

	protected InputFormCustomValidator UrlValidatorServiceAddress;

	protected InputFormCustomValidator UrlValidatorInternetFacingURL;

	protected InputFormCustomValidator TitleValidatorAppConnection;

	protected InputFormCustomValidator UrlChangedAlert;

	private bool ServiceConnectionTargetUriChanged;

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

	protected virtual void ValidateUrl(object sender, ServerValidateEventArgs e)
	{
		string error = string.Empty;
		bool isValid = false;
		string urlFormat = e.Value.Trim();
		BDCAdminHelper.ValidateInputUrl(urlFormat, out isValid, out error);
		e.IsValid = isValid;
		InputFormCustomValidator val = (InputFormCustomValidator)((sender is InputFormCustomValidator) ? sender : null);
		if (val != null)
		{
			((BaseValidator)(object)val).ErrorMessage = error;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Name");
		isCreateForm = string.IsNullOrEmpty(value);
		if (!IsOnPremForm)
		{
			DisableOnPremOnlySections();
			ReplaceOnlineLabelText();
		}
		else
		{
			DisplayRadioToolTips();
		}
		if (isCreateForm)
		{
			TxtAppConnectionTitle.Focus();
			if (!((Page)(object)this).IsPostBack)
			{
				DisableOnPremAuthSection(disable: true);
				DisableCustExtProviderAuthSection(disable: true);
				UseUsersIdRadioButton.Checked = true;
			}
			return;
		}
		if (!((Page)(object)this).IsPostBack)
		{
			PopulateValuesInForm(value);
			if (string.IsNullOrEmpty(serviceConnection.SsoApplicationId))
			{
				DisableOnPremAuthSection(disable: true);
			}
			if (string.IsNullOrEmpty(serviceConnection.ExtensionProvider))
			{
				DisableCustExtProviderAuthSection(disable: true);
			}
		}
		TxtAppConnectionTitle.Enabled = false;
		TxtAppConnectionServiceAddress.Focus();
		BtnAddAppConnection.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAppConnection_UpdateBtn_Text", new object[0]));
		((Literal)(object)idAddAppConnectionTitle).Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAppConnection_PageTitle_Properties", new object[0]));
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		bool flag = false;
		if (((Page)(object)this).IsValid && ((!isCreateForm) ? UpdateODataConnection() : CreateODataConnection()))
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
			DisableCustExtProviderAuthSection(disable: true);
		}
		else if (UseCustomExtProviderRadioButton.Checked)
		{
			DisableOnPremAuthSection(disable: true);
			DisableCustExtProviderAuthSection(disable: false);
		}
		else
		{
			DisableOnPremAuthSection(disable: true);
			DisableCustExtProviderAuthSection(disable: true);
		}
	}

	private void ReplaceOnlineLabelText()
	{
		UseOnPremCredRadioButton.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_UseOnlineCred", new object[0]));
		idServiceAddrDescSection.Description = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAppConnection_ServiceAddress_desc_online", new object[0]));
		TxtAppConnectionOnPremSsoId.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_Txt_OnPremSsoId_online", new object[0]));
	}

	private void DisplayRadioToolTips()
	{
		DoNotUseAuthRadioButton.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_DoNotUseAuth_title", new object[0]));
		UseUsersIdRadioButton.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAppConnection_UseUsersId_title", new object[0]));
		UseOnPremCredRadioButton.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_UseOnPremCred_title", new object[0]));
		UseCustomExtProviderRadioButton.ToolTip = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AppConnection_UseCustomExtProvider_title", new object[0]));
	}

	private void DisableOnPremOnlySections()
	{
		((Control)(object)idInternetFacingUrlDescSection).Visible = false;
		((WebControl)(object)ReqValTxtAppConnectionInternetFacingURL).Enabled = false;
		((WebControl)(object)UrlValidatorInternetFacingURL).Enabled = false;
		((Control)(object)idClientCertificateDescSection).Visible = false;
	}

	private void DisableOnPremAuthSection(bool disable)
	{
		((Control)(object)idOnPremCredAuthDescSection).Visible = !disable;
		((WebControl)(object)ReqValTxtAppConnectionOnPremSsoId).Enabled = !disable;
	}

	private void DisableCustExtProviderAuthSection(bool disable)
	{
		((Control)(object)idCustExtProviderAuthDescSection).Visible = !disable;
		((WebControl)(object)ReqValTxtAppConnectionCustExtProviderId).Enabled = !disable;
	}

	private void PopulateValuesInForm(string name)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected I4, but got Unknown
		try
		{
			serviceConnection = ODataConnectionSettingsUtil.GetODataConnectionSettings(name);
			if (serviceConnection == null)
			{
				return;
			}
			TxtAppConnectionTitle.Text = serviceConnection.Name;
			TxtAppConnectionServiceAddress.Text = SPHttpUtility.NoEncode((object)serviceConnection.TargetUri);
			if (IsOnPremForm)
			{
				TxtAppConnectionInternetFacingURL.Text = SPHttpUtility.NoEncode((object)serviceConnection.ProxyUri);
				TxtAppConnectionClientCertificate.Text = ((serviceConnection.ProxySsoApplicationId != null) ? serviceConnection.ProxySsoApplicationId : string.Empty);
			}
			ODataAuthenticationMode authenticationMode = serviceConnection.AuthenticationMode;
			switch ((int)authenticationMode)
			{
			case 0:
				UseUsersIdRadioButton.Checked = true;
				break;
			case 6:
				if (string.IsNullOrEmpty(serviceConnection.ExtensionProvider))
				{
					DoNotUseAuthRadioButton.Checked = true;
					break;
				}
				UseCustomExtProviderRadioButton.Checked = true;
				TxtAppConnectionCustExtProviderId.Text = serviceConnection.ExtensionProvider;
				break;
			case 2:
				UseOnPremCredRadioButton.Checked = true;
				TxtAppConnectionOnPremSsoId.Text = serviceConnection.SsoApplicationId;
				DdlAuthMode.SelectedValue = "Credentials";
				break;
			case 3:
				UseOnPremCredRadioButton.Checked = true;
				TxtAppConnectionOnPremSsoId.Text = serviceConnection.SsoApplicationId;
				DdlAuthMode.SelectedValue = "WindowsCredentials";
				break;
			case 4:
				UseOnPremCredRadioButton.Checked = true;
				TxtAppConnectionOnPremSsoId.Text = serviceConnection.SsoApplicationId;
				DdlAuthMode.SelectedValue = "DigestCredentials";
				break;
			case 5:
				UseOnPremCredRadioButton.Checked = true;
				TxtAppConnectionOnPremSsoId.Text = serviceConnection.SsoApplicationId;
				DdlAuthMode.SelectedValue = "ClientCertificate";
				break;
			case 1:
				break;
			}
		}
		catch (Exception e)
		{
			BDCAdminHelper.LogException(e, "TA_AddAppConnection.PopulateValuesInForm");
			throw;
		}
	}

	private bool CreateODataConnection()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_003f: Expected O, but got Unknown
		bool flag = false;
		serviceConnection = new ODataConnectionSettings();
		metadataConnection = new ODataConnectionSettings();
		PopulateServiceConnection();
		PopulateMetadataConnection();
		try
		{
			ODataConnectionSettingsUtil.CreateODataConnection(serviceConnection);
			ODataConnectionSettingsUtil.CreateODataConnection(metadataConnection);
			return true;
		}
		catch (SecureStoreConnectionSettingsAlreadyExistException ex)
		{
			SecureStoreConnectionSettingsAlreadyExistException ex2 = ex;
			string errorMessage = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAppConnection_ConnectionWithSameNameExist", new object[0]));
			((BaseValidator)(object)TitleValidatorAppConnection).ErrorMessage = errorMessage;
			((BaseValidator)(object)TitleValidatorAppConnection).IsValid = false;
			ULS.SendTraceTag(1705304u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)100, ((Exception)(object)ex2).Message);
			return false;
		}
	}

	private bool UpdateODataConnection()
	{
		bool flag = false;
		serviceConnection = ODataConnectionSettingsUtil.GetODataConnectionSettings(TxtAppConnectionTitle.Text.Trim());
		metadataConnection = ODataConnectionSettingsUtil.GetMetadataConnectionSettings(serviceConnection.Name);
		try
		{
			if (!UpdateServiceConnection())
			{
				return false;
			}
			if (!IsOnPremForm && !metadataConnection.UseServiceAuth)
			{
				return true;
			}
			UpdateMetadataConnection();
			return true;
		}
		catch (Exception e)
		{
			BDCAdminHelper.LogException(e, "TA_AddAppConnection.UpdateODataConnection");
			throw;
		}
	}

	private bool UpdateServiceConnection()
	{
		ServiceConnectionTargetUriChanged = CompareUri(serviceConnection.TargetUri, new Uri(TxtAppConnectionServiceAddress.Text.Trim()));
		if (ServiceConnectionTargetUriChanged && !ErrorShownOnce)
		{
			ShowTargetUriAlert();
			ErrorShownOnce = true;
			return false;
		}
		PopulateServiceConnection();
		ODataConnectionSettingsUtil.UpdateODataConnection(serviceConnection);
		return true;
	}

	private void UpdateMetadataConnection()
	{
		PopulateMetadataConnection();
		ODataConnectionSettingsUtil.UpdateODataConnection(metadataConnection);
	}

	private bool MetadataTargetUriIsCustomized()
	{
		Uri uri = new Uri(SPUrlUtility.CombineUrl(serviceConnection.TargetUri.OriginalString, "$metadata"));
		return CompareUri(uri, metadataConnection.TargetUri);
	}

	private bool CompareUri(Uri uri1, Uri uri2)
	{
		if (Uri.Compare(uri1, uri2, UriComponents.AbsoluteUri, UriFormat.SafeUnescaped, StringComparison.CurrentCulture) != 0)
		{
			return true;
		}
		return false;
	}

	private void ShowTargetUriAlert()
	{
		((BaseValidator)(object)UrlChangedAlert).IsValid = false;
		string text = string.Empty;
		if (MetadataTargetUriIsCustomized())
		{
			text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAppConnection_ConfirmServiceAddressChange", new object[0]));
		}
		((BaseValidator)(object)UrlChangedAlert).ErrorMessage = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "AddAppConnection_ConfirmServiceAddressChangeReimportModel", new object[1] { text }));
	}

	private void PopulateServiceConnection()
	{
		serviceConnection.TargetUri = new Uri(TxtAppConnectionServiceAddress.Text.Trim());
		serviceConnection.SsoApplicationId = string.Empty;
		serviceConnection.ExtensionProvider = string.Empty;
		if (isCreateForm)
		{
			serviceConnection.ConnectThroughHybridProxy = IsOnPremForm;
			serviceConnection.Name = TxtAppConnectionTitle.Text.Trim();
			serviceConnection.ConnectionType = (ConnectionSettingsType)1;
			serviceConnection.SsoProviderImplementationId = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
		}
		if (IsOnPremForm)
		{
			serviceConnection.ProxyUri = new Uri(TxtAppConnectionInternetFacingURL.Text.Trim());
			serviceConnection.ProxySsoApplicationId = (string.IsNullOrEmpty(TxtAppConnectionClientCertificate.Text.Trim()) ? null : TxtAppConnectionClientCertificate.Text.Trim());
			serviceConnection.ConnectThroughHybridProxy = true;
			if (UseUsersIdRadioButton.Checked)
			{
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)0;
				return;
			}
			if (DoNotUseAuthRadioButton.Checked)
			{
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)6;
				return;
			}
			if (UseCustomExtProviderRadioButton.Checked)
			{
				serviceConnection.ExtensionProvider = TxtAppConnectionCustExtProviderId.Text.Trim();
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)6;
				return;
			}
			serviceConnection.SsoApplicationId = TxtAppConnectionOnPremSsoId.Text.Trim();
			if (string.Compare(DdlAuthMode.SelectedValue, "Credentials", StringComparison.OrdinalIgnoreCase) == 0)
			{
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)2;
			}
			else if (string.Compare(DdlAuthMode.SelectedValue, "WindowsCredentials", StringComparison.OrdinalIgnoreCase) == 0)
			{
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)3;
			}
			else if (string.Compare(DdlAuthMode.SelectedValue, "DigestCredentials", StringComparison.OrdinalIgnoreCase) == 0)
			{
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)4;
			}
			else
			{
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)5;
			}
		}
		else
		{
			serviceConnection.ConnectThroughHybridProxy = false;
			if (UseUsersIdRadioButton.Checked)
			{
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)0;
			}
			else if (DoNotUseAuthRadioButton.Checked)
			{
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)6;
			}
			else if (UseCustomExtProviderRadioButton.Checked)
			{
				serviceConnection.ExtensionProvider = TxtAppConnectionCustExtProviderId.Text.Trim();
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)6;
			}
			else
			{
				serviceConnection.AuthenticationMode = (ODataAuthenticationMode)2;
				serviceConnection.SsoApplicationId = TxtAppConnectionOnPremSsoId.Text.Trim();
			}
		}
	}

	private void PopulateMetadataConnection()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (serviceConnection != null)
		{
			if (isCreateForm)
			{
				metadataConnection.ConnectionType = (ConnectionSettingsType)2;
				metadataConnection.Name = serviceConnection.Name + "-Metadata";
				metadataConnection.SsoProviderImplementationId = "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider, Microsoft.Office.SecureStoreService, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
				metadataConnection.ParentName = serviceConnection.Name;
				metadataConnection.UseServiceAuth = true;
				metadataConnection.TargetUri = new Uri(SPUrlUtility.CombineUrl(serviceConnection.TargetUri.OriginalString, "$metadata"));
			}
			else if (ServiceConnectionTargetUriChanged)
			{
				metadataConnection.TargetUri = new Uri(SPUrlUtility.CombineUrl(serviceConnection.TargetUri.OriginalString, "$metadata"));
			}
			if (metadataConnection.UseServiceAuth)
			{
				metadataConnection.SsoApplicationId = serviceConnection.SsoApplicationId;
				metadataConnection.ExtensionProvider = serviceConnection.ExtensionProvider;
				metadataConnection.AuthenticationMode = serviceConnection.AuthenticationMode;
			}
			if (IsOnPremForm)
			{
				metadataConnection.ProxyUri = serviceConnection.ProxyUri;
				metadataConnection.ProxySsoApplicationId = serviceConnection.ProxySsoApplicationId;
				metadataConnection.ConnectThroughHybridProxy = true;
			}
			else
			{
				metadataConnection.ConnectThroughHybridProxy = false;
			}
		}
	}
}
