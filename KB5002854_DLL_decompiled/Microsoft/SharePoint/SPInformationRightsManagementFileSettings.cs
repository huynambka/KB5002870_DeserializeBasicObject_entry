using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "InformationRightsManagementFileSettings", ServerTypeId = "{F920FBE4-9C61-4E05-BB11-702126533CB4}", SampleUrl = "{apiroot}/web/folders/getbyurl({folderrelativeurl})/files/getbyurl({filerelativeurl})/InformationRightsManagementSettings", IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPInformationRightsManagementFileSettings
{
	private SPInformationRightsManagementSettingsCommon settingsCommon;

	[ClientCallable(IsBeta = true)]
	public bool IrmEnabled
	{
		get
		{
			return settingsCommon.IrmEnabled;
		}
		set
		{
			settingsCommon.IrmEnabled = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public string PolicyTitle
	{
		get
		{
			return settingsCommon.PolicyTitle;
		}
		set
		{
			settingsCommon.PolicyTitle = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public string PolicyDescription
	{
		get
		{
			return settingsCommon.PolicyDescription;
		}
		set
		{
			settingsCommon.PolicyDescription = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public bool EnableLicenseCacheExpire
	{
		get
		{
			return settingsCommon.EnableLicenseCacheExpire;
		}
		set
		{
			settingsCommon.EnableLicenseCacheExpire = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public int LicenseCacheExpireDays
	{
		get
		{
			return settingsCommon.LicenseCacheExpireDays;
		}
		set
		{
			settingsCommon.LicenseCacheExpireDays = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public bool DisableDocumentBrowserView
	{
		get
		{
			return settingsCommon.DisableDocumentBrowserView;
		}
		set
		{
			settingsCommon.DisableDocumentBrowserView = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public bool EnableDocumentBrowserPublishingView
	{
		get
		{
			return settingsCommon.EnableDocumentBrowserPublishingView;
		}
		set
		{
			settingsCommon.EnableDocumentBrowserPublishingView = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public bool AllowPrint
	{
		get
		{
			return settingsCommon.AllowPrint;
		}
		set
		{
			settingsCommon.AllowPrint = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public bool AllowScript
	{
		get
		{
			return settingsCommon.AllowScript;
		}
		set
		{
			settingsCommon.AllowScript = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public bool AllowWriteCopy
	{
		get
		{
			return settingsCommon.AllowWriteCopy;
		}
		set
		{
			settingsCommon.AllowWriteCopy = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public bool EnableDocumentAccessExpire
	{
		get
		{
			return settingsCommon.EnableDocumentAccessExpire;
		}
		set
		{
			settingsCommon.EnableDocumentAccessExpire = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public int DocumentAccessExpireDays
	{
		get
		{
			return settingsCommon.DocumentAccessExpireDays;
		}
		set
		{
			settingsCommon.DocumentAccessExpireDays = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public bool EnableGroupProtection
	{
		get
		{
			return settingsCommon.EnableGroupProtection;
		}
		set
		{
			settingsCommon.EnableGroupProtection = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public string GroupName
	{
		get
		{
			return settingsCommon.GroupName;
		}
		set
		{
			settingsCommon.GroupName = value;
		}
	}

	[ClientCallable(IsBeta = true)]
	public string TemplateId
	{
		get
		{
			return settingsCommon.TemplateId;
		}
		set
		{
			settingsCommon.TemplateId = value;
		}
	}

	internal static string SupportedExtensions => SPInformationRightsManagementSettingsCommon.SupportedExtensions;

	public SPInformationRightsManagementFileSettings(SPFile spFile, bool denyUserOverride = false)
	{
		settingsCommon = new SPInformationRightsManagementSettingsCommon(spFile, denyUserOverride);
	}

	private SPInformationRightsManagementFileSettings()
	{
	}

	[ClientCallableMethod(IsBeta = true)]
	public void Reset()
	{
		settingsCommon.Reset();
	}

	[ClientCallable(IsBeta = true)]
	public void Update()
	{
		settingsCommon.Update();
	}

	internal static bool IsFlightingEnabledForUser(Guid tenantId)
	{
		bool result = false;
		try
		{
			result = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPFileIrmSettings, null, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8792009u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "SPInformationRightsManagementFileSettings::IsFlightingEnabledForUser caught an exception checking flight status on tenant: {0}. Exception: {1}", tenantId, ex.ToString());
		}
		return result;
	}

	internal static bool IsFlightingEnabledForPolicy(Guid tenantId)
	{
		bool result = false;
		try
		{
			result = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPDlpIrmSettings, null, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9027789u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "SPInformationRightsManagementFileSettings::IsFlightingEnabledForPolicy caught an exception checking flight status on tenant: {0}. Exception: {1}", tenantId, ex.ToString());
		}
		return result;
	}

	internal static bool IsFlightingEnabledForUsingRMSTemplates(Guid tenantId)
	{
		bool result = false;
		try
		{
			result = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPIrmTemplate, null, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16848205u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "SPInformationRightsManagementFileSettings::IsFlightingEnabledForUsingRMSTemplates caught an exception checking flight status on tenant: {0}. Exception: {1}", tenantId, ex.ToString());
		}
		return result;
	}

	internal static bool IsFlightingEnabledForGettingRMSTemplates(Guid tenantId)
	{
		bool result = false;
		try
		{
			result = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SPIrmGetRMSTemplates, null, tenantId);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16848206u, ULSCat.msoulscat_WSS_IRM, ULSTraceLevel.Unexpected, "SPInformationRightsManagementFileSettings::IsFlightingEnabledForGettingRMSTemplates caught an exception checking flight status on tenant: {0}. Exception: {1}", tenantId, ex.ToString());
		}
		return result;
	}
}
