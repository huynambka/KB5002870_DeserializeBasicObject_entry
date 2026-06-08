using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPWorkflowTaskCollection : SPBaseCollection
{
	private Collection<SPWorkflowInternalTaskCollection> m_allTaskListTasks = new Collection<SPWorkflowInternalTaskCollection>();

	private int m_dwTotal;

	public string Xml
	{
		get
		{
			SPChunkedStringBuffer strXml = new SPChunkedStringBuffer();
			strXml.Append("<xml xmlns:s=\"uuid:BDC6E3F0-6DA3-11d1-A2A3-00AA00C14882\" xmlns:dt=\"uuid:C2F41010-65B3-11d1-A29F-00AA00C14882\" xmlns:rs=\"urn:schemas-microsoft-com:rowset\" xmlns:z=\"#RowsetSchema\">");
			strXml.Append("<rs:data ItemCount=\"");
			strXml.Append(Count.ToString(CultureInfo.InvariantCulture));
			strXml.Append("\">");
			Dictionary<string, string> dictionary = new Dictionary<string, string>(4);
			XmlHelperFlags flags = XmlHelperFlags.AllProperties | XmlHelperFlags.AllowRichText | XmlHelperFlags.Workflow;
			for (int i = 0; i < m_allTaskListTasks.Count; i++)
			{
				SPWorkflowInternalTaskCollection sPWorkflowInternalTaskCollection = m_allTaskListTasks[i];
				dictionary["ows_TaskListId"] = sPWorkflowInternalTaskCollection.List.ID.ToString(null, CultureInfo.InvariantCulture);
				for (int j = 0; j < sPWorkflowInternalTaskCollection.Count; j++)
				{
					dictionary["ows_EditFormURL"] = SPWorkflowTask.GetEditFormUrlForTask(sPWorkflowInternalTaskCollection[j]);
					dictionary["ows_WorkflowFormURL"] = SPWorkflowTask.GetWorkflowFormUrlForTask(sPWorkflowInternalTaskCollection[j]);
					dictionary["ows_FormData"] = SPEncode.HtmlEncode(SPWorkflowTask.GetWorkflowFormDataForTask(sPWorkflowInternalTaskCollection[j]));
					sPWorkflowInternalTaskCollection.XmlHelperCore(ref strXml, j, null, dictionary, null, flags);
				}
			}
			strXml.Append("</rs:data></xml>");
			return strXml.ToString();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public XmlDocument XmlDoc
	{
		get
		{
			XmlDocument xmlDocument = new XmlDocument();
			using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(Xml));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
			return xmlDocument;
		}
	}

	public SPWorkflowTask this[int index] => (SPWorkflowTask)ItemAtIndex(index);

	public SPWorkflowTask this[Guid uniqueId]
	{
		get
		{
			foreach (SPWorkflowInternalTaskCollection allTaskListTask in m_allTaskListTasks)
			{
				try
				{
					return (SPWorkflowTask)allTaskListTask[uniqueId];
				}
				catch
				{
				}
			}
			throw new ArgumentException();
		}
	}

	internal override bool IsDirty
	{
		get
		{
			foreach (SPWorkflowInternalTaskCollection allTaskListTask in m_allTaskListTasks)
			{
				if (allTaskListTask.IsDirty)
				{
					return true;
				}
			}
			return false;
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (IsDirty)
			{
				Undirty();
			}
			return m_dwTotal;
		}
	}

	public SPWorkflowTaskCollection(SPListItem item, SPWorkflowFilter filter)
	{
		SPWorkflowCollection itemWorkflows = SPGlobal.WorkflowManager.GetItemWorkflows(item, filter);
		Init(itemWorkflows, filter);
	}

	public SPWorkflowTaskCollection(SPWorkflowCollection workflows, SPWorkflowFilter filter)
	{
		Init(workflows, filter);
	}

	internal SPWorkflowTaskCollection(SPWorkflow workflow, SPWorkflowFilter filter)
	{
		if (workflow == null)
		{
			throw new ArgumentNullException();
		}
		bool flag = false;
		if (filter != null)
		{
			if ((workflow.InternalState & filter.InclusiveFilterStates) == 0)
			{
				flag = true;
			}
			if ((workflow.InternalState & filter.ExclusiveFilterStates) != SPWorkflowState.None)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			SPWorkflowInternalTaskCollection sPWorkflowInternalTaskCollection = new SPWorkflowInternalTaskCollection(workflow.TaskList, workflow.InstanceId, filter);
			m_allTaskListTasks.Add(sPWorkflowInternalTaskCollection);
			if (!sPWorkflowInternalTaskCollection.IsDirty)
			{
				m_dwTotal = sPWorkflowInternalTaskCollection.Count;
			}
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected void Init(SPWorkflowCollection workflows, SPWorkflowFilter filter)
	{
		if (workflows == null || workflows.Count == 0)
		{
			return;
		}
		HybridDictionary hybridDictionary = new HybridDictionary();
		SPWeb parentWeb = workflows[0].ParentWeb;
		foreach (SPWorkflow workflow in workflows)
		{
			Guid taskListId = workflow.TaskListId;
			if (!(taskListId == Guid.Empty) && (filter == null || ((workflow.InternalState & filter.InclusiveFilterStates) != SPWorkflowState.None && (workflow.InternalState & filter.ExclusiveFilterStates) == 0)))
			{
				Collection<Guid> collection;
				if (!hybridDictionary.Contains(taskListId))
				{
					collection = new Collection<Guid>();
					hybridDictionary.Add(taskListId, collection);
				}
				else
				{
					collection = (Collection<Guid>)hybridDictionary[taskListId];
				}
				if (!collection.Contains(workflow.InstanceId))
				{
					collection.Add(workflow.InstanceId);
				}
			}
		}
		HybridDictionary hybridDictionary2 = new HybridDictionary();
		SPListCollection sPListCollection = ((!parentWeb.Lists.IsDirty) ? parentWeb.Lists : new SPListCollection(parentWeb, SPListTemplateType.Tasks));
		foreach (DictionaryEntry item in hybridDictionary)
		{
			try
			{
				Guid guid = (Guid)item.Key;
				SPList sPList = null;
				if (hybridDictionary2.Contains(guid))
				{
					sPList = (SPList)hybridDictionary2[guid];
				}
				if (sPList == null)
				{
					sPList = sPListCollection[guid];
				}
				if (sPList != null)
				{
					hybridDictionary2.Add(guid, sPList);
					SPWorkflowInternalTaskCollection sPWorkflowInternalTaskCollection = new SPWorkflowInternalTaskCollection(sPList, (Collection<Guid>)item.Value, filter);
					m_allTaskListTasks.Add(sPWorkflowInternalTaskCollection);
					m_dwTotal += sPWorkflowInternalTaskCollection.Count;
				}
			}
			catch
			{
			}
		}
	}

	internal override object ItemAtIndex(int iIndex)
	{
		foreach (SPWorkflowInternalTaskCollection allTaskListTask in m_allTaskListTasks)
		{
			if (iIndex < allTaskListTask.Count)
			{
				return allTaskListTask[iIndex];
			}
			iIndex -= allTaskListTask.Count;
			if (iIndex < 0)
			{
				break;
			}
		}
		throw new ArgumentOutOfRangeException();
	}

	public void Delete(int iIndex)
	{
		foreach (SPWorkflowInternalTaskCollection allTaskListTask in m_allTaskListTasks)
		{
			if (iIndex < allTaskListTask.Count)
			{
				allTaskListTask.Delete(iIndex);
				return;
			}
			iIndex -= allTaskListTask.Count;
			if (iIndex < 0)
			{
				break;
			}
		}
		throw new ArgumentOutOfRangeException();
	}

	internal override void Undirty()
	{
		m_dwTotal = 0;
		foreach (SPWorkflowInternalTaskCollection allTaskListTask in m_allTaskListTasks)
		{
			m_dwTotal += allTaskListTask.Count;
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPWorkflowTask[] array, int index)
	{
		foreach (SPWorkflowInternalTaskCollection allTaskListTask in m_allTaskListTasks)
		{
			((ICollection)allTaskListTask).CopyTo((Array)array, index);
			index += allTaskListTask.Count;
		}
	}
}
