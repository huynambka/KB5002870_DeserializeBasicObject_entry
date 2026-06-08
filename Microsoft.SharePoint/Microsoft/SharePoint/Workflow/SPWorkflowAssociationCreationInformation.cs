using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002514 RID: 9492
	[ClientCallableType(Name = "WorkflowAssociationCreationInformation", ServerTypeId = "{3c812f4f-8465-41cb-b298-bd33b2604a51}", ValueObject = true)]
	internal class SPWorkflowAssociationCreationInformation
	{
		// Token: 0x17006F68 RID: 28520
		// (get) Token: 0x060174C5 RID: 95429 RVA: 0x008E5960 File Offset: 0x008E3B60
		// (set) Token: 0x060174C6 RID: 95430 RVA: 0x008E5968 File Offset: 0x008E3B68
		[ClientCallable]
		public SPWorkflowTemplate Template
		{
			get
			{
				return this.m_template;
			}
			set
			{
				this.m_template = value;
			}
		}

		// Token: 0x17006F69 RID: 28521
		// (get) Token: 0x060174C7 RID: 95431 RVA: 0x008E5971 File Offset: 0x008E3B71
		// (set) Token: 0x060174C8 RID: 95432 RVA: 0x008E5979 File Offset: 0x008E3B79
		[ClientCallable]
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x17006F6A RID: 28522
		// (get) Token: 0x060174C9 RID: 95433 RVA: 0x008E5982 File Offset: 0x008E3B82
		// (set) Token: 0x060174CA RID: 95434 RVA: 0x008E598A File Offset: 0x008E3B8A
		[ClientCallable]
		public SPList TaskList
		{
			get
			{
				return this.m_taskList;
			}
			set
			{
				this.m_taskList = value;
			}
		}

		// Token: 0x17006F6B RID: 28523
		// (get) Token: 0x060174CB RID: 95435 RVA: 0x008E5993 File Offset: 0x008E3B93
		// (set) Token: 0x060174CC RID: 95436 RVA: 0x008E599B File Offset: 0x008E3B9B
		[ClientCallable]
		public string ContentTypeAssociationTaskListName
		{
			get
			{
				return this.m_taskListName;
			}
			set
			{
				this.m_taskListName = value;
			}
		}

		// Token: 0x17006F6C RID: 28524
		// (get) Token: 0x060174CD RID: 95437 RVA: 0x008E59A4 File Offset: 0x008E3BA4
		// (set) Token: 0x060174CE RID: 95438 RVA: 0x008E59AC File Offset: 0x008E3BAC
		[ClientCallable]
		public SPList HistoryList
		{
			get
			{
				return this.m_historyList;
			}
			set
			{
				this.m_historyList = value;
			}
		}

		// Token: 0x17006F6D RID: 28525
		// (get) Token: 0x060174CF RID: 95439 RVA: 0x008E59B5 File Offset: 0x008E3BB5
		// (set) Token: 0x060174D0 RID: 95440 RVA: 0x008E59BD File Offset: 0x008E3BBD
		[ClientCallable]
		public string ContentTypeAssociationHistoryListName
		{
			get
			{
				return this.m_historyListName;
			}
			set
			{
				this.m_historyListName = value;
			}
		}

		// Token: 0x0400F0FF RID: 61695
		private SPWorkflowTemplate m_template;

		// Token: 0x0400F100 RID: 61696
		private string m_name;

		// Token: 0x0400F101 RID: 61697
		private SPList m_taskList;

		// Token: 0x0400F102 RID: 61698
		private string m_taskListName;

		// Token: 0x0400F103 RID: 61699
		private SPList m_historyList;

		// Token: 0x0400F104 RID: 61700
		private string m_historyListName;
	}
}
