using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200251F RID: 9503
	[Guid("1BE2E6DC-5A0D-465D-886D-CAD17D037F24")]
	internal sealed class SPWorkflowTimerService : SPService
	{
		// Token: 0x0601753C RID: 95548 RVA: 0x008E890F File Offset: 0x008E6B0F
		public SPWorkflowTimerService()
		{
		}

		// Token: 0x0601753D RID: 95549 RVA: 0x008E8922 File Offset: 0x008E6B22
		public SPWorkflowTimerService(string name, SPFarm farm)
			: base(name, farm)
		{
			this.Status = SPObjectStatus.Online;
			this.AutoProvision = true;
		}

		// Token: 0x17006F82 RID: 28546
		// (get) Token: 0x0601753E RID: 95550 RVA: 0x008E8945 File Offset: 0x008E6B45
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("WorkflowTimerServiceTypeName", new object[0]);
			}
		}

		// Token: 0x17006F83 RID: 28547
		// (get) Token: 0x0601753F RID: 95551 RVA: 0x008E8957 File Offset: 0x008E6B57
		public override string Description
		{
			get
			{
				return SPResource.GetString("WorkflowTimerServiceDescription", new object[0]);
			}
		}

		// Token: 0x17006F84 RID: 28548
		// (get) Token: 0x06017540 RID: 95552 RVA: 0x008E8969 File Offset: 0x008E6B69
		// (set) Token: 0x06017541 RID: 95553 RVA: 0x008E8975 File Offset: 0x008E6B75
		public int DefaultBatchSize
		{
			get
			{
				return SPWebService.ContentService.WorkflowEventDeliveryBatchSize;
			}
			set
			{
				SPWebService.ContentService.WorkflowEventDeliveryBatchSize = value;
			}
		}

		// Token: 0x17006F85 RID: 28549
		// (get) Token: 0x06017542 RID: 95554 RVA: 0x008E8982 File Offset: 0x008E6B82
		// (set) Token: 0x06017543 RID: 95555 RVA: 0x008E898A File Offset: 0x008E6B8A
		public int SingleWorkflowEpisodeTimeout
		{
			get
			{
				return this.m_singleWorkflowEpisodeTimeout;
			}
			set
			{
				this.m_singleWorkflowEpisodeTimeout = value;
			}
		}

		// Token: 0x06017544 RID: 95556 RVA: 0x008E8994 File Offset: 0x008E6B94
		internal static SPWorkflowTimerService Ensure()
		{
			SPFarm local = SPFarm.Local;
			SPWorkflowTimerService spworkflowTimerService = local.Services.GetValue<SPWorkflowTimerService>(SPWorkflowTimerService.DefaultName);
			if (null == spworkflowTimerService)
			{
				spworkflowTimerService = new SPWorkflowTimerService(SPWorkflowTimerService.DefaultName, local);
				spworkflowTimerService.Update();
			}
			if (spworkflowTimerService.JobDefinitions.GetValue(typeof(SPWorkflowJobDefinition), "job-workflow") == null)
			{
				new SPWorkflowJobDefinition("job-workflow", spworkflowTimerService)
				{
					Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59")
				}.Update();
			}
			SPWorkflowTimerService value = local.Services.GetValue<SPWorkflowTimerService>(SPWorkflowTimerService.DefaultName);
			value.RegisterUsageTypes();
			return value;
		}

		// Token: 0x06017545 RID: 95557 RVA: 0x008E8A2F File Offset: 0x008E6C2F
		internal void RegisterUsageTypes()
		{
			ULS.SendTraceTag(542599U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Registering types for workflow telemetry");
			WorkflowUsageTelemetryDefinition.RegisterUsageDefinition();
			ULS.SendTraceTag(542600U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Registered types for workflow telemetry");
		}

		// Token: 0x0400F148 RID: 61768
		internal const int SingleWorkflowEpisodeTimeoutDefault = 900000;

		// Token: 0x0400F149 RID: 61769
		internal static string DefaultName = "spworkflowtimerv4";

		// Token: 0x0400F14A RID: 61770
		[Persisted]
		private int m_singleWorkflowEpisodeTimeout = 900000;
	}
}
