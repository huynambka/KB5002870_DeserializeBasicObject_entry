using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("16B00EDE-3894-4092-A9E6-5F57F93FC32A")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPAzureBlobRuntimeConfigLocatorBase : SPPersistedObject
{
	[Persisted]
	internal byte[] Locator;

	internal static string RegKeyLocation = SPUtilityInternal.VKEY_FPSECredentials;

	public SPAzureBlobRuntimeConfigLocatorBase()
	{
	}

	protected SPAzureBlobRuntimeConfigLocatorBase(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	protected abstract string GetLocatorRegValueName();

	protected override void OnDeserialization()
	{
		try
		{
			base.OnDeserialization();
			if (AbsBlobStore.HostServices.Singleton != null && UpdateConfigNow())
			{
				AbsHostServices.Instance.OnConfigChanged(Locator);
			}
			if (!SPContentDatabase.ContentDBShouldUseDboAccount)
			{
				return;
			}
			using (new SPAdministrationMutex(base.Id.ToString("B")).Acquire())
			{
				SPUtilityInternal.SetLocalMachineRegistryValue(RegKeyLocation, GetLocatorRegValueName(), SPProtectData.Encrypt(Locator, new byte[0]));
				ULS.SendTraceTag(7973009u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "SPAzureBlobRuntimeConfigLocator.OnDeserialization(): locator {0} successfully put in dead drop location.", GetLocatorRegValueName());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7973010u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "SPAzureBlobRuntimeConfigLocator.OnDeserialization(): Failed. {0}", ex.ToString());
		}
	}

	protected virtual bool UpdateConfigNow()
	{
		return false;
	}
}
