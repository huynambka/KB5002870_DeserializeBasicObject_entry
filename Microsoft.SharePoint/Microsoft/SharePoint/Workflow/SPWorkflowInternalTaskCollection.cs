using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x02002522 RID: 9506
	internal class SPWorkflowInternalTaskCollection : SPListItemCollection, ISPListItemCollection
	{
		// Token: 0x0601755E RID: 95582 RVA: 0x008E9942 File Offset: 0x008E7B42
		internal SPWorkflowInternalTaskCollection(SPList taskList, Guid workflowInstanceID, SPWorkflowFilter filter)
			: this(taskList, workflowInstanceID, Guid.Empty, filter)
		{
		}

		// Token: 0x0601755F RID: 95583 RVA: 0x008E9954 File Offset: 0x008E7B54
		internal SPWorkflowInternalTaskCollection(SPList taskList, Guid workflowInstanceID, Guid taskItemId, SPWorkflowFilter filter)
		{
			Collection<Guid> collection = new Collection<Guid>();
			SPQuery spquery = new SPQuery();
			if (taskItemId != Guid.Empty)
			{
				collection.Add(taskItemId);
				spquery.Query = this.BuildGuidQueryHelper(taskList, "GUID", collection, filter);
				spquery.RowLimit = 1U;
			}
			else
			{
				collection.Add(workflowInstanceID);
				spquery.Query = this.BuildGuidQueryHelper(taskList, "WorkflowInstanceID", collection, filter);
				spquery.RowLimit = taskList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
			}
			spquery.MeetingInstanceId = -2;
			base.Init(taskList, spquery, null);
			base.XMLUseAllProperties = true;
		}

		// Token: 0x06017560 RID: 95584 RVA: 0x008E99F4 File Offset: 0x008E7BF4
		internal SPWorkflowInternalTaskCollection(SPList taskList, Collection<int> taskItemIds, SPWorkflowFilter filter)
		{
			base.Init(taskList, new SPQuery
			{
				Query = this.BuildIDQueryHelper(taskItemIds, filter),
				MeetingInstanceId = -2,
				RowLimit = (uint)taskItemIds.Count
			}, null);
			base.XMLUseAllProperties = true;
		}

		// Token: 0x06017561 RID: 95585 RVA: 0x008E9A40 File Offset: 0x008E7C40
		internal SPWorkflowInternalTaskCollection(SPList taskList, Collection<Guid> workflowInstanceIds, SPWorkflowFilter filter)
		{
			base.Init(taskList, new SPQuery
			{
				Query = this.BuildGuidQueryHelper(taskList, "WorkflowInstanceID", workflowInstanceIds, filter),
				MeetingInstanceId = -2,
				RowLimit = taskList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation
			}, null);
			base.XMLUseAllProperties = true;
		}

		// Token: 0x06017562 RID: 95586 RVA: 0x008E9AA0 File Offset: 0x008E7CA0
		private string BuildGuidQueryHelper(SPList list, string fieldName, Collection<Guid> matchGuidIds, SPWorkflowFilter filter)
		{
			if (matchGuidIds == null || matchGuidIds.Count == 0)
			{
				return null;
			}
			int num = matchGuidIds.Count;
			int i = 0;
			int j = 0;
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName, false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where>");
			if (filter != null)
			{
				switch (filter.AssignedTo)
				{
				case SPWorkflowAssignedToFilter.CurrentUserAndGroups:
					stringBuilder.Append("<And><Or><Membership Type=\"CurrentUserGroups\"><FieldRef Name=\"AssignedTo\"/></Membership><Eq><FieldRef Name=\"AssignedTo\"></FieldRef><Value Type=\"Integer\"><UserID/></Value></Eq></Or>");
					j++;
					break;
				}
			}
			if (num > 1)
			{
				stringBuilder.Append("<Or>");
				i++;
			}
			for (int k = 0; k < matchGuidIds.Count; k++)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					"<Eq><FieldRef Name=\"",
					fieldName,
					"\"></FieldRef><Value Type=\"Guid\">",
					matchGuidIds[k].ToString(),
					"</Value></Eq>"
				}));
				num--;
				if (num > 1)
				{
					stringBuilder.Append("<Or>");
					i++;
				}
			}
			while (i > 0)
			{
				stringBuilder.Append("</Or>");
				i--;
			}
			while (j > 0)
			{
				stringBuilder.Append("</And>");
				j--;
			}
			stringBuilder.Append("</Where>");
			if (fieldByInternalName != null && fieldByInternalName.Indexed)
			{
				stringBuilder.Append("<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06017563 RID: 95587 RVA: 0x008E9C08 File Offset: 0x008E7E08
		private string BuildIDQueryHelper(Collection<int> matchIds, SPWorkflowFilter filter)
		{
			if (matchIds == null || matchIds.Count == 0)
			{
				return null;
			}
			int num = matchIds.Count;
			int i = 0;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<Where>");
			if (filter != null)
			{
				switch (filter.AssignedTo)
				{
				case SPWorkflowAssignedToFilter.CurrentUserAndGroups:
					stringBuilder.Append("<And><Or><Membership Type=\"CurrentUserGroups\"><FieldRef Name=\"AssignedTo\"/></Membership><Eq><FieldRef Name=\"AssignedTo\"></FieldRef><Value Type=\"Integer\"><UserID/></Value></Eq></Or>");
					break;
				}
			}
			if (num > 1)
			{
				stringBuilder.Append("<Or>");
				i++;
			}
			for (int j = 0; j < matchIds.Count; j++)
			{
				stringBuilder.Append("<Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + matchIds[j].ToString(CultureInfo.InvariantCulture) + "</Value></Eq>");
				num--;
				if (num > 1)
				{
					stringBuilder.Append("<Or>");
					i++;
				}
			}
			while (i > 0)
			{
				stringBuilder.Append("</Or>");
				i--;
			}
			if (filter != null)
			{
				switch (filter.AssignedTo)
				{
				case SPWorkflowAssignedToFilter.CurrentUserAndGroups:
					stringBuilder.Append("</And>");
					break;
				}
			}
			stringBuilder.Append("</Where>");
			stringBuilder.Append("<OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>");
			return stringBuilder.ToString();
		}

		// Token: 0x06017564 RID: 95588 RVA: 0x008E9D2C File Offset: 0x008E7F2C
		internal override void XmlHelper(ref SPChunkedStringBuffer strXml, int iRow, StringCollection scPropertyNames, XmlHelperFlags flags)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(4);
			dictionary["ows_TaskListId"] = base.List.ID.ToString(null, CultureInfo.InvariantCulture);
			dictionary["ows_EditFormURL"] = SPWorkflowTask.GetEditFormUrlForTask(this[iRow]);
			dictionary["ows_WorkflowFormURL"] = SPWorkflowTask.GetWorkflowFormUrlForTask(this[iRow]);
			dictionary["ows_FormData"] = SPEncode.HtmlEncode(SPWorkflowTask.GetWorkflowFormDataForTask(this[iRow]));
			flags |= XmlHelperFlags.Workflow;
			base.XmlHelperCore(ref strXml, iRow, scPropertyNames, dictionary, null, flags);
		}

		// Token: 0x06017565 RID: 95589 RVA: 0x008E9DC5 File Offset: 0x008E7FC5
		public SPListItem ItemFactory(int index)
		{
			if (index < 0 || index >= this.m_iRowCount)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new SPWorkflowTask(this, index);
		}

		// Token: 0x17006F8B RID: 28555
		public SPWorkflowTask this[int index]
		{
			get
			{
				return (SPWorkflowTask)this.ItemFactory(index);
			}
		}

		// Token: 0x06017567 RID: 95591 RVA: 0x008E9DEF File Offset: 0x008E7FEF
		public void CopyTo(SPWorkflowTask[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}
	}
}
