using System;
using System.Globalization;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class TargetAppGeneralSettingsSection : UserControl
{
	protected EncodedLiteral TicketTimeoutDescription;

	protected TextBox TextBoxSSSAppId;

	protected TextBox TextBoxDisplayName;

	protected TextBox TextBoxContactEmail;

	protected TextBox TextBoxPageUrl;

	protected DropDownList DropDownTargetAppType;

	protected TextBox TextBoxTimeoutValue;

	protected CustomValidator cusValUrlValidator;

	protected InputFormControl TimeoutSection;

	protected InputFormRadioButton RadCredentialPageDefault;

	protected InputFormRadioButton RadCredentialPageCustom;

	protected InputFormRadioButton RadCredentialPageNone;

	private SecureStoreServiceApplicationProxy currentProxy;

	private TargetApplication currentApplication;

	private OneTargetApplicationType[] applicationTypes;

	public SecureStoreServiceApplicationProxy CurrentProxy
	{
		get
		{
			return currentProxy;
		}
		set
		{
			currentProxy = value;
		}
	}

	public AdminMode ControlMode
	{
		get
		{
			return (AdminMode)ViewState["ControlMode"];
		}
		set
		{
			ViewState["ControlMode"] = value;
		}
	}

	public TargetApplication CurrentTargetApplication
	{
		get
		{
			return currentApplication;
		}
		set
		{
			currentApplication = value;
		}
	}

	public TargetApplicationType CurrentApplicationType => (TargetApplicationType)Enum.Parse(typeof(TargetApplicationType), DropDownTargetAppType.SelectedValue);

	private OneTargetApplicationType[] ApplicationTypes
	{
		get
		{
			if (applicationTypes == null)
			{
				if (LobiServerUtils.IsMultiTargetAppTypeDisabledInSSS())
				{
					applicationTypes = new OneTargetApplicationType[1]
					{
						new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_GroupRestrictedType", CultureInfo.CurrentUICulture), (TargetApplicationType)5)
					};
				}
				else
				{
					applicationTypes = new OneTargetApplicationType[6]
					{
						new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_IndividualTicketType", CultureInfo.CurrentUICulture), (TargetApplicationType)2),
						new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_IndividualRestrictedType", CultureInfo.CurrentUICulture), (TargetApplicationType)4),
						new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_IndividualType", CultureInfo.CurrentUICulture), (TargetApplicationType)0),
						new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_GroupTicketType", CultureInfo.CurrentUICulture), (TargetApplicationType)3),
						new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_GroupRestrictedType", CultureInfo.CurrentUICulture), (TargetApplicationType)5),
						new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_GroupType", CultureInfo.CurrentUICulture), (TargetApplicationType)1)
					};
				}
			}
			return applicationTypes;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		base.OnLoad(e);
		if (LobiServerUtils.IsCustomPageForCredDisabledInSSS())
		{
			((Control)(object)RadCredentialPageDefault).Visible = false;
			((Control)(object)RadCredentialPageCustom).Visible = false;
			((Control)(object)RadCredentialPageNone).Visible = false;
		}
		if (!Page.IsPostBack)
		{
			Page.Form.DefaultFocus = TextBoxSSSAppId.UniqueID;
			if (ControlMode != AdminMode.Create)
			{
				TextBoxSSSAppId.Enabled = false;
				TextBoxDisplayName.Focus();
				DropDownTargetAppType.Enabled = false;
				try
				{
					TextBoxSSSAppId.Text = CurrentTargetApplication.ApplicationId;
					TextBoxDisplayName.Text = CurrentTargetApplication.FriendlyName;
					TextBoxContactEmail.Text = CurrentTargetApplication.ContactEmail;
					if (SSSAdminHelper.IsIndividualType(CurrentTargetApplication.Type))
					{
						if (CurrentTargetApplication.CredentialManagementUrl != null)
						{
							if (SSSAdminHelper.IsDefaultCredentialPage(CurrentTargetApplication.CredentialManagementUrl, CurrentTargetApplication.ApplicationId))
							{
								((CheckBox)(object)RadCredentialPageDefault).Checked = true;
							}
							else
							{
								((CheckBox)(object)RadCredentialPageCustom).Checked = true;
								TextBoxPageUrl.Text = CurrentTargetApplication.CredentialManagementUrl.ToString();
							}
						}
						else
						{
							((CheckBox)(object)RadCredentialPageNone).Checked = true;
						}
					}
					else
					{
						((WebControl)(object)RadCredentialPageDefault).Enabled = false;
						((CheckBox)(object)RadCredentialPageDefault).Checked = false;
						if (CurrentTargetApplication.CredentialManagementUrl != null)
						{
							((CheckBox)(object)RadCredentialPageCustom).Checked = true;
							TextBoxPageUrl.Text = CurrentTargetApplication.CredentialManagementUrl.ToString();
						}
						else
						{
							((CheckBox)(object)RadCredentialPageNone).Checked = true;
						}
					}
					OneTargetApplicationType applicationTypeForUI = SSSAdminHelper.GetApplicationTypeForUI(CurrentTargetApplication.Type);
					if (applicationTypeForUI == null)
					{
						throw new InvalidOperationException(Resources.ResourceManager.GetString("SSSAdmin_InvalidTargetApplicationType", CultureInfo.CurrentUICulture));
					}
					DropDownTargetAppType.Items.Add(new ListItem(applicationTypeForUI.displayName, ((object)applicationTypeForUI.appType).ToString()));
					if (CurrentTargetApplication.IsTicketingEnabled())
					{
						TextBoxTimeoutValue.Text = CurrentTargetApplication.TicketTimeout.ToString(CultureInfo.InvariantCulture);
						return;
					}
					((Control)(object)TimeoutSection).Visible = false;
					((Control)(object)TicketTimeoutDescription).Visible = false;
					return;
				}
				catch (FaultException)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to retrieve Target Application " + CurrentTargetApplication.ApplicationId);
					throw;
				}
				catch (SecurityNegotiationException)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "The current user does not have rights to access secure store target application " + CurrentTargetApplication.ApplicationId);
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
					return;
				}
			}
			OneTargetApplicationType[] array = ApplicationTypes;
			foreach (OneTargetApplicationType oneTargetApplicationType in array)
			{
				DropDownTargetAppType.Items.Add(new ListItem(oneTargetApplicationType.displayName, ((object)oneTargetApplicationType.appType).ToString()));
			}
			if (!LobiServerUtils.IsMultiTargetAppTypeDisabledInSSS())
			{
				DropDownTargetAppType.SelectedValue = ((object)(TargetApplicationType)0).ToString();
			}
			else
			{
				DropDownTargetAppType.SelectedValue = ((object)(TargetApplicationType)5).ToString();
				DropDownTargetAppType.Enabled = false;
			}
			((CheckBox)(object)RadCredentialPageDefault).Checked = true;
			cusValUrlValidator.Enabled = ((CheckBox)(object)RadCredentialPageCustom).Checked;
			((Control)(object)TimeoutSection).Visible = false;
			((Control)(object)TicketTimeoutDescription).Visible = false;
			TextBoxSSSAppId.Focus();
		}
		else
		{
			cusValUrlValidator.Enabled = ((CheckBox)(object)RadCredentialPageCustom).Checked;
		}
	}

	public TargetApplication GetTargetApplication(out string errorMessage)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		errorMessage = string.Empty;
		try
		{
			if (ControlMode == AdminMode.Create)
			{
				string text = TextBoxSSSAppId.Text.Trim();
				try
				{
					TargetApplication application = CurrentProxy.GetApplication(text);
					if (application != null)
					{
						errorMessage = string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_DuplicateTargetApplicateId", CultureInfo.CurrentUICulture), new object[1] { text });
						return null;
					}
				}
				catch (SecureStoreTargetApplicationNotFoundException)
				{
				}
				catch (SecureStoreException)
				{
					SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
					if ((SPPersistedObject)null != (SPPersistedObject)(object)local && local.CurrentUserIsDelegatedAdministrator())
					{
						errorMessage = string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_DuplicateTargetApplicateId", CultureInfo.CurrentUICulture), new object[1] { text });
						return null;
					}
					throw;
				}
			}
			TargetApplicationType val = (TargetApplicationType)Enum.Parse(typeof(TargetApplicationType), DropDownTargetAppType.SelectedValue, ignoreCase: true);
			bool flag = SSSAdminHelper.IsTicketingType(val);
			int num = 0;
			if (flag)
			{
				num = int.Parse(TextBoxTimeoutValue.Text, CultureInfo.InvariantCulture);
			}
			Uri uri = null;
			if (((CheckBox)(object)RadCredentialPageDefault).Checked)
			{
				uri = SSSAdminHelper.GenerateDefaultCredentialPageUrl(TextBoxSSSAppId.Text.Trim());
			}
			else if (((CheckBox)(object)RadCredentialPageCustom).Checked)
			{
				uri = new Uri(TextBoxPageUrl.Text.Trim(), UriKind.RelativeOrAbsolute);
			}
			return new TargetApplication(TextBoxSSSAppId.Text.Trim(), TextBoxDisplayName.Text.Trim(), TextBoxContactEmail.Text.Trim(), num, val, uri);
		}
		catch (ArgumentException ex3)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Failed to create a Target Application.");
			errorMessage = ex3.Message;
		}
		catch (SecurityNegotiationException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "The current user does not have the corresponding access right for secure store service application."));
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		return null;
	}

	protected void OnApplicationTypeChange(object sender, EventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		TargetApplicationType val = (TargetApplicationType)Enum.Parse(typeof(TargetApplicationType), DropDownTargetAppType.SelectedValue);
		if ((int)val != 2 && (int)val != 3)
		{
			((Control)(object)TimeoutSection).Visible = false;
			((Control)(object)TicketTimeoutDescription).Visible = false;
		}
		else
		{
			((Control)(object)TimeoutSection).Visible = true;
			((Control)(object)TicketTimeoutDescription).Visible = true;
			if (string.IsNullOrEmpty(TextBoxTimeoutValue.Text))
			{
				TextBoxTimeoutValue.Text = SPHttpUtility.NoEncode("2");
			}
		}
		bool flag = SSSAdminHelper.IsIndividualType(val);
		((WebControl)(object)RadCredentialPageDefault).Enabled = flag;
		if (flag)
		{
			((CheckBox)(object)RadCredentialPageDefault).Checked = true;
			((CheckBox)(object)RadCredentialPageCustom).Checked = false;
			((CheckBox)(object)RadCredentialPageNone).Checked = false;
		}
		else
		{
			((CheckBox)(object)RadCredentialPageDefault).Checked = false;
			((CheckBox)(object)RadCredentialPageCustom).Checked = false;
			((CheckBox)(object)RadCredentialPageNone).Checked = true;
		}
	}

	protected void CusVal_ContactEmail(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		e.IsValid = true;
		try
		{
			TargetApplication.ValidateContactEmail(TextBoxContactEmail.Text.Trim(), false);
		}
		catch (ArgumentException)
		{
			e.IsValid = false;
		}
	}

	protected void CusVal_UrlValidator(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (string.IsNullOrEmpty(TextBoxPageUrl.Text))
		{
			e.IsValid = false;
			return;
		}
		string text = TextBoxPageUrl.Text.Trim();
		e.IsValid = SPUrlUtility.IsUrlFull(text) || SPUrlUtility.IsUrlRelative(text);
	}

	public static bool IsMultiTargetAppTypeDisabledInSSS()
	{
		return LobiServerUtils.IsMultiTargetAppTypeDisabledInSSS();
	}

	public static bool IsCustomPageForCredDisabledInSSS()
	{
		return LobiServerUtils.IsCustomPageForCredDisabledInSSS();
	}
}
