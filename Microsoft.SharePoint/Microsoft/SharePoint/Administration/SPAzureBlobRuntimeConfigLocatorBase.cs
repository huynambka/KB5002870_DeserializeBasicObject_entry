using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using AbsBlobStore;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200075C RID: 1884
	[Guid("16B00EDE-3894-4092-A9E6-5F57F93FC32A")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPAzureBlobRuntimeConfigLocatorBase : SPPersistedObject
	{
		// Token: 0x06004959 RID: 18777 RVA: 0x0023F43B File Offset: 0x0023D63B
		public SPAzureBlobRuntimeConfigLocatorBase()
		{
		}

		// Token: 0x0600495A RID: 18778 RVA: 0x0023F443 File Offset: 0x0023D643
		protected SPAzureBlobRuntimeConfigLocatorBase(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x0600495B RID: 18779
		protected abstract string GetLocatorRegValueName();

		// Token: 0x0600495C RID: 18780 RVA: 0x0023F450 File Offset: 0x0023D650
		protected override void OnDeserialization()
		{
			try
			{
				base.OnDeserialization();
				if (HostServices.Singleton != null && this.UpdateConfigNow())
				{
					AbsHostServices.Instance.OnConfigChanged(this.Locator);
				}
				if (SPContentDatabase.ContentDBShouldUseDboAccount)
				{
					using (new SPAdministrationMutex(base.Id.ToString("B")).Acquire())
					{
						SPUtilityInternal.SetLocalMachineRegistryValue(SPAzureBlobRuntimeConfigLocatorBase.RegKeyLocation, this.GetLocatorRegValueName(), SPProtectData.Encrypt(this.Locator, new byte[0]));
						ULS.SendTraceTag(7973009U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "SPAzureBlobRuntimeConfigLocator.OnDeserialization(): locator {0} successfully put in dead drop location.", new object[] { this.GetLocatorRegValueName() });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7973010U, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "SPAzureBlobRuntimeConfigLocator.OnDeserialization(): Failed. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600495D RID: 18781 RVA: 0x0023F54C File Offset: 0x0023D74C
		protected virtual bool UpdateConfigNow()
		{
			return false;
		}

		// Token: 0x04002DC3 RID: 11715
		[Persisted]
		internal byte[] Locator;

		// Token: 0x04002DC4 RID: 11716
		internal static string RegKeyLocation = SPUtilityInternal.VKEY_FPSECredentials;
	}
}
