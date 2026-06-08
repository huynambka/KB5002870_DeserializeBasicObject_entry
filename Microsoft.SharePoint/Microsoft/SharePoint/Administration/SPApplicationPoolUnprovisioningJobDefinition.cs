using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AA1 RID: 2721
	[Guid("60B6BCB9-030A-4776-A84B-D1620EAB5607")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPApplicationPoolUnprovisioningJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x060073BB RID: 29627 RVA: 0x003546F7 File Offset: 0x003528F7
		public SPApplicationPoolUnprovisioningJobDefinition()
		{
		}

		// Token: 0x060073BC RID: 29628 RVA: 0x003546FF File Offset: 0x003528FF
		public SPApplicationPoolUnprovisioningJobDefinition(SPApplicationPool appPool)
			: base("Unprovisioning " + appPool.Name, SPWebService.ContentService, null, SPJobLockType.None)
		{
			this.m_AppPool = appPool;
			base.SkipOriginatingServer = true;
		}

		// Token: 0x17002182 RID: 8578
		// (get) Token: 0x060073BD RID: 29629 RVA: 0x0035472C File Offset: 0x0035292C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ApplicationPoolUnprovisioningJobTitle", new object[] { this.m_AppPool.Name });
			}
		}

		// Token: 0x17002183 RID: 8579
		// (get) Token: 0x060073BE RID: 29630 RVA: 0x00354759 File Offset: 0x00352959
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPApplicationPoolUnprovisioningJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x060073BF RID: 29631 RVA: 0x0035476B File Offset: 0x0035296B
		public override void Execute(Guid targetInstanceId)
		{
			this.m_AppPool.Unprovision();
		}

		// Token: 0x060073C0 RID: 29632 RVA: 0x00354778 File Offset: 0x00352978
		public override void Delete()
		{
			base.Delete();
			this.m_AppPool.Delete();
		}

		// Token: 0x040042EA RID: 17130
		[Persisted]
		private SPApplicationPool m_AppPool;
	}
}
