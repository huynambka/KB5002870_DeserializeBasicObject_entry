using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProfileSynchronizationServiceProvisionPage : ProfileAdminPage
{
	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected InputFormDropDownList drpChooseUPA;

	protected InputFormSectionHelpText existingUPAHasSyncService;

	protected InputFormTextBox txtboxUsername;

	protected InputFormTextBox txtboxPassword;

	protected InputFormTextBox txtboxConfirmPassword;

	protected PageLevelError PageLevelError;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		btnOK.Click += ButtonOK_Click;
		btnCancel.Click += ButtonCancel_Click;
		drpChooseUPA.SelectedIndexChanged += UPASelectionChanged;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		try
		{
			base.OnInit(e);
		}
		catch (UserProfileApplicationNotAvailableException)
		{
		}
	}

	private void InitializeComponent()
	{
		_FillAvailableUserProfileApplicationsDropDown();
	}

	private bool _FillAvailableUserProfileApplicationsDropDown()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return false;
		}
		Microsoft.Office.Server.Administration.UserProfileService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			return false;
		}
		foreach (UserProfileApplication item2 in (SPPersistedObjectCollection<UserProfileApplication>)(object)value.Applications)
		{
			if ((int)item2.Status == 0)
			{
				ListItem item = new ListItem(((SPPersistedObject)item2).DisplayName, ((SPPersistedObject)item2).Name);
				drpChooseUPA.Items.Add(item);
			}
		}
		existingUPAHasSyncService.Visible = false;
		OnNewUPASelected();
		return drpChooseUPA.Items.Count > 0;
	}

	private UserProfileApplication FindSelectedUserProfileApplication()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		string selectedValue = drpChooseUPA.SelectedValue;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return null;
		}
		Microsoft.Office.Server.Administration.UserProfileService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<Microsoft.Office.Server.Administration.UserProfileService>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			return null;
		}
		foreach (UserProfileApplication item in (SPPersistedObjectCollection<UserProfileApplication>)(object)value.Applications)
		{
			if ((int)item.Status == 0 && ((SPPersistedObject)item).DisplayName.Equals(selectedValue, StringComparison.CurrentCulture))
			{
				return item;
			}
		}
		return null;
	}

	private static ProfileSynchronizationServiceInstance FindSelectedProfileSynchronizationServiceInstance(ref Guid guidProfileSyncInstanceId)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			return null;
		}
		ProfileSynchronizationServiceInstance result = null;
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(HttpContext.Current.Request, "ProfileSynchronizationServiceInstanceId");
		if (string.IsNullOrEmpty(valueCheckType))
		{
			return result;
		}
		guidProfileSyncInstanceId = new Guid(valueCheckType);
		ProfileSynchronizationService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<ProfileSynchronizationService>("FIMSynchronizationService");
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			return result;
		}
		foreach (ProfileSynchronizationServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)value).Instances)
		{
			if (((SPPersistedObject)item).Id == guidProfileSyncInstanceId)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	private void UPASelectionChanged(object sender, EventArgs e)
	{
		OnNewUPASelected();
	}

	private void OnNewUPASelected()
	{
		UserProfileApplication userProfileApplication = FindSelectedUserProfileApplication();
		if ((SPPersistedObject)(object)userProfileApplication == (SPPersistedObject)null)
		{
			PageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)8047);
			return;
		}
		if (userProfileApplication.IsUpscaleILMUsed)
		{
			PageLevelError.ErrorTextLocId = (LocStringId)3570;
			return;
		}
		if (userProfileApplication.NoILMUsed)
		{
			PageLevelError.ErrorTextLocId = (LocStringId)3569;
			return;
		}
		Guid guidProfileSyncInstanceId = Guid.Empty;
		ProfileSynchronizationServiceInstance profileSynchronizationServiceInstance = FindSelectedProfileSynchronizationServiceInstance(ref guidProfileSyncInstanceId);
		if (!((SPPersistedObject)(object)profileSynchronizationServiceInstance == (SPPersistedObject)null))
		{
			if (string.IsNullOrEmpty(userProfileApplication.ILMMachineName) || userProfileApplication.ILMMachineName.Equals(((SPServiceInstance)profileSynchronizationServiceInstance).Server.Address))
			{
				existingUPAHasSyncService.Visible = false;
			}
			else
			{
				existingUPAHasSyncService.Visible = true;
			}
			txtboxUsername.Text = ((SPWindowsService)((SPPersistedObject)userProfileApplication).Farm.TimerService).ProcessIdentity.Username;
			txtboxUsername.Enabled = false;
		}
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		UserProfileApplication userProfileApplication = FindSelectedUserProfileApplication();
		if ((SPPersistedObject)(object)userProfileApplication == (SPPersistedObject)null)
		{
			PageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)8047);
			return;
		}
		if (userProfileApplication.IsUpscaleILMUsed)
		{
			PageLevelError.ErrorTextLocId = (LocStringId)3570;
			return;
		}
		if (userProfileApplication.NoILMUsed)
		{
			PageLevelError.ErrorTextLocId = (LocStringId)3569;
			return;
		}
		if (string.IsNullOrEmpty(txtboxUsername.Text))
		{
			PageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)3685);
			return;
		}
		if (string.IsNullOrEmpty(txtboxPassword.Text))
		{
			PageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)3686);
			return;
		}
		if (txtboxPassword.Text != txtboxConfirmPassword.Text)
		{
			PageLevelError.ErrorText = StringResourceManager.GetString((LocStringId)3684);
			return;
		}
		string text = txtboxUsername.Text;
		string text2 = txtboxPassword.Text;
		Guid guidProfileSyncInstanceId = Guid.Empty;
		ProfileSynchronizationServiceInstance profileSynchronizationServiceInstance = FindSelectedProfileSynchronizationServiceInstance(ref guidProfileSyncInstanceId);
		if ((SPPersistedObject)(object)profileSynchronizationServiceInstance == (SPPersistedObject)null)
		{
			return;
		}
		((SPPersistedObject)profileSynchronizationServiceInstance).Status = (SPObjectStatus)4;
		profileSynchronizationServiceInstance.IsProvisioned = false;
		profileSynchronizationServiceInstance.UserProfileApplicationGuid = ((SPPersistedObject)userProfileApplication).Id;
		((SPPersistedObject)profileSynchronizationServiceInstance).Update();
		try
		{
			userProfileApplication.SetSynchronizationMachine(((SPServiceInstance)profileSynchronizationServiceInstance).Server.Address, guidProfileSyncInstanceId, text, text2);
		}
		catch (Exception ex)
		{
			profileSynchronizationServiceInstance = ((SPPersistedObject)profileSynchronizationServiceInstance).Clone() as ProfileSynchronizationServiceInstance;
			((SPPersistedObject)profileSynchronizationServiceInstance).Status = (SPObjectStatus)1;
			profileSynchronizationServiceInstance.IsProvisioned = false;
			((SPPersistedObject)profileSynchronizationServiceInstance).Update();
			if (ex is InvalidOperationException)
			{
				PageLevelError.ErrorText = ex.Message;
				return;
			}
			throw;
		}
		RedirectToServersPage();
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		Guid guidProfileSyncInstanceId = Guid.Empty;
		ProfileSynchronizationServiceInstance profileSynchronizationServiceInstance = FindSelectedProfileSynchronizationServiceInstance(ref guidProfileSyncInstanceId);
		if (!((SPPersistedObject)(object)profileSynchronizationServiceInstance == (SPPersistedObject)null))
		{
			((SPPersistedObject)profileSynchronizationServiceInstance).Status = (SPObjectStatus)1;
			profileSynchronizationServiceInstance.IsProvisioned = false;
			((SPPersistedObject)profileSynchronizationServiceInstance).Update();
			RedirectToServersPage();
		}
	}

	private static void RedirectToServersPage()
	{
		string text = "Server.aspx?ServerId=";
		Guid guidProfileSyncInstanceId = Guid.Empty;
		ProfileSynchronizationServiceInstance profileSynchronizationServiceInstance = FindSelectedProfileSynchronizationServiceInstance(ref guidProfileSyncInstanceId);
		if ((SPPersistedObject)(object)profileSynchronizationServiceInstance != (SPPersistedObject)null)
		{
			string text2 = ((SPPersistedObject)((SPServiceInstance)profileSynchronizationServiceInstance).Server).Id.ToString();
			text += text2;
		}
		SPUtility.Redirect(ResourceFilePath.StsGlobalAdminPageUrl(text), (SPRedirectFlags)64, HttpContext.Current);
	}
}
