using System;
using System.IO;
using System.Reflection;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024F7 RID: 9463
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPWorkflowPendingEventCollection : SPBaseCollection, ISPWorkItemHost
	{
		// Token: 0x060172E9 RID: 94953 RVA: 0x008D82BC File Offset: 0x008D64BC
		internal SPWorkflowPendingEventCollection(SPWorkflow workflow)
		{
			this.m_workflow = workflow;
			this.m_workItems = new SPWorkItemCollection(this, workflow.ParentWeb, workflow.ParentList, SPWorkflowGUIDs.WorkItemHostType, workflow.ListId);
			base.OnAddDelayDirtyUpdate += this.m_workItems.AddDelayDirtyUpdate;
			base.OnRemoveDelayDirtyUpdate += this.m_workItems.RemoveDelayDirtyUpdate;
		}

		// Token: 0x060172EA RID: 94954 RVA: 0x008D8328 File Offset: 0x008D6528
		internal SPWorkflowPendingEventCollection(SPWorkflow workflow, SPWorkItemCollection workItems)
		{
			this.m_workflow = workflow;
			this.m_bProcessing = true;
			this.m_workItems = workItems;
			base.OnAddDelayDirtyUpdate += this.m_workItems.AddDelayDirtyUpdate;
			base.OnRemoveDelayDirtyUpdate += this.m_workItems.RemoveDelayDirtyUpdate;
		}

		// Token: 0x17006EE8 RID: 28392
		public SPWorkflowEvent this[int index]
		{
			get
			{
				return this.WorkItemToWorkflowEvent(this.m_workItems[index]);
			}
		}

		// Token: 0x17006EE9 RID: 28393
		public SPWorkflowEvent this[Guid eventId]
		{
			get
			{
				return this.WorkItemToWorkflowEvent(this.m_workItems[eventId]);
			}
		}

		// Token: 0x060172ED RID: 94957 RVA: 0x008D83A8 File Offset: 0x008D65A8
		internal SPWorkflowEvent WorkItemToWorkflowEvent(SPWorkItem workItem)
		{
			SPWorkflowEvent spworkflowEvent = null;
			if (workItem != null)
			{
				if (workItem.SubType == SPWorkflowGUIDs.WorkflowTimerType)
				{
					spworkflowEvent = new SPWorkflowEvent(this.m_workflow.InstanceId);
					spworkflowEvent.RunAsUserId = this.m_workflow.Author;
					spworkflowEvent.EventType = SPWorkflowGUIDs.WorkflowTimerType;
				}
				else if (workItem.SubType == Guid.Empty && workItem.BinaryPayload != null)
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new MemoryStream(workItem.BinaryPayload)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
						spworkflowEvent = new SPWorkflowEvent();
						spworkflowEvent.SetStateXml(xmlDocument);
						spworkflowEvent.WorkItem = workItem;
					}
				}
			}
			workItem.HydratedPayload = spworkflowEvent;
			return spworkflowEvent;
		}

		// Token: 0x060172EE RID: 94958 RVA: 0x008D8478 File Offset: 0x008D6678
		internal SPWorkItem Enqueue(SPWorkflowEvent workflowEvent, DateTime deliveryTime, SPWorkflowRunOptionsInternal runOptions)
		{
			bool flag = SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.ProcessNewEvents);
			SPWorkItem spworkItem;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				XmlDocument stateXml = workflowEvent.GetStateXml();
				stateXml.Save(memoryStream);
				if (flag)
				{
					this.BeginProcessing();
				}
				this.m_bForceSynchronous = SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.Synchronous) && !SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.AllowThrottle);
				spworkItem = this.m_workItems.Add(deliveryTime, workflowEvent.Id, Guid.Empty, this.m_workflow.ItemId, this.m_workflow.InstanceId, this.m_workflow.ItemGuid, true, this.m_workflow.Author, memoryStream.ToArray(), null, flag, true);
			}
			spworkItem.HydratedPayload = workflowEvent;
			return spworkItem;
		}

		// Token: 0x060172EF RID: 94959 RVA: 0x008D853C File Offset: 0x008D673C
		public void BeginProcessing()
		{
			if (!this.m_bProcessing)
			{
				this.m_workItems.MakeDirty();
				this.m_bProcessing = true;
				this.m_bProcessingOwner = true;
			}
		}

		// Token: 0x060172F0 RID: 94960 RVA: 0x008D8560 File Offset: 0x008D6760
		public bool EndProcessing()
		{
			bool flag = false;
			if (this.m_bProcessing)
			{
				Guid parentId = this.m_workItems.ParentId;
				Guid workItemType = this.m_workItems.WorkItemType;
				Guid instanceId = this.m_workflow.InstanceId;
				flag = this.m_workItems.RevertInProgressWorkItems(Guid.Empty, parentId, workItemType, instanceId, this.m_bProcessingOwner);
				this.m_bProcessing = false;
			}
			return flag;
		}

		// Token: 0x060172F1 RID: 94961 RVA: 0x008D85C0 File Offset: 0x008D67C0
		internal void DeleteAllUnhandled()
		{
			if (this.m_bProcessing)
			{
				Guid parentId = this.m_workItems.ParentId;
				Guid workItemType = this.m_workItems.WorkItemType;
				Guid instanceId = this.m_workflow.InstanceId;
				this.m_workItems.DeleteInProgressWorkItems(parentId, workItemType, instanceId);
				this.m_bProcessing = false;
			}
		}

		// Token: 0x060172F2 RID: 94962 RVA: 0x008D860E File Offset: 0x008D680E
		internal void Delete(Guid siteId, Guid id)
		{
			this.m_workItems.DeleteWorkItem(siteId, id);
		}

		// Token: 0x17006EEA RID: 28394
		// (get) Token: 0x060172F3 RID: 94963 RVA: 0x008D861D File Offset: 0x008D681D
		public bool IsProcessing
		{
			get
			{
				return this.m_bProcessing;
			}
		}

		// Token: 0x17006EEB RID: 28395
		// (get) Token: 0x060172F4 RID: 94964 RVA: 0x008D8625 File Offset: 0x008D6825
		public override int Count
		{
			get
			{
				return this.m_workItems.Count;
			}
		}

		// Token: 0x17006EEC RID: 28396
		// (get) Token: 0x060172F5 RID: 94965 RVA: 0x008D8632 File Offset: 0x008D6832
		internal override bool IsDirty
		{
			get
			{
				return this.m_workItems.IsDirty;
			}
		}

		// Token: 0x060172F6 RID: 94966 RVA: 0x008D863F File Offset: 0x008D683F
		internal override object ItemAtIndex(int index)
		{
			return this[index];
		}

		// Token: 0x060172F7 RID: 94967 RVA: 0x008D8648 File Offset: 0x008D6848
		internal override void Undirty()
		{
			this.m_workItems.Undirty();
		}

		// Token: 0x17006EED RID: 28397
		// (get) Token: 0x060172F8 RID: 94968 RVA: 0x008D8655 File Offset: 0x008D6855
		internal override bool DelayDirtyUpdate
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060172F9 RID: 94969 RVA: 0x008D8658 File Offset: 0x008D6858
		public void GetWorkItems(SPWorkItemCollection workItems, out uint columnCount, out uint rowCount, out object variantWorkItems)
		{
			columnCount = 0U;
			rowCount = 0U;
			variantWorkItems = null;
			try
			{
				SPList parentList = this.m_workflow.ParentList;
				SPWeb parentWeb = this.m_workflow.ParentWeb;
				if (parentWeb == null)
				{
					throw new ArgumentNullException();
				}
				SPRequest request = parentWeb.Request;
				if (parentList != null)
				{
					SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
				}
				Guid guid = ((parentList != null) ? parentList.ID : parentWeb.ID);
				Guid workItemHostType = SPWorkflowGUIDs.WorkItemHostType;
				Guid instanceId = this.m_workflow.InstanceId;
				Guid empty = Guid.Empty;
				if (this.m_bProcessing)
				{
					request.GetRunnableWorkItemsAsSafeArray(workItems.ProcessingId, parentWeb.Url, ref workItemHostType, ref instanceId, SPWebService.ContentService.WorkflowEventDeliveryBatchSize, this.m_bForceSynchronous ? 0 : SPWebService.ContentService.WorkflowEventDeliveryThrottle, out columnCount, out rowCount, out variantWorkItems);
				}
				else
				{
					request.GetWorkItemsAsSafeArray(parentWeb.Url, ref guid, ref workItemHostType, ref instanceId, out columnCount, out rowCount, out variantWorkItems);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946303796U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "GetWorkItems: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060172FA RID: 94970 RVA: 0x008D8770 File Offset: 0x008D6970
		void ISPWorkItemHost.GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060172FB RID: 94971 RVA: 0x008D8777 File Offset: 0x008D6977
		void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060172FC RID: 94972 RVA: 0x008D877E File Offset: 0x008D697E
		void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0400F022 RID: 61474
		private SPWorkflow m_workflow;

		// Token: 0x0400F023 RID: 61475
		private SPWorkItemCollection m_workItems;

		// Token: 0x0400F024 RID: 61476
		private bool m_bProcessing;

		// Token: 0x0400F025 RID: 61477
		private bool m_bProcessingOwner;

		// Token: 0x0400F026 RID: 61478
		private bool m_bForceSynchronous;
	}
}
