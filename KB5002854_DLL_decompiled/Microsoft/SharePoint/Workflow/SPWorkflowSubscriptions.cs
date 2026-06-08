using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowSubscriptions : SPEventReceiverDefinitionCollection, ISPEventReceiversHost
{
	private SPWorkflow m_workflow;

	private Collection<int> m_taskItemIds;

	public Guid GetReceiverHostId => m_workflow.ListId;

	internal SPWorkflowSubscriptions(SPWorkflow workflow)
		: base(workflow.ParentWeb, SPEventHostType.Workflow, workflow.InstanceId, null)
	{
		m_workflow = workflow;
	}

	public void AddEventReceiverCallback(SPEventReceiverDefinition eventReceiverDefinition, SPList contextList)
	{
		ULS.SendTraceTag(1878160u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Setting up workflow event receiver for instance: {0} on list {1}", m_workflow.InstanceId, contextList.ID);
		eventReceiverDefinition.ContextCollectionId = m_workflow.InstanceId;
		eventReceiverDefinition.HostId = m_workflow.InstanceId;
		eventReceiverDefinition.HostType = SPEventHostType.Workflow;
		if (contextList != null)
		{
			eventReceiverDefinition.ParentHostId = contextList.ID;
			eventReceiverDefinition.ParentHostType = SPEventHostType.WorkflowList;
		}
	}

	public void FetchEventReceivers(out int count, out object variantEventReceivers)
	{
		count = 0;
		variantEventReceivers = null;
		base.Web.Request.GetContextEventReceivers(base.Web.Url, m_workflow.InstanceId, out var pdwColCount, out var pdwRowCount, out variantEventReceivers);
		count = (int)pdwRowCount;
		if (pdwColCount != 31 || base.Web.Site.ContentDatabase.SupportsEventUrlUse)
		{
			return;
		}
		object[,] array = (object[,])variantEventReceivers;
		object[,] array2 = new object[32u, pdwRowCount];
		for (int i = 0; i < pdwRowCount; i++)
		{
			for (int j = 0; (long)j < 32L; j++)
			{
				if ((long)j < 26L)
				{
					array2[j, i] = array[j, i];
				}
				else if ((long)j > 26L)
				{
					array2[j, i] = array[j - 1, i];
				}
				else if ((long)j == 26)
				{
					array2[j, i] = SPEventReceiverUrlUse.Default;
				}
			}
		}
		variantEventReceivers = array2;
		pdwColCount = 32u;
	}

	public Collection<int> GetTaskItemIds()
	{
		if (m_taskItemIds == null)
		{
			HybridDictionary hybridDictionary = new HybridDictionary();
			m_taskItemIds = new Collection<int>();
			{
				IEnumerator enumerator = GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						SPEventReceiverDefinition sPEventReceiverDefinition = (SPEventReceiverDefinition)enumerator.Current;
						if (sPEventReceiverDefinition.ContextId == SPWorkflowGUIDs.WorkflowTaskType && !hybridDictionary.Contains(sPEventReceiverDefinition.ContextItemId))
						{
							hybridDictionary.Add(sPEventReceiverDefinition.ContextItemId, null);
							m_taskItemIds.Add(sPEventReceiverDefinition.ContextItemId);
						}
					}
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
		}
		return m_taskItemIds;
	}

	public void DirtyEventReceivers()
	{
		m_taskItemIds = null;
		m_workflow.DirtyEventReceivers();
	}
}
