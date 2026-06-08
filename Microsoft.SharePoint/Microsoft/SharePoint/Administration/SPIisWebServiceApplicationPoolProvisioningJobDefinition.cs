using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B3A RID: 2874
	[Guid("1C964FF0-A4C3-4A02-9F3C-D53FF94C1CE3")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal sealed class SPIisWebServiceApplicationPoolProvisioningJobDefinition : SPJobDefinition
	{
		// Token: 0x06007B31 RID: 31537 RVA: 0x0038AEA6 File Offset: 0x003890A6
		public SPIisWebServiceApplicationPoolProvisioningJobDefinition()
		{
		}

		// Token: 0x06007B32 RID: 31538 RVA: 0x0038AEAE File Offset: 0x003890AE
		private SPIisWebServiceApplicationPoolProvisioningJobDefinition(SPService parentService, string jobName, SPIisWebServiceApplicationPoolProvisioningOptions provisioningOptions)
			: base(jobName, parentService, null, SPJobLockType.None)
		{
			this.m_ProvisioningOptions = provisioningOptions;
		}

		// Token: 0x170023D7 RID: 9175
		// (get) Token: 0x06007B33 RID: 31539 RVA: 0x0038AEC1 File Offset: 0x003890C1
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WebSvc_IisWebServiceApplicationPoolProvisioningJobTitle", new object[0]);
			}
		}

		// Token: 0x170023D8 RID: 9176
		// (get) Token: 0x06007B34 RID: 31540 RVA: 0x0038AED3 File Offset: 0x003890D3
		public override string Description
		{
			get
			{
				return SPResource.GetString("WebSvc_IisWebServiceApplicationPoolProvisioningJobDescription", new object[0]);
			}
		}

		// Token: 0x06007B35 RID: 31541 RVA: 0x0038AEE8 File Offset: 0x003890E8
		public static void ScheduleJobNow(SPIisWebServiceApplicationPool applicationPool, SPIisWebServiceApplicationPoolProvisioningOptions provisioningOptions)
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return;
			}
			SPService timerService = local.TimerService;
			if (null == timerService)
			{
				return;
			}
			string jobName = SPIisWebServiceApplicationPoolProvisioningJobDefinition.GetJobName(applicationPool);
			SPIisWebServiceApplicationPoolProvisioningJobDefinition spiisWebServiceApplicationPoolProvisioningJobDefinition = timerService.JobDefinitions.GetValue<SPIisWebServiceApplicationPoolProvisioningJobDefinition>(jobName);
			if (null != spiisWebServiceApplicationPoolProvisioningJobDefinition)
			{
				try
				{
					spiisWebServiceApplicationPoolProvisioningJobDefinition.Delete();
				}
				catch (ArgumentException ex)
				{
					ULS.SendExceptionTag(1668232502U, ULSCat.msoulscat_WSS_Topology, ex, "Ignoring failure to delete prior job definition '{0}' of type '{1}'.", new object[]
					{
						jobName,
						spiisWebServiceApplicationPoolProvisioningJobDefinition.GetType().Name
					});
				}
			}
			spiisWebServiceApplicationPoolProvisioningJobDefinition = new SPIisWebServiceApplicationPoolProvisioningJobDefinition(timerService, jobName, provisioningOptions);
			spiisWebServiceApplicationPoolProvisioningJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			spiisWebServiceApplicationPoolProvisioningJobDefinition.SkipOriginatingServer = true;
			spiisWebServiceApplicationPoolProvisioningJobDefinition.Update(true);
		}

		// Token: 0x06007B36 RID: 31542 RVA: 0x0038AFAC File Offset: 0x003891AC
		private static string GetJobName(SPIisWebServiceApplicationPool applicationPool)
		{
			if (null == applicationPool)
			{
				throw new ArgumentNullException("applicationPool");
			}
			return applicationPool.Id.ToString();
		}

		// Token: 0x06007B37 RID: 31543 RVA: 0x0038AFE4 File Offset: 0x003891E4
		public override void Execute(Guid targetInstanceId)
		{
			SPIisWebServiceSettings @default = SPIisWebServiceSettings.GetDefault(base.Farm);
			if (null != @default)
			{
				foreach (SPIisWebServiceApplicationPool spiisWebServiceApplicationPool in @default.ApplicationPools)
				{
					try
					{
						spiisWebServiceApplicationPool.ProvisionLocal(this.m_ProvisioningOptions);
					}
					catch (Exception ex)
					{
						ULSEvent.eventWSSJobExecutionFailed.Send(this.DisplayName, base.Id.ToString(), ex.Message);
						ULS.SendExceptionTag(1668232504U, ULSCat.msoulscat_WSS_Topology, ex);
					}
				}
			}
		}

		// Token: 0x0400458A RID: 17802
		[Persisted]
		private SPIisWebServiceApplicationPoolProvisioningOptions m_ProvisioningOptions;
	}
}
