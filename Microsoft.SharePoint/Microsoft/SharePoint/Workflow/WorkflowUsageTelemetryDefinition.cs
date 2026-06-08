using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002526 RID: 9510
	internal class WorkflowUsageTelemetryDefinition : SPUsageProvider
	{
		// Token: 0x0601758A RID: 95626 RVA: 0x008EAB88 File Offset: 0x008E8D88
		public WorkflowUsageTelemetryDefinition()
		{
		}

		// Token: 0x0601758B RID: 95627 RVA: 0x008EAB90 File Offset: 0x008E8D90
		public WorkflowUsageTelemetryDefinition(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x17006F98 RID: 28568
		// (get) Token: 0x0601758C RID: 95628 RVA: 0x008EAB99 File Offset: 0x008E8D99
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				return WorkflowUsageTelemetryDefinition.columns.ToList<SPColumnDefinition>();
			}
		}

		// Token: 0x17006F99 RID: 28569
		// (get) Token: 0x0601758D RID: 95629 RVA: 0x008EABA5 File Offset: 0x008E8DA5
		public override string TableName
		{
			get
			{
				return "WorkflowUsageTelemetry";
			}
		}

		// Token: 0x17006F9A RID: 28570
		// (get) Token: 0x0601758E RID: 95630 RVA: 0x008EABAC File Offset: 0x008E8DAC
		public override bool ProvisionSchema
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006F9B RID: 28571
		// (get) Token: 0x0601758F RID: 95631 RVA: 0x008EABAF File Offset: 0x008E8DAF
		public override Type UsageEntryType
		{
			get
			{
				return typeof(WorkflowTelemetryEntry);
			}
		}

		// Token: 0x17006F9C RID: 28572
		// (get) Token: 0x06017590 RID: 95632 RVA: 0x008EABBB File Offset: 0x008E8DBB
		public override bool Hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006F9D RID: 28573
		// (get) Token: 0x06017591 RID: 95633 RVA: 0x008EABBE File Offset: 0x008E8DBE
		public override string Description
		{
			get
			{
				return "Definition of usage fields for workflow telemetry";
			}
		}

		// Token: 0x17006F9E RID: 28574
		// (get) Token: 0x06017592 RID: 95634 RVA: 0x008EABC5 File Offset: 0x008E8DC5
		public static WorkflowUsageTelemetryDefinition Local
		{
			get
			{
				return SPUsageDefinition.GetLocal<WorkflowUsageTelemetryDefinition>();
			}
		}

		// Token: 0x06017593 RID: 95635 RVA: 0x008EABCC File Offset: 0x008E8DCC
		public static void RegisterUsageDefinition()
		{
			ULS.SendTraceTag(542601U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WorkflowUsageTelemetryDefinition RegisterUsageDefinition()");
			WorkflowUsageTelemetryDefinition local = SPUsageDefinition.GetLocal<WorkflowUsageTelemetryDefinition>();
			if (null == local)
			{
				ULS.SendTraceTag(542602U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not get the usage definition for workflow telemetry for registration");
				return;
			}
			if (!local.Enabled)
			{
				local.Enabled = true;
				local.Update();
			}
		}

		// Token: 0x06017594 RID: 95636 RVA: 0x008EAC2C File Offset: 0x008E8E2C
		public static void UnregisterUsageDefinition()
		{
			ULS.SendTraceTag(542603U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WorkflowUsageTelemetryDefinition UnregisterUsageDefinition()");
			WorkflowUsageTelemetryDefinition local = SPUsageDefinition.GetLocal<WorkflowUsageTelemetryDefinition>();
			if (null == local)
			{
				ULS.SendTraceTag(542604U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Could not get the usage definition for workflow telemetry for unregistration");
				return;
			}
			if (local.Enabled)
			{
				local.Enabled = false;
				local.Update();
			}
		}

		// Token: 0x06017595 RID: 95637 RVA: 0x008EAC8A File Offset: 0x008E8E8A
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return null;
		}

		// Token: 0x0400F15A RID: 61786
		private static SPColumnDefinition[] columns = new SPColumnDefinition[]
		{
			new SPColumnDefinition("WorkflowID", SqlDbType.UniqueIdentifier),
			new SPColumnDefinition("TemplateID", SqlDbType.UniqueIdentifier),
			new SPColumnDefinition("ContentDBID", SqlDbType.UniqueIdentifier),
			new SPColumnDefinition("ObjectType", SqlDbType.Int),
			new SPColumnDefinition("NextScheduledRun", SqlDbType.DateTime),
			new SPColumnDefinition("WorkflowStartTime", SqlDbType.DateTime),
			new SPColumnDefinition("WorkflowEndTime", SqlDbType.DateTime),
			new SPColumnDefinition("WorkflowCompletionCode", SqlDbType.Int),
			new SPColumnDefinition("WorkflowUser", SqlDbType.Int),
			new SPColumnDefinition("ExecutionTime", SqlDbType.BigInt),
			new SPColumnDefinition("RequestCount", SqlDbType.Int),
			new SPColumnDefinition("QueryCount", SqlDbType.Int),
			new SPColumnDefinition("QueryDuration", SqlDbType.BigInt),
			new SPColumnDefinition("ServiceCallCount", SqlDbType.Int),
			new SPColumnDefinition("ServiceCallDuration", SqlDbType.BigInt)
		};
	}
}
