using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B68 RID: 2920
	[Guid("BE87D866-20EB-4757-B8BA-4704D59CA29E")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal sealed class SPServiceApplicationSecurityJobDefinition : SPFirstAvailableServiceJobDefinition
	{
		// Token: 0x17002429 RID: 9257
		// (get) Token: 0x06007C67 RID: 31847 RVA: 0x003911E4 File Offset: 0x0038F3E4
		public override string Description
		{
			get
			{
				return SPResource.GetString("Svc_ServiceApplicationSecurityJobDescription", new object[0]);
			}
		}

		// Token: 0x06007C68 RID: 31848 RVA: 0x003911F6 File Offset: 0x0038F3F6
		public SPServiceApplicationSecurityJobDefinition()
		{
		}

		// Token: 0x06007C69 RID: 31849 RVA: 0x003911FE File Offset: 0x0038F3FE
		private SPServiceApplicationSecurityJobDefinition(SPService parentService)
			: base("SPServiceApplicationSecurityJob", parentService)
		{
		}

		// Token: 0x1700242A RID: 9258
		// (get) Token: 0x06007C6A RID: 31850 RVA: 0x0039120C File Offset: 0x0038F40C
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("Svc_ServiceApplicationSecurityJobTitle", new object[0]);
			}
		}

		// Token: 0x06007C6B RID: 31851 RVA: 0x00391220 File Offset: 0x0038F420
		public static void ScheduleJobNow(SPFarm farm)
		{
			if (null == farm)
			{
				return;
			}
			SPService timerService = farm.TimerService;
			if (null == timerService)
			{
				return;
			}
			SPServiceApplicationSecurityJobDefinition value = timerService.JobDefinitions.GetValue<SPServiceApplicationSecurityJobDefinition>("SPServiceApplicationSecurityJob");
			if (null != value)
			{
				try
				{
					value.Delete();
				}
				catch (ArgumentException ex)
				{
					ULS.SendExceptionTag(1664381546U, ULSCat.msoulscat_WSS_Topology, ex, "Ignoring failure to delete prior Service Application Security job definition", new object[0]);
				}
			}
			new SPServiceApplicationSecurityJobDefinition(timerService)
			{
				Schedule = new SPOneTimeSchedule(DateTime.Now)
			}.Update(true);
		}

		// Token: 0x06007C6C RID: 31852 RVA: 0x003912B8 File Offset: 0x0038F4B8
		public override void Execute(SPJobState jobState)
		{
			SPServiceApplication.UpdateApplicationsOnDependantProcessIdentityChanged(base.Farm);
		}

		// Token: 0x04004610 RID: 17936
		private const string JobName = "SPServiceApplicationSecurityJob";
	}
}
