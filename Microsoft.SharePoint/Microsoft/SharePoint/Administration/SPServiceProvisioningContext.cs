using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B7B RID: 2939
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPServiceProvisioningContext
	{
		// Token: 0x06007CFA RID: 31994 RVA: 0x00394435 File Offset: 0x00392635
		private SPServiceProvisioningContext(SPProcessAccount applicationProcessAccount, SPIisWebServiceApplicationPool applicationPool)
		{
			if (applicationProcessAccount == null)
			{
				throw new ArgumentNullException("applicationProcessAccount");
			}
			if (null == applicationPool)
			{
				throw new ArgumentNullException("applicationPool");
			}
			this.m_ApplicationProcessAccount = applicationProcessAccount;
			this.m_ApplicationPool = applicationPool;
		}

		// Token: 0x06007CFB RID: 31995 RVA: 0x00394470 File Offset: 0x00392670
		internal static SPServiceProvisioningContext EnsureDefault()
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return null;
			}
			return SPServiceProvisioningContext.EnsureContext(local.DefaultServiceAccount);
		}

		// Token: 0x06007CFC RID: 31996 RVA: 0x00394499 File Offset: 0x00392699
		internal static SPServiceProvisioningContext EnsureContext(SPProcessAccount applicationProcessAccount, SPAdminConfigServicesJob adminConfigServicesJob)
		{
			if (null == adminConfigServicesJob)
			{
				throw new ArgumentNullException("adminConfigServicesJob");
			}
			return SPServiceProvisioningContext.EnsureContext(applicationProcessAccount);
		}

		// Token: 0x06007CFD RID: 31997 RVA: 0x003944B8 File Offset: 0x003926B8
		private static SPServiceProvisioningContext EnsureContext(SPProcessAccount applicationProcessAccount)
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return null;
			}
			SPIisWebServiceApplicationPool spiisWebServiceApplicationPool = SPServiceProvisioningContext.DefaultIisWebServiceApplicationPool;
			if (null == spiisWebServiceApplicationPool)
			{
				if (applicationProcessAccount == null)
				{
					throw new ArgumentNullException("applicationProcessAccount");
				}
				spiisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(local, "SharePoint Web Services Default", applicationProcessAccount);
				spiisWebServiceApplicationPool.Update(true);
			}
			return new SPServiceProvisioningContext(applicationProcessAccount, spiisWebServiceApplicationPool);
		}

		// Token: 0x17002456 RID: 9302
		// (get) Token: 0x06007CFE RID: 31998 RVA: 0x00394510 File Offset: 0x00392710
		internal static SPIisWebServiceApplicationPool DefaultIisWebServiceApplicationPool
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					return null;
				}
				return SPIisWebServiceApplicationPool.GetInstance(local, "SharePoint Web Services Default");
			}
		}

		// Token: 0x17002457 RID: 9303
		// (get) Token: 0x06007CFF RID: 31999 RVA: 0x0039453B File Offset: 0x0039273B
		public SPProcessAccount ApplicationProcessAccount
		{
			get
			{
				return this.m_ApplicationProcessAccount;
			}
		}

		// Token: 0x17002458 RID: 9304
		// (get) Token: 0x06007D00 RID: 32000 RVA: 0x00394543 File Offset: 0x00392743
		public SPIisWebServiceApplicationPool IisWebServiceApplicationPool
		{
			get
			{
				return this.m_ApplicationPool;
			}
		}

		// Token: 0x04004655 RID: 18005
		private const string DefaultApplicationPoolName = "SharePoint Web Services Default";

		// Token: 0x04004656 RID: 18006
		private SPProcessAccount m_ApplicationProcessAccount;

		// Token: 0x04004657 RID: 18007
		private SPIisWebServiceApplicationPool m_ApplicationPool;
	}
}
