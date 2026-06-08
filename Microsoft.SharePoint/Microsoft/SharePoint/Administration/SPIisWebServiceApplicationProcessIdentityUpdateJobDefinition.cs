using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B35 RID: 2869
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("782FB10B-35D1-49a3-B840-FDA15CEF69C4")]
	internal sealed class SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x06007B0D RID: 31501 RVA: 0x0038A2F5 File Offset: 0x003884F5
		public SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition()
		{
		}

		// Token: 0x06007B0E RID: 31502 RVA: 0x0038A2FD File Offset: 0x003884FD
		private SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition(SPService parentService, string jobName, SPIisWebServiceApplicationPool applicationPool)
			: base(jobName, parentService)
		{
			this.m_ApplicationPoolId = applicationPool.Id;
		}

		// Token: 0x170023D0 RID: 9168
		// (get) Token: 0x06007B0F RID: 31503 RVA: 0x0038A313 File Offset: 0x00388513
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WebSvc_IisWebServiceApplicationProcessIdentityUpdateJobTitle", new object[0]);
			}
		}

		// Token: 0x170023D1 RID: 9169
		// (get) Token: 0x06007B10 RID: 31504 RVA: 0x0038A325 File Offset: 0x00388525
		public override string Description
		{
			get
			{
				return SPResource.GetString("WebSvc_IisWebServiceApplicationProcessIdentityUpdateJobDescription", new object[0]);
			}
		}

		// Token: 0x06007B11 RID: 31505 RVA: 0x0038A338 File Offset: 0x00388538
		public static void ScheduleNowAndWait(SPIisWebServiceApplicationPool applicationPool)
		{
			if (null == applicationPool)
			{
				throw new ArgumentNullException("applicationPool");
			}
			SPJobDefinition spjobDefinition = SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition.ScheduleNow(applicationPool);
			if (null != spjobDefinition && !SPManager.PeekIsUpgradeRunning())
			{
				spjobDefinition.WaitForCompletion(TimeSpan.FromMinutes(30.0));
			}
		}

		// Token: 0x06007B12 RID: 31506 RVA: 0x0038A384 File Offset: 0x00388584
		private static SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition ScheduleNow(SPIisWebServiceApplicationPool applicationPool)
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return null;
			}
			SPService timerService = local.TimerService;
			if (null == timerService)
			{
				return null;
			}
			string jobName = SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition.GetJobName(applicationPool);
			SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition spiisWebServiceApplicationProcessIdentityUpdateJobDefinition = timerService.JobDefinitions.GetValue<SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition>(jobName);
			if (null != spiisWebServiceApplicationProcessIdentityUpdateJobDefinition)
			{
				try
				{
					spiisWebServiceApplicationProcessIdentityUpdateJobDefinition.Delete();
				}
				catch (ArgumentException ex)
				{
					ULS.SendExceptionTag(1702311538U, ULSCat.msoulscat_WSS_Topology, ex, "Ignoring failure to delete prior job definition '{0}' of type '{1}'.", new object[]
					{
						jobName,
						spiisWebServiceApplicationProcessIdentityUpdateJobDefinition.GetType().Name
					});
				}
			}
			spiisWebServiceApplicationProcessIdentityUpdateJobDefinition = new SPIisWebServiceApplicationProcessIdentityUpdateJobDefinition(timerService, jobName, applicationPool);
			spiisWebServiceApplicationProcessIdentityUpdateJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			spiisWebServiceApplicationProcessIdentityUpdateJobDefinition.Update(true);
			return spiisWebServiceApplicationProcessIdentityUpdateJobDefinition;
		}

		// Token: 0x06007B13 RID: 31507 RVA: 0x0038A444 File Offset: 0x00388644
		private static string GetJobName(SPIisWebServiceApplicationPool applicationPool)
		{
			if (null == applicationPool)
			{
				throw new ArgumentNullException("applicationPool");
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}-{1}", new object[]
			{
				"job-iiswebserviceapplication-update",
				applicationPool.Id.ToString()
			});
		}

		// Token: 0x06007B14 RID: 31508 RVA: 0x0038A49C File Offset: 0x0038869C
		public override void Execute(SPJobState jobState)
		{
			SPIisWebServiceApplicationPool spiisWebServiceApplicationPool = base.Farm.GetObject(this.m_ApplicationPoolId) as SPIisWebServiceApplicationPool;
			if (null == spiisWebServiceApplicationPool)
			{
				return;
			}
			spiisWebServiceApplicationPool.UpdateDependentApplications();
		}

		// Token: 0x0400457B RID: 17787
		private const string JobNamePrefix = "job-iiswebserviceapplication-update";

		// Token: 0x0400457C RID: 17788
		[Persisted]
		private Guid m_ApplicationPoolId;
	}
}
