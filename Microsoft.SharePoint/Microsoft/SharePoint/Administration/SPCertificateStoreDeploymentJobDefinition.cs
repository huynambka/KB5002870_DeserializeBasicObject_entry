using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200079A RID: 1946
	[Guid("8014CC84-8772-4681-BE1A-6A70DD4D7D95")]
	internal sealed class SPCertificateStoreDeploymentJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x06004B9F RID: 19359 RVA: 0x0024CF0A File Offset: 0x0024B10A
		public SPCertificateStoreDeploymentJobDefinition()
		{
		}

		// Token: 0x06004BA0 RID: 19360 RVA: 0x0024CF12 File Offset: 0x0024B112
		public SPCertificateStoreDeploymentJobDefinition(SPCertificateStore certStore)
			: base(SPCertificateStoreDeploymentJobDefinition.NameFromParams(certStore), certStore.Farm.TimerService, null, SPJobLockType.None)
		{
			this.m_CertStore = certStore;
			base.SkipOriginatingServer = true;
			base.Schedule = new SPOneTimeSchedule(DateTime.Now);
		}

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x06004BA1 RID: 19361 RVA: 0x0024CF4C File Offset: 0x0024B14C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("CertificateStoreDeploymentJobTitle", new object[] { this.m_CertStore.DisplayName });
			}
		}

		// Token: 0x06004BA2 RID: 19362 RVA: 0x0024CF79 File Offset: 0x0024B179
		public static string NameFromParams(SPCertificateStore certStore)
		{
			return "job-certstore-deploy" + certStore.Name;
		}

		// Token: 0x06004BA3 RID: 19363 RVA: 0x0024CF8C File Offset: 0x0024B18C
		public override void Update()
		{
			SPTimerService timerService = base.Farm.TimerService;
			if (null != timerService && !base.WasCreated)
			{
				SPCertificateStoreDeploymentJobDefinition value = timerService.JobDefinitions.GetValue<SPCertificateStoreDeploymentJobDefinition>(SPCertificateStoreDeploymentJobDefinition.NameFromParams(this.m_CertStore));
				if (null != value)
				{
					value.Delete();
				}
			}
			base.Update();
		}

		// Token: 0x06004BA4 RID: 19364 RVA: 0x0024CFE2 File Offset: 0x0024B1E2
		public override void Execute(Guid targetInstanceId)
		{
			this.m_CertStore.Provision();
		}

		// Token: 0x04002EBF RID: 11967
		[Persisted]
		private SPCertificateStore m_CertStore;
	}
}
