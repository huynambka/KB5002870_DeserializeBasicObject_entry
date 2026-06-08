using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "InformationRightsManagementSettings", ServerTypeId = "{DC0556DE-B544-4702-B2DC-9886AC31B25F}", SampleUrl = "{apiroot}/web/lists({listid})/InformationRightsManagementSettings")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPInformationRightsManagementSettings
{
	private SPInformationRightsManagementSettingsCommon settingsCommon;

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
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

	[ClientCallable]
	public DateTime DocumentLibraryProtectionExpireDate
	{
		get
		{
			return settingsCommon.DocumentLibraryProtectionExpireDate;
		}
		set
		{
			settingsCommon.DocumentLibraryProtectionExpireDate = value;
		}
	}

	internal static string SupportedExtensions => SPInformationRightsManagementSettingsCommon.SupportedExtensions;

	internal SPInformationRightsManagementSettings(SPList spList)
	{
		settingsCommon = new SPInformationRightsManagementSettingsCommon(spList);
	}

	private SPInformationRightsManagementSettings()
	{
	}

	[ClientCallableMethod]
	public void Reset()
	{
		settingsCommon.Reset();
	}

	[ClientCallable]
	public void Update()
	{
		settingsCommon.Update();
	}
}
