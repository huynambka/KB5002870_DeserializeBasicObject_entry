using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPWorkflowCollection : SPBaseCollection
{
	internal enum Schema
	{
		Id,
		TemplateId,
		ListId,
		SiteId,
		WebId,
		ItemId,
		ItemGUID,
		TaskListId,
		AdminTaskListId,
		Author,
		Modified,
		Created,
		StatusVersion,
		Status1,
		Status2,
		Status3,
		Status4,
		Status5,
		Status6,
		Status7,
		Status8,
		Status9,
		Status10,
		TextStatus1,
		TextStatus2,
		TextStatus3,
		TextStatus4,
		TextStatus5,
		Modifications,
		ActivityDetails,
		CorrelationId,
		InstanceData,
		InstanceDataSize,
		InternalState,
		ProcessingId,
		Max
	}

	private bool m_bDataInitialized;

	private uint m_dwCount;

	private object[,] m_arrData;

	private Collection<Guid> m_instanceIDs;

	private SPListItem m_item;

	private SPList m_list;

	private SPWeb m_fetchWeb;

	private Guid m_fetchTemplateId = Guid.Empty;

	private HybridDictionary m_workflowDict;

	private SPWorkflowState m_inclusiveFilterStates = SPWorkflowState.All;

	private SPWorkflowState m_exclusiveFilterStates;

	private int m_rowCountLimit;

	private int m_rowLimitFlags;

	public SPWorkflow this[int index]
	{
		get
		{
			if (!m_bDataInitialized)
			{
				FetchData();
			}
			if (index >= 0 && index < m_dwCount && m_dwCount != 0)
			{
				if (m_fetchWeb == null)
				{
					return new SPWorkflow(m_list, m_item, m_arrData, (uint)index);
				}
				return new SPWorkflow(m_fetchWeb, m_arrData, (uint)index);
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public string Xml
	{
		get
		{
			if (!m_bDataInitialized)
			{
				FetchData();
			}
			StringBuilder stringBuilder = new StringBuilder("<Workflows>");
			for (int i = 0; i < m_dwCount; i++)
			{
				stringBuilder.Append(this[i].Xml);
			}
			stringBuilder.Append("</Workflows>");
			return stringBuilder.ToString();
		}
	}

	public SPWorkflowState InclusiveFilterStates => m_inclusiveFilterStates;

	public SPWorkflowState ExclusiveFilterStates => m_exclusiveFilterStates;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_bDataInitialized)
			{
				try
				{
					FetchData();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946303797u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "SPWorkflowCollection.Count: {0}", ex.ToString());
					m_dwCount = 0u;
				}
			}
			return (int)m_dwCount;
		}
	}

	internal override bool IsDirty => !m_bDataInitialized;

	public SPWorkflow this[Guid instanceId]
	{
		get
		{
			if (IsDirty)
			{
				SPList sPList = ((m_item != null) ? m_item.ParentList : m_list);
				if (sPList != null && sPList.ParentWeb != null)
				{
					SPWeb parentWeb = sPList.ParentWeb;
					SPWorkflow sPWorkflow = null;
					if (m_workflowDict == null)
					{
						m_workflowDict = new HybridDictionary();
					}
					else if (m_workflowDict.Contains(instanceId))
					{
						sPWorkflow = (SPWorkflow)m_workflowDict[instanceId];
					}
					if (sPWorkflow == null)
					{
						sPWorkflow = new SPWorkflow(parentWeb, instanceId);
						m_workflowDict.Add(instanceId, sPWorkflow);
					}
					return sPWorkflow;
				}
			}
			if (m_workflowDict == null)
			{
				m_workflowDict = new HybridDictionary();
				{
					IEnumerator enumerator = GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SPWorkflow sPWorkflow2 = (SPWorkflow)enumerator.Current;
							m_workflowDict.Add(sPWorkflow2.InstanceId, sPWorkflow2);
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
			return (SPWorkflow)m_workflowDict[instanceId];
		}
	}

	public SPWorkflowCollection(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		m_item = item;
	}

	public SPWorkflowCollection(SPListItem item, SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates)
		: this(item, inclusiveFilterStates, exclusiveFilterStates, 0, ascending: false)
	{
	}

	public SPWorkflowCollection(SPListItem item, SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates, int rowCountLimit, bool ascending)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		m_inclusiveFilterStates = inclusiveFilterStates;
		m_exclusiveFilterStates = exclusiveFilterStates;
		m_rowCountLimit = rowCountLimit;
		m_rowLimitFlags = (ascending ? 1 : 0);
		m_item = item;
	}

	public SPWorkflowCollection(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException();
		}
		m_list = list;
	}

	public SPWorkflowCollection(SPList list, Guid associationId)
	{
		if (list == null || associationId == Guid.Empty)
		{
			throw new ArgumentNullException();
		}
		m_list = list;
		m_fetchTemplateId = associationId;
	}

	public SPWorkflowCollection(SPWeb web)
		: this(web, SPWorkflowState.All, SPWorkflowState.None, 0, descending: false)
	{
	}

	public SPWorkflowCollection(SPWeb web, SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates, int rowCountLimit, bool descending)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		m_inclusiveFilterStates = inclusiveFilterStates;
		m_exclusiveFilterStates = exclusiveFilterStates;
		m_rowCountLimit = rowCountLimit;
		m_rowLimitFlags = ((!descending) ? 1 : 0);
		m_fetchWeb = web;
	}

	public Collection<Guid> GetInstanceIds()
	{
		if (m_instanceIDs == null)
		{
			if (IsDirty)
			{
				Undirty();
			}
			m_instanceIDs = new Collection<Guid>();
			{
				IEnumerator enumerator = GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						SPWorkflow sPWorkflow = (SPWorkflow)enumerator.Current;
						m_instanceIDs.Add(sPWorkflow.InstanceId);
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
		return m_instanceIDs;
	}

	private void FetchData()
	{
		uint pdwColCount = 0u;
		uint pdwRowCount = 0u;
		object pvarDataSet = null;
		SPList sPList = ((m_item != null) ? m_item.ParentList : m_list);
		if (sPList == null)
		{
			SPWeb fetchWeb = m_fetchWeb;
			SPRequest request = fetchWeb.Request;
			Guid pWorkflowInstanceId = Guid.Empty;
			Guid pGuidTemplateId = Guid.Empty;
			request.GetSiteWorkflowsAsSafeArray(fetchWeb.Url, ref pWorkflowInstanceId, ref pGuidTemplateId, (int)m_inclusiveFilterStates, (int)m_exclusiveFilterStates, m_rowCountLimit, m_rowLimitFlags, out pdwColCount, out pdwRowCount, out pvarDataSet);
		}
		else if (sPList.WorkflowsAssociated)
		{
			SPWeb parentWeb = sPList.ParentWeb;
			SPRequest request2 = parentWeb.Request;
			Guid pWorkflowInstanceId2 = Guid.Empty;
			Guid pGuidTemplateId2 = Guid.Empty;
			if (m_fetchTemplateId != Guid.Empty)
			{
				pGuidTemplateId2 = m_fetchTemplateId;
			}
			SPSecurity.SetListInHttpContext(HttpContext.Current, sPList.InternalName);
			request2.GetListItemWorkflowsAsSafeArray(parentWeb.Url, sPList.InternalName, (m_item != null) ? Convert.ToInt32(m_item.ID) : (-1), ref pWorkflowInstanceId2, ref pGuidTemplateId2, (int)m_inclusiveFilterStates, (int)m_exclusiveFilterStates, m_rowCountLimit, m_rowLimitFlags, out pdwColCount, out pdwRowCount, out pvarDataSet);
		}
		InitFromArrData(pdwColCount, pdwRowCount, pvarDataSet);
	}

	internal void InitFromArrData(uint iColCount, uint idwCount, object variant)
	{
		MakeDirty();
		m_bDataInitialized = true;
		if (variant != null && idwCount != 0)
		{
			m_arrData = (object[,])variant;
			m_dwCount = idwCount;
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		if (!m_bDataInitialized)
		{
			FetchData();
		}
	}

	internal void MakeDirty()
	{
		m_bDataInitialized = false;
		m_workflowDict = null;
		m_instanceIDs = null;
		m_arrData = null;
		m_dwCount = 0u;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPWorkflow[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}
}
