using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024ED RID: 9453
	internal class SPWorkflowSubscriptions : SPEventReceiverDefinitionCollection, ISPEventReceiversHost
	{
		// Token: 0x06017238 RID: 94776 RVA: 0x008D571A File Offset: 0x008D391A
		internal SPWorkflowSubscriptions(SPWorkflow workflow)
			: base(workflow.ParentWeb, SPEventHostType.Workflow, workflow.InstanceId, null)
		{
			this.m_workflow = workflow;
		}

		// Token: 0x17006E91 RID: 28305
		// (get) Token: 0x06017239 RID: 94777 RVA: 0x008D5737 File Offset: 0x008D3937
		public Guid GetReceiverHostId
		{
			get
			{
				return this.m_workflow.ListId;
			}
		}

		// Token: 0x0601723A RID: 94778 RVA: 0x008D5744 File Offset: 0x008D3944
		public void AddEventReceiverCallback(SPEventReceiverDefinition eventReceiverDefinition, SPList contextList)
		{
			ULS.SendTraceTag(1878160U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Setting up workflow event receiver for instance: {0} on list {1}", new object[]
			{
				this.m_workflow.InstanceId,
				contextList.ID
			});
			eventReceiverDefinition.ContextCollectionId = this.m_workflow.InstanceId;
			eventReceiverDefinition.HostId = this.m_workflow.InstanceId;
			eventReceiverDefinition.HostType = SPEventHostType.Workflow;
			if (contextList != null)
			{
				eventReceiverDefinition.ParentHostId = contextList.ID;
				eventReceiverDefinition.ParentHostType = SPEventHostType.WorkflowList;
			}
		}

		// Token: 0x0601723B RID: 94779 RVA: 0x008D57D0 File Offset: 0x008D39D0
		public void FetchEventReceivers(out int count, out object variantEventReceivers)
		{
			count = 0;
			variantEventReceivers = null;
			uint num;
			uint num2;
			base.Web.Request.GetContextEventReceivers(base.Web.Url, this.m_workflow.InstanceId, out num, out num2, out variantEventReceivers);
			count = (int)num2;
			if (num == 31U && !base.Web.Site.ContentDatabase.SupportsEventUrlUse)
			{
				object[,] array = (object[,])variantEventReceivers;
				object[,] array2 = new object[(int)((UIntPtr)32), (int)((UIntPtr)num2)];
				int num3 = 0;
				while ((long)num3 < (long)((ulong)num2))
				{
					int num4 = 0;
					while ((long)num4 < 32L)
					{
						if ((long)num4 < 26L)
						{
							array2[num4, num3] = array[num4, num3];
						}
						else if ((long)num4 > 26L)
						{
							array2[num4, num3] = array[num4 - 1, num3];
						}
						else if ((long)num4 == 26L)
						{
							array2[num4, num3] = SPEventReceiverUrlUse.Default;
						}
						num4++;
					}
					num3++;
				}
				variantEventReceivers = array2;
				num = 32U;
			}
		}

		// Token: 0x0601723C RID: 94780 RVA: 0x008D58C8 File Offset: 0x008D3AC8
		public Collection<int> GetTaskItemIds()
		{
			if (this.m_taskItemIds == null)
			{
				HybridDictionary hybridDictionary = new HybridDictionary();
				this.m_taskItemIds = new Collection<int>();
				foreach (object obj in this)
				{
					SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
					if (speventReceiverDefinition.ContextId == SPWorkflowGUIDs.WorkflowTaskType && !hybridDictionary.Contains(speventReceiverDefinition.ContextItemId))
					{
						hybridDictionary.Add(speventReceiverDefinition.ContextItemId, null);
						this.m_taskItemIds.Add(speventReceiverDefinition.ContextItemId);
					}
				}
			}
			return this.m_taskItemIds;
		}

		// Token: 0x0601723D RID: 94781 RVA: 0x008D5980 File Offset: 0x008D3B80
		public void DirtyEventReceivers()
		{
			this.m_taskItemIds = null;
			this.m_workflow.DirtyEventReceivers();
		}

		// Token: 0x0400EFD3 RID: 61395
		private SPWorkflow m_workflow;

		// Token: 0x0400EFD4 RID: 61396
		private Collection<int> m_taskItemIds;
	}
}
