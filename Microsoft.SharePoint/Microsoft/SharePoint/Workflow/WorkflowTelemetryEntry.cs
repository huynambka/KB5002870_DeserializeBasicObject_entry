using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002527 RID: 9511
	[Serializable]
	internal class WorkflowTelemetryEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06017597 RID: 95639 RVA: 0x008EAE0D File Offset: 0x008E900D
		public WorkflowTelemetryEntry()
		{
		}

		// Token: 0x06017598 RID: 95640 RVA: 0x008EAE18 File Offset: 0x008E9018
		internal WorkflowTelemetryEntry(SPKeyValuePairSerializationInfo info)
		{
			info.TryGetValue<Guid>("WorkflowID", out this.workflowID);
			info.TryGetValue<Guid>("TemplateID", out this.templateID);
			info.TryGetValue<Guid>("ContentDBID", out this.contentDBID);
			info.TryGetValue<int>("ObjectType", out this.objectType);
			info.TryGetValue<DateTime>("NextScheduledRun", out this.nextScheduledRun);
			info.TryGetValue<DateTime>("WorkflowStartTime", out this.workflowStartTime);
			info.TryGetValue<DateTime>("WorkflowEndTime", out this.workflowEndTime);
			info.TryGetValue<int>("@WorkflowCompletionCode", out this.workflowCompletionCode);
			info.TryGetValue<int>("WorkflowUser", out this.workflowUser);
			info.TryGetValue<long>("ExecutionTime", out this.executionTime);
			info.TryGetValue<int>("RequestCount", out this.requestCount);
			info.TryGetValue<int>("QueryCount", out this.queryCount);
			info.TryGetValue<long>("QueryDuration", out this.queryDuration);
			info.TryGetValue<int>("ServiceCallCount", out this.serviceCallCount);
			info.TryGetValue<long>("ServiceCallDuration", out this.serviceCallDuration);
		}

		// Token: 0x17006F9F RID: 28575
		// (get) Token: 0x06017599 RID: 95641 RVA: 0x008EAF39 File Offset: 0x008E9139
		// (set) Token: 0x0601759A RID: 95642 RVA: 0x008EAF41 File Offset: 0x008E9141
		public Guid WorkflowID
		{
			get
			{
				return this.workflowID;
			}
			set
			{
				this.workflowID = value;
			}
		}

		// Token: 0x17006FA0 RID: 28576
		// (get) Token: 0x0601759B RID: 95643 RVA: 0x008EAF4A File Offset: 0x008E914A
		// (set) Token: 0x0601759C RID: 95644 RVA: 0x008EAF52 File Offset: 0x008E9152
		public Guid TemplateID
		{
			get
			{
				return this.templateID;
			}
			set
			{
				this.templateID = value;
			}
		}

		// Token: 0x17006FA1 RID: 28577
		// (get) Token: 0x0601759D RID: 95645 RVA: 0x008EAF5B File Offset: 0x008E915B
		// (set) Token: 0x0601759E RID: 95646 RVA: 0x008EAF63 File Offset: 0x008E9163
		public Guid ContentDBID
		{
			get
			{
				return this.contentDBID;
			}
			set
			{
				this.contentDBID = value;
			}
		}

		// Token: 0x17006FA2 RID: 28578
		// (get) Token: 0x0601759F RID: 95647 RVA: 0x008EAF6C File Offset: 0x008E916C
		// (set) Token: 0x060175A0 RID: 95648 RVA: 0x008EAF74 File Offset: 0x008E9174
		public int ObjectType
		{
			get
			{
				return this.objectType;
			}
			set
			{
				this.objectType = value;
			}
		}

		// Token: 0x17006FA3 RID: 28579
		// (get) Token: 0x060175A1 RID: 95649 RVA: 0x008EAF7D File Offset: 0x008E917D
		// (set) Token: 0x060175A2 RID: 95650 RVA: 0x008EAF85 File Offset: 0x008E9185
		public DateTime NextScheduledRun
		{
			get
			{
				return this.nextScheduledRun;
			}
			set
			{
				this.nextScheduledRun = value;
			}
		}

		// Token: 0x17006FA4 RID: 28580
		// (get) Token: 0x060175A3 RID: 95651 RVA: 0x008EAF8E File Offset: 0x008E918E
		// (set) Token: 0x060175A4 RID: 95652 RVA: 0x008EAF96 File Offset: 0x008E9196
		public DateTime WorkflowStartTime
		{
			get
			{
				return this.workflowStartTime;
			}
			set
			{
				this.workflowStartTime = value;
			}
		}

		// Token: 0x17006FA5 RID: 28581
		// (get) Token: 0x060175A5 RID: 95653 RVA: 0x008EAF9F File Offset: 0x008E919F
		// (set) Token: 0x060175A6 RID: 95654 RVA: 0x008EAFA7 File Offset: 0x008E91A7
		public DateTime WorkflowEndTime
		{
			get
			{
				return this.workflowEndTime;
			}
			set
			{
				this.workflowEndTime = value;
			}
		}

		// Token: 0x17006FA6 RID: 28582
		// (get) Token: 0x060175A7 RID: 95655 RVA: 0x008EAFB0 File Offset: 0x008E91B0
		// (set) Token: 0x060175A8 RID: 95656 RVA: 0x008EAFB8 File Offset: 0x008E91B8
		public int WorkflowCompletionCode
		{
			get
			{
				return this.workflowCompletionCode;
			}
			set
			{
				this.workflowCompletionCode = value;
			}
		}

		// Token: 0x17006FA7 RID: 28583
		// (get) Token: 0x060175A9 RID: 95657 RVA: 0x008EAFC1 File Offset: 0x008E91C1
		// (set) Token: 0x060175AA RID: 95658 RVA: 0x008EAFC9 File Offset: 0x008E91C9
		public int WorkflowUser
		{
			get
			{
				return this.workflowUser;
			}
			set
			{
				this.workflowUser = value;
			}
		}

		// Token: 0x17006FA8 RID: 28584
		// (get) Token: 0x060175AB RID: 95659 RVA: 0x008EAFD2 File Offset: 0x008E91D2
		// (set) Token: 0x060175AC RID: 95660 RVA: 0x008EAFDA File Offset: 0x008E91DA
		public long ExecutionTime
		{
			get
			{
				return this.executionTime;
			}
			set
			{
				this.executionTime = value;
			}
		}

		// Token: 0x17006FA9 RID: 28585
		// (get) Token: 0x060175AD RID: 95661 RVA: 0x008EAFE3 File Offset: 0x008E91E3
		// (set) Token: 0x060175AE RID: 95662 RVA: 0x008EAFEB File Offset: 0x008E91EB
		public int RequestCount
		{
			get
			{
				return this.requestCount;
			}
			set
			{
				this.requestCount = value;
			}
		}

		// Token: 0x17006FAA RID: 28586
		// (get) Token: 0x060175AF RID: 95663 RVA: 0x008EAFF4 File Offset: 0x008E91F4
		// (set) Token: 0x060175B0 RID: 95664 RVA: 0x008EAFFC File Offset: 0x008E91FC
		public int QueryCount
		{
			get
			{
				return this.queryCount;
			}
			set
			{
				this.queryCount = value;
			}
		}

		// Token: 0x17006FAB RID: 28587
		// (get) Token: 0x060175B1 RID: 95665 RVA: 0x008EB005 File Offset: 0x008E9205
		// (set) Token: 0x060175B2 RID: 95666 RVA: 0x008EB00D File Offset: 0x008E920D
		public long QueryDuration
		{
			get
			{
				return this.queryDuration;
			}
			set
			{
				this.queryDuration = value;
			}
		}

		// Token: 0x17006FAC RID: 28588
		// (get) Token: 0x060175B3 RID: 95667 RVA: 0x008EB016 File Offset: 0x008E9216
		// (set) Token: 0x060175B4 RID: 95668 RVA: 0x008EB01E File Offset: 0x008E921E
		public int ServiceCallCount
		{
			get
			{
				return this.serviceCallCount;
			}
			set
			{
				this.serviceCallCount = value;
			}
		}

		// Token: 0x17006FAD RID: 28589
		// (get) Token: 0x060175B5 RID: 95669 RVA: 0x008EB027 File Offset: 0x008E9227
		// (set) Token: 0x060175B6 RID: 95670 RVA: 0x008EB02F File Offset: 0x008E922F
		public long ServiceCallDuration
		{
			get
			{
				return this.serviceCallDuration;
			}
			set
			{
				this.serviceCallDuration = value;
			}
		}

		// Token: 0x17006FAE RID: 28590
		// (get) Token: 0x060175B7 RID: 95671 RVA: 0x008EB038 File Offset: 0x008E9238
		public override Type ParentType
		{
			get
			{
				return typeof(WorkflowUsageTelemetryDefinition);
			}
		}

		// Token: 0x060175B8 RID: 95672 RVA: 0x008EB044 File Offset: 0x008E9244
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("WorkflowID", this.workflowID);
			info.AddValue("TemplateID", this.templateID);
			info.AddValue("ContentDBID", this.contentDBID);
			info.AddValue("ObjectType", this.objectType);
			info.AddValue("NextScheduledRun", this.nextScheduledRun);
			info.AddValue("WorkflowStartTime", this.workflowStartTime);
			info.AddValue("WorkflowEndTime", this.workflowEndTime);
			info.AddValue("WorkflowCompletionCode", this.workflowCompletionCode);
			info.AddValue("WorkflowUser", this.workflowUser);
			info.AddValue("ExecutionTime", this.executionTime);
			info.AddValue("RequestCount", this.requestCount);
			info.AddValue("QueryCount", this.queryCount);
			info.AddValue("QueryDuration", this.queryDuration);
			info.AddValue("ServiceCallCount", this.serviceCallCount);
			info.AddValue("ServiceCallDuration", this.serviceCallDuration);
		}

		// Token: 0x060175B9 RID: 95673 RVA: 0x008EB19C File Offset: 0x008E939C
		internal static WorkflowTelemetryEntry CreateTelemetryEntryFromWorkflow(SPWorkflow workflow)
		{
			return new WorkflowTelemetryEntry
			{
				WorkflowID = workflow.InstanceId,
				TemplateID = workflow.ParentAssociation.BaseId,
				ContentDBID = workflow.ParentWeb.Site.ContentDatabaseId,
				ObjectType = WorkflowTelemetryEntry.GetWorkflowObjectType(workflow),
				NextScheduledRun = DateTime.UtcNow,
				WorkflowEndTime = DateTime.UtcNow,
				WorkflowCompletionCode = (int)workflow.InternalState,
				WorkflowUser = workflow.Author
			};
		}

		// Token: 0x060175BA RID: 95674 RVA: 0x008EB220 File Offset: 0x008E9420
		internal static int GetWorkflowObjectType(SPWorkflow workflow)
		{
			if (workflow.ParentAssociation.ContentTypeId.IsFile)
			{
				return 1;
			}
			if (workflow.ParentAssociation.ContentTypeId.IsFolder)
			{
				return 2;
			}
			if (workflow.ParentAssociation.ContentTypeId.IsItem)
			{
				return 3;
			}
			return 0;
		}

		// Token: 0x0400F15B RID: 61787
		private Guid workflowID;

		// Token: 0x0400F15C RID: 61788
		private Guid templateID;

		// Token: 0x0400F15D RID: 61789
		private Guid contentDBID;

		// Token: 0x0400F15E RID: 61790
		private int objectType;

		// Token: 0x0400F15F RID: 61791
		private DateTime nextScheduledRun;

		// Token: 0x0400F160 RID: 61792
		private DateTime workflowStartTime;

		// Token: 0x0400F161 RID: 61793
		private DateTime workflowEndTime;

		// Token: 0x0400F162 RID: 61794
		private int workflowCompletionCode;

		// Token: 0x0400F163 RID: 61795
		private int workflowUser;

		// Token: 0x0400F164 RID: 61796
		private long executionTime;

		// Token: 0x0400F165 RID: 61797
		private int requestCount;

		// Token: 0x0400F166 RID: 61798
		private int queryCount;

		// Token: 0x0400F167 RID: 61799
		private long queryDuration;

		// Token: 0x0400F168 RID: 61800
		private int serviceCallCount;

		// Token: 0x0400F169 RID: 61801
		private long serviceCallDuration;
	}
}
