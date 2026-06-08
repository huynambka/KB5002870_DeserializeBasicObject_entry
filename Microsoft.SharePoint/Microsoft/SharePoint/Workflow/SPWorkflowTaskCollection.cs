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

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002523 RID: 9507
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWorkflowTaskCollection : SPBaseCollection
	{
		// Token: 0x06017568 RID: 95592 RVA: 0x008E9DFC File Offset: 0x008E7FFC
		public SPWorkflowTaskCollection(SPListItem item, SPWorkflowFilter filter)
		{
			SPWorkflowCollection itemWorkflows = SPGlobal.WorkflowManager.GetItemWorkflows(item, filter);
			this.Init(itemWorkflows, filter);
		}

		// Token: 0x06017569 RID: 95593 RVA: 0x008E9E2F File Offset: 0x008E802F
		public SPWorkflowTaskCollection(SPWorkflowCollection workflows, SPWorkflowFilter filter)
		{
			this.Init(workflows, filter);
		}

		// Token: 0x0601756A RID: 95594 RVA: 0x008E9E4C File Offset: 0x008E804C
		internal SPWorkflowTaskCollection(SPWorkflow workflow, SPWorkflowFilter filter)
		{
			if (workflow == null)
			{
				throw new ArgumentNullException();
			}
			bool flag = false;
			if (filter != null)
			{
				if ((workflow.InternalState & filter.InclusiveFilterStates) == SPWorkflowState.None)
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
				SPWorkflowInternalTaskCollection spworkflowInternalTaskCollection = new SPWorkflowInternalTaskCollection(workflow.TaskList, workflow.InstanceId, filter);
				this.m_allTaskListTasks.Add(spworkflowInternalTaskCollection);
				if (!spworkflowInternalTaskCollection.IsDirty)
				{
					this.m_dwTotal = spworkflowInternalTaskCollection.Count;
				}
			}
		}

		// Token: 0x0601756B RID: 95595 RVA: 0x008E9ED0 File Offset: 0x008E80D0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
		protected void Init(SPWorkflowCollection workflows, SPWorkflowFilter filter)
		{
			if (workflows == null || workflows.Count == 0)
			{
				return;
			}
			HybridDictionary hybridDictionary = new HybridDictionary();
			SPWeb parentWeb = workflows[0].ParentWeb;
			foreach (object obj in workflows)
			{
				SPWorkflow spworkflow = (SPWorkflow)obj;
				Guid taskListId = spworkflow.TaskListId;
				if (!(taskListId == Guid.Empty) && (filter == null || ((spworkflow.InternalState & filter.InclusiveFilterStates) != SPWorkflowState.None && (spworkflow.InternalState & filter.ExclusiveFilterStates) == SPWorkflowState.None)))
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
					if (!collection.Contains(spworkflow.InstanceId))
					{
						collection.Add(spworkflow.InstanceId);
					}
				}
			}
			HybridDictionary hybridDictionary2 = new HybridDictionary();
			SPListCollection splistCollection;
			if (parentWeb.Lists.IsDirty)
			{
				splistCollection = new SPListCollection(parentWeb, SPListTemplateType.Tasks);
			}
			else
			{
				splistCollection = parentWeb.Lists;
			}
			foreach (object obj2 in hybridDictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				try
				{
					Guid guid = (Guid)dictionaryEntry.Key;
					SPList splist = null;
					if (hybridDictionary2.Contains(guid))
					{
						splist = (SPList)hybridDictionary2[guid];
					}
					if (splist == null)
					{
						splist = splistCollection[guid];
					}
					if (splist != null)
					{
						hybridDictionary2.Add(guid, splist);
						SPWorkflowInternalTaskCollection spworkflowInternalTaskCollection = new SPWorkflowInternalTaskCollection(splist, (Collection<Guid>)dictionaryEntry.Value, filter);
						this.m_allTaskListTasks.Add(spworkflowInternalTaskCollection);
						this.m_dwTotal += spworkflowInternalTaskCollection.Count;
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x17006F8C RID: 28556
		// (get) Token: 0x0601756C RID: 95596 RVA: 0x008EA0E8 File Offset: 0x008E82E8
		public string Xml
		{
			get
			{
				SPChunkedStringBuffer spchunkedStringBuffer = new SPChunkedStringBuffer();
				spchunkedStringBuffer.Append("<xml xmlns:s=\"uuid:BDC6E3F0-6DA3-11d1-A2A3-00AA00C14882\" xmlns:dt=\"uuid:C2F41010-65B3-11d1-A29F-00AA00C14882\" xmlns:rs=\"urn:schemas-microsoft-com:rowset\" xmlns:z=\"#RowsetSchema\">");
				spchunkedStringBuffer.Append("<rs:data ItemCount=\"");
				spchunkedStringBuffer.Append(this.Count.ToString(CultureInfo.InvariantCulture));
				spchunkedStringBuffer.Append("\">");
				Dictionary<string, string> dictionary = new Dictionary<string, string>(4);
				XmlHelperFlags xmlHelperFlags = XmlHelperFlags.AllProperties | XmlHelperFlags.AllowRichText | XmlHelperFlags.Workflow;
				for (int i = 0; i < this.m_allTaskListTasks.Count; i++)
				{
					SPWorkflowInternalTaskCollection spworkflowInternalTaskCollection = this.m_allTaskListTasks[i];
					dictionary["ows_TaskListId"] = spworkflowInternalTaskCollection.List.ID.ToString(null, CultureInfo.InvariantCulture);
					for (int j = 0; j < spworkflowInternalTaskCollection.Count; j++)
					{
						dictionary["ows_EditFormURL"] = SPWorkflowTask.GetEditFormUrlForTask(spworkflowInternalTaskCollection[j]);
						dictionary["ows_WorkflowFormURL"] = SPWorkflowTask.GetWorkflowFormUrlForTask(spworkflowInternalTaskCollection[j]);
						dictionary["ows_FormData"] = SPEncode.HtmlEncode(SPWorkflowTask.GetWorkflowFormDataForTask(spworkflowInternalTaskCollection[j]));
						spworkflowInternalTaskCollection.XmlHelperCore(ref spchunkedStringBuffer, j, null, dictionary, null, xmlHelperFlags);
					}
				}
				spchunkedStringBuffer.Append("</rs:data></xml>");
				return spchunkedStringBuffer.ToString();
			}
		}

		// Token: 0x17006F8D RID: 28557
		// (get) Token: 0x0601756D RID: 95597 RVA: 0x008EA21C File Offset: 0x008E841C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public XmlDocument XmlDoc
		{
			get
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.Xml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				return xmlDocument;
			}
		}

		// Token: 0x17006F8E RID: 28558
		public SPWorkflowTask this[int index]
		{
			get
			{
				return (SPWorkflowTask)this.ItemAtIndex(index);
			}
		}

		// Token: 0x17006F8F RID: 28559
		public SPWorkflowTask this[Guid uniqueId]
		{
			get
			{
				foreach (SPWorkflowInternalTaskCollection spworkflowInternalTaskCollection in this.m_allTaskListTasks)
				{
					try
					{
						return (SPWorkflowTask)spworkflowInternalTaskCollection[uniqueId];
					}
					catch
					{
					}
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x17006F90 RID: 28560
		// (get) Token: 0x06017570 RID: 95600 RVA: 0x008EA2E8 File Offset: 0x008E84E8
		internal override bool IsDirty
		{
			get
			{
				foreach (SPWorkflowInternalTaskCollection spworkflowInternalTaskCollection in this.m_allTaskListTasks)
				{
					if (spworkflowInternalTaskCollection.IsDirty)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17006F91 RID: 28561
		// (get) Token: 0x06017571 RID: 95601 RVA: 0x008EA340 File Offset: 0x008E8540
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.IsDirty)
				{
					this.Undirty();
				}
				return this.m_dwTotal;
			}
		}

		// Token: 0x06017572 RID: 95602 RVA: 0x008EA358 File Offset: 0x008E8558
		internal override object ItemAtIndex(int iIndex)
		{
			foreach (SPWorkflowInternalTaskCollection spworkflowInternalTaskCollection in this.m_allTaskListTasks)
			{
				if (iIndex < spworkflowInternalTaskCollection.Count)
				{
					return spworkflowInternalTaskCollection[iIndex];
				}
				iIndex -= spworkflowInternalTaskCollection.Count;
				if (iIndex < 0)
				{
					break;
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x06017573 RID: 95603 RVA: 0x008EA3C8 File Offset: 0x008E85C8
		public void Delete(int iIndex)
		{
			foreach (SPWorkflowInternalTaskCollection spworkflowInternalTaskCollection in this.m_allTaskListTasks)
			{
				if (iIndex < spworkflowInternalTaskCollection.Count)
				{
					spworkflowInternalTaskCollection.Delete(iIndex);
					return;
				}
				iIndex -= spworkflowInternalTaskCollection.Count;
				if (iIndex < 0)
				{
					break;
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x06017574 RID: 95604 RVA: 0x008EA434 File Offset: 0x008E8634
		internal override void Undirty()
		{
			this.m_dwTotal = 0;
			foreach (SPWorkflowInternalTaskCollection spworkflowInternalTaskCollection in this.m_allTaskListTasks)
			{
				this.m_dwTotal += spworkflowInternalTaskCollection.Count;
			}
		}

		// Token: 0x06017575 RID: 95605 RVA: 0x008EA494 File Offset: 0x008E8694
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPWorkflowTask[] array, int index)
		{
			foreach (SPWorkflowInternalTaskCollection spworkflowInternalTaskCollection in this.m_allTaskListTasks)
			{
				((ICollection)spworkflowInternalTaskCollection).CopyTo(array, index);
				index += spworkflowInternalTaskCollection.Count;
			}
		}

		// Token: 0x0400F14F RID: 61775
		private Collection<SPWorkflowInternalTaskCollection> m_allTaskListTasks = new Collection<SPWorkflowInternalTaskCollection>();

		// Token: 0x0400F150 RID: 61776
		private int m_dwTotal;
	}
}
