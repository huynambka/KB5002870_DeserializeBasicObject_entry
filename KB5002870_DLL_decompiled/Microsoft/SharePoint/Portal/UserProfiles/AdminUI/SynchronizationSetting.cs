using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SynchronizationSetting : ProfileAdminPage
{
	protected PageLevelError PageLevelError1;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected InputFormSection SyncEntities;

	protected InputFormSection UseUpscale;

	protected InputFormRadioButton rbSyncUsersAndGroups;

	protected InputFormRadioButton rbSyncUsersOnly;

	protected InputFormRadioButton rbUseExternal;

	protected InputFormRadioButton rbUseADImport;

	protected InputFormCheckBox chkIncludeBDCSync;

	protected InputFormSectionHelpText syncEntities_HelpText4;

	protected InputFormSectionHelpText useUpscale_HelpText4;

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		base.OnInit(e);
	}

	private void InitializeComponent()
	{
		UserProfileApplication currentApplication = ProfileAdminPage.CurrentApplication;
		if (currentApplication.IsUpscaleILMUsed)
		{
			rbUseExternal.Checked = true;
		}
		else if (currentApplication.NoILMUsed)
		{
			rbUseADImport.Checked = true;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		btnOK.Click += ButtonOK_Click;
		btnCancel.Click += ButtonCancel_Click;
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		UserProfileApplication currentApplication = ProfileAdminPage.CurrentApplication;
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		bool noILMUsed = currentApplication.NoILMUsed;
		if (rbUseExternal.Checked)
		{
			currentApplication.IsUpscaleILMUsed = true;
			currentApplication.NoILMUsed = false;
			((SPPersistedObject)currentApplication).Update();
			if (noILMUsed)
			{
				currentApplication.PrepareForFirstFullImport(cleanupDNLookup: true);
			}
			currentApplicationProxy.ClearCachedProfileProperties();
			ProfileAdminPage.RedirectToManageUserProfileServiceApplicationPage();
		}
		else if (rbUseADImport.Checked)
		{
			currentApplication.IsUpscaleILMUsed = false;
			currentApplication.NoILMUsed = true;
			currentApplication.IsUsersOnlyILMImport = false;
			currentApplication.SkipBDCImport = true;
			((SPPersistedObject)currentApplication).Update();
			if (!noILMUsed)
			{
				currentApplication.PrepareForFirstFullImport(cleanupDNLookup: true);
			}
			currentApplicationProxy.ClearCachedProfileProperties();
			ProfileAdminPage.RedirectToManageUserProfileServiceApplicationPage();
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		ProfileAdminPage.RedirectToManageUserProfileServiceApplicationPage();
	}
}
