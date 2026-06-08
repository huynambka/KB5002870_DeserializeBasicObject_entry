using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "EffectiveInformationRightsManagementSettings", ServerTypeId = "{7763BD9A-B98E-491D-82A8-252CBF76C64E}", IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPEffectiveInformationRightsManagementSettings
{
	private SPInformationRightsManagementSettingsCommon settingsCommon;

	[ClientCallable(IsBeta = true)]
	public bool IrmEnabled => settingsCommon.IrmEnabled;

	[ClientCallable(IsBeta = true)]
	public SPEffectiveInformationRightsManagementSettingsSource SettingSource => settingsCommon.SettingSource;

	[ClientCallable(IsBeta = true)]
	public string PolicyTitle => settingsCommon.PolicyTitle;

	[ClientCallable(IsBeta = true)]
	public string PolicyDescription => settingsCommon.PolicyDescription;

	[ClientCallable(IsBeta = true)]
	public bool EnableLicenseCacheExpire => settingsCommon.EnableLicenseCacheExpire;

	[ClientCallable(IsBeta = true)]
	public int LicenseCacheExpireDays => settingsCommon.LicenseCacheExpireDays;

	[ClientCallable(IsBeta = true)]
	public bool DisableDocumentBrowserView => settingsCommon.DisableDocumentBrowserView;

	[ClientCallable(IsBeta = true)]
	public bool EnableDocumentBrowserPublishingView => settingsCommon.EnableDocumentBrowserPublishingView;

	[ClientCallable(IsBeta = true)]
	public bool AllowPrint => settingsCommon.AllowPrint;

	[ClientCallable(IsBeta = true)]
	public bool AllowScript => settingsCommon.AllowScript;

	[ClientCallable(IsBeta = true)]
	public bool AllowWriteCopy => settingsCommon.AllowWriteCopy;

	[ClientCallable(IsBeta = true)]
	public bool EnableDocumentAccessExpire => settingsCommon.EnableDocumentAccessExpire;

	[ClientCallable(IsBeta = true)]
	public int DocumentAccessExpireDays => settingsCommon.DocumentAccessExpireDays;

	[ClientCallable(IsBeta = true)]
	public bool EnableGroupProtection => settingsCommon.EnableGroupProtection;

	[ClientCallable(IsBeta = true)]
	public string GroupName => settingsCommon.GroupName;

	[ClientCallable(IsBeta = true)]
	public DateTime DocumentLibraryProtectionExpireDate
	{
		get
		{
			if (settingsCommon.SettingSource == SPEffectiveInformationRightsManagementSettingsSource.List)
			{
				return settingsCommon.DocumentLibraryProtectionExpireDate;
			}
			return default(DateTime);
		}
	}

	[ClientCallable(IsBeta = true)]
	public string TemplateId => settingsCommon.TemplateId;

	internal int PolicySettingsVersion => settingsCommon.PolicySettingsVersion;

	internal SPEffectiveInformationRightsManagementSettings(SPList spList)
	{
		settingsCommon = new SPInformationRightsManagementSettingsCommon(spList);
	}

	internal SPEffectiveInformationRightsManagementSettings(SPFile spFile, bool getDlpSettings = false)
	{
		settingsCommon = new SPInformationRightsManagementSettingsCommon(spFile, getDlpSettings);
	}

	private SPEffectiveInformationRightsManagementSettings()
	{
	}
}
