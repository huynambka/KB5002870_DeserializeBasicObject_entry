using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000932 RID: 2354
	internal class SPMachineKeyRotationJobDefinition : SPJobDefinition
	{
		// Token: 0x17001B97 RID: 7063
		// (get) Token: 0x060061CB RID: 25035 RVA: 0x002E23A4 File Offset: 0x002E05A4
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleMachineKeyRotation", new object[0]);
			}
		}

		// Token: 0x17001B98 RID: 7064
		// (get) Token: 0x060061CC RID: 25036 RVA: 0x002E23B6 File Offset: 0x002E05B6
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPMachineKeyRotationJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x060061CD RID: 25037 RVA: 0x002E23C8 File Offset: 0x002E05C8
		public SPMachineKeyRotationJobDefinition()
		{
		}

		// Token: 0x060061CE RID: 25038 RVA: 0x002E23D0 File Offset: 0x002E05D0
		public SPMachineKeyRotationJobDefinition(string name)
			: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
		}

		// Token: 0x060061CF RID: 25039 RVA: 0x002E23E8 File Offset: 0x002E05E8
		public override void Execute(Guid targetInstanceId)
		{
			SPFarm local = SPFarm.Local;
			if (null != local && !local.ServerDebugFlags.Contains(53022))
			{
				SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(local);
				foreach (SPWebService spwebService in spwebServiceCollection)
				{
					foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
					{
						try
						{
							string text = SPAspConfigurationFile.GenerateRandomMachineKey();
							string text2 = SPAspConfigurationFile.GenerateRandomMachineKey();
							MachineKeyPersistedConfiguration.Persist(text, text2, spwebApplication.Id, true);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(506304457U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Exception rotating machine key for web application: {0}. Error: {1}", new object[] { spwebApplication.DisplayName, ex });
						}
					}
				}
				ULS.SendTraceTag(506304333U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Job for machine key rotation completed successfully.");
				return;
			}
			ULS.SendTraceTag(506304332U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "The flight MachineKeyRotation is off and the timer job is skipped");
		}

		// Token: 0x04003A66 RID: 14950
		internal const string DefaultName = "job-config-machine-key-rotation";
	}
}
