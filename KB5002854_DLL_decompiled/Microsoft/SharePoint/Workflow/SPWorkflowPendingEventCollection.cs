using System;
using System.IO;
using System.Reflection;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Workflow;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWorkflowPendingEventCollection : SPBaseCollection, ISPWorkItemHost
{
	private SPWorkflow m_workflow;

	private SPWorkItemCollection m_workItems;

	private bool m_bProcessing;

	private bool m_bProcessingOwner;

	private bool m_bForceSynchronous;

	public SPWorkflowEvent this[int index] => WorkItemToWorkflowEvent(m_workItems[index]);

	public SPWorkflowEvent this[Guid eventId] => WorkItemToWorkflowEvent(m_workItems[eventId]);

	public bool IsProcessing => m_bProcessing;

	public override int Count => m_workItems.Count;

	internal override bool IsDirty => m_workItems.IsDirty;

	internal override bool DelayDirtyUpdate => true;

	internal SPWorkflowPendingEventCollection(SPWorkflow workflow)
	{
		m_workflow = workflow;
		m_workItems = new SPWorkItemCollection(this, workflow.ParentWeb, workflow.ParentList, SPWorkflowGUIDs.WorkItemHostType, workflow.ListId);
		base.OnAddDelayDirtyUpdate += m_workItems.AddDelayDirtyUpdate;
		base.OnRemoveDelayDirtyUpdate += m_workItems.RemoveDelayDirtyUpdate;
	}

	internal SPWorkflowPendingEventCollection(SPWorkflow workflow, SPWorkItemCollection workItems)
	{
		m_workflow = workflow;
		m_bProcessing = true;
		m_workItems = workItems;
		base.OnAddDelayDirtyUpdate += m_workItems.AddDelayDirtyUpdate;
		base.OnRemoveDelayDirtyUpdate += m_workItems.RemoveDelayDirtyUpdate;
	}

	internal SPWorkflowEvent WorkItemToWorkflowEvent(SPWorkItem workItem)
	{
		SPWorkflowEvent sPWorkflowEvent = null;
		if (workItem != null)
		{
			if (workItem.SubType == SPWorkflowGUIDs.WorkflowTimerType)
			{
				sPWorkflowEvent = new SPWorkflowEvent(m_workflow.InstanceId);
				sPWorkflowEvent.RunAsUserId = m_workflow.Author;
				sPWorkflowEvent.EventType = SPWorkflowGUIDs.WorkflowTimerType;
			}
			else if (workItem.SubType == Guid.Empty && workItem.BinaryPayload != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(new MemoryStream(workItem.BinaryPayload));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
				sPWorkflowEvent = new SPWorkflowEvent();
				sPWorkflowEvent.SetStateXml(xmlDocument);
				sPWorkflowEvent.WorkItem = workItem;
			}
		}
		workItem.HydratedPayload = sPWorkflowEvent;
		return sPWorkflowEvent;
	}

	internal SPWorkItem Enqueue(SPWorkflowEvent workflowEvent, DateTime deliveryTime, SPWorkflowRunOptionsInternal runOptions)
	{
		bool flag = SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.ProcessNewEvents);
		SPWorkItem sPWorkItem;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			XmlDocument stateXml = workflowEvent.GetStateXml();
			stateXml.Save(memoryStream);
			if (flag)
			{
				BeginProcessing();
			}
			m_bForceSynchronous = SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.Synchronous) && !SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.AllowThrottle);
			sPWorkItem = m_workItems.Add(deliveryTime, workflowEvent.Id, Guid.Empty, m_workflow.ItemId, m_workflow.InstanceId, m_workflow.ItemGuid, rememberWebId: true, m_workflow.Author, memoryStream.ToArray(), null, flag, autoDeleteOldUnprocessedEvents: true);
		}
		sPWorkItem.HydratedPayload = workflowEvent;
		return sPWorkItem;
	}

	public void BeginProcessing()
	{
		if (!m_bProcessing)
		{
			m_workItems.MakeDirty();
			m_bProcessing = true;
			m_bProcessingOwner = true;
		}
	}

	public bool EndProcessing()
	{
		bool result = false;
		if (m_bProcessing)
		{
			Guid parentId = m_workItems.ParentId;
			Guid workItemType = m_workItems.WorkItemType;
			Guid instanceId = m_workflow.InstanceId;
			result = m_workItems.RevertInProgressWorkItems(Guid.Empty, parentId, workItemType, instanceId, m_bProcessingOwner);
			m_bProcessing = false;
		}
		return result;
	}

	internal void DeleteAllUnhandled()
	{
		if (m_bProcessing)
		{
			Guid parentId = m_workItems.ParentId;
			Guid workItemType = m_workItems.WorkItemType;
			Guid instanceId = m_workflow.InstanceId;
			m_workItems.DeleteInProgressWorkItems(parentId, workItemType, instanceId);
			m_bProcessing = false;
		}
	}

	internal void Delete(Guid siteId, Guid id)
	{
		m_workItems.DeleteWorkItem(siteId, id);
	}

	internal override object ItemAtIndex(int index)
	{
		return this[index];
	}

	internal override void Undirty()
	{
		m_workItems.Undirty();
	}

	public void GetWorkItems(SPWorkItemCollection workItems, out uint columnCount, out uint rowCount, out object variantWorkItems)
	{
		columnCount = 0u;
		rowCount = 0u;
		variantWorkItems = null;
		try
		{
			SPList parentList = m_workflow.ParentList;
			SPWeb parentWeb = m_workflow.ParentWeb;
			if (parentWeb == null)
			{
				throw new ArgumentNullException();
			}
			SPRequest request = parentWeb.Request;
			if (parentList != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
			}
			Guid pParentId = parentList?.ID ?? parentWeb.ID;
			Guid pWorkItemType = SPWorkflowGUIDs.WorkItemHostType;
			Guid pBatchId = m_workflow.InstanceId;
			_ = Guid.Empty;
			if (m_bProcessing)
			{
				request.GetRunnableWorkItemsAsSafeArray(workItems.ProcessingId, parentWeb.Url, ref pWorkItemType, ref pBatchId, SPWebService.ContentService.WorkflowEventDeliveryBatchSize, (!m_bForceSynchronous) ? SPWebService.ContentService.WorkflowEventDeliveryThrottle : 0, out columnCount, out rowCount, out variantWorkItems);
			}
			else
			{
				request.GetWorkItemsAsSafeArray(parentWeb.Url, ref pParentId, ref pWorkItemType, ref pBatchId, out columnCount, out rowCount, out variantWorkItems);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946303796u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "GetWorkItems: {0}", ex.ToString());
		}
	}

	void ISPWorkItemHost.GetWorkItemsForUser(SPWorkItemCollection workItems, int userId, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		throw new NotImplementedException();
	}

	void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		throw new NotSupportedException();
	}

	void ISPWorkItemHost.GetWorkItemsWithPayload(SPWorkItemCollection workItems, int userId, Guid subType, string textPayload, bool getFutureWorkItems, out uint dwColCount, out uint dwRowCount, out object varWorkItems)
	{
		throw new NotImplementedException();
	}
}
