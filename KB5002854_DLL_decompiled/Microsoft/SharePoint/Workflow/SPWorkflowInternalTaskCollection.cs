using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowInternalTaskCollection : SPListItemCollection, ISPListItemCollection
{
	public new SPWorkflowTask this[int index] => (SPWorkflowTask)ItemFactory(index);

	internal SPWorkflowInternalTaskCollection(SPList taskList, Guid workflowInstanceID, SPWorkflowFilter filter)
		: this(taskList, workflowInstanceID, Guid.Empty, filter)
	{
	}

	internal SPWorkflowInternalTaskCollection(SPList taskList, Guid workflowInstanceID, Guid taskItemId, SPWorkflowFilter filter)
	{
		Collection<Guid> collection = new Collection<Guid>();
		SPQuery sPQuery = new SPQuery();
		if (taskItemId != Guid.Empty)
		{
			collection.Add(taskItemId);
			sPQuery.Query = BuildGuidQueryHelper(taskList, "GUID", collection, filter);
			sPQuery.RowLimit = 1u;
		}
		else
		{
			collection.Add(workflowInstanceID);
			sPQuery.Query = BuildGuidQueryHelper(taskList, "WorkflowInstanceID", collection, filter);
			sPQuery.RowLimit = taskList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
		}
		sPQuery.MeetingInstanceId = -2;
		Init(taskList, sPQuery, null);
		base.XMLUseAllProperties = true;
	}

	internal SPWorkflowInternalTaskCollection(SPList taskList, Collection<int> taskItemIds, SPWorkflowFilter filter)
	{
		Init(taskList, new SPQuery
		{
			Query = BuildIDQueryHelper(taskItemIds, filter),
			MeetingInstanceId = -2,
			RowLimit = (uint)taskItemIds.Count
		}, null);
		base.XMLUseAllProperties = true;
	}

	internal SPWorkflowInternalTaskCollection(SPList taskList, Collection<Guid> workflowInstanceIds, SPWorkflowFilter filter)
	{
		Init(taskList, new SPQuery
		{
			Query = BuildGuidQueryHelper(taskList, "WorkflowInstanceID", workflowInstanceIds, filter),
			MeetingInstanceId = -2,
			RowLimit = taskList.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation
		}, null);
		base.XMLUseAllProperties = true;
	}

	private string BuildGuidQueryHelper(SPList list, string fieldName, Collection<Guid> matchGuidIds, SPWorkflowFilter filter)
	{
		if (matchGuidIds == null || matchGuidIds.Count == 0)
		{
			return null;
		}
		int num = matchGuidIds.Count;
		int num2 = 0;
		int num3 = 0;
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldName, bThrowException: false);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		if (filter != null)
		{
			switch (filter.AssignedTo)
			{
			case SPWorkflowAssignedToFilter.CurrentUserAndGroups:
				stringBuilder.Append("<And><Or><Membership Type=\"CurrentUserGroups\"><FieldRef Name=\"AssignedTo\"/></Membership><Eq><FieldRef Name=\"AssignedTo\"></FieldRef><Value Type=\"Integer\"><UserID/></Value></Eq></Or>");
				num3++;
				break;
			}
		}
		if (num > 1)
		{
			stringBuilder.Append("<Or>");
			num2++;
		}
		for (int i = 0; i < matchGuidIds.Count; i++)
		{
			stringBuilder.Append("<Eq><FieldRef Name=\"" + fieldName + "\"></FieldRef><Value Type=\"Guid\">" + matchGuidIds[i].ToString() + "</Value></Eq>");
			num--;
			if (num > 1)
			{
				stringBuilder.Append("<Or>");
				num2++;
			}
		}
		while (num2 > 0)
		{
			stringBuilder.Append("</Or>");
			num2--;
		}
		while (num3 > 0)
		{
			stringBuilder.Append("</And>");
			num3--;
		}
		stringBuilder.Append("</Where>");
		if (fieldByInternalName != null && fieldByInternalName.Indexed)
		{
			stringBuilder.Append("<OrderBy UseIndexForOrderBy='TRUE' Override='TRUE' />");
		}
		return stringBuilder.ToString();
	}

	private string BuildIDQueryHelper(Collection<int> matchIds, SPWorkflowFilter filter)
	{
		if (matchIds == null || matchIds.Count == 0)
		{
			return null;
		}
		int num = matchIds.Count;
		int num2 = 0;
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
			num2++;
		}
		for (int i = 0; i < matchIds.Count; i++)
		{
			stringBuilder.Append("<Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + matchIds[i].ToString(CultureInfo.InvariantCulture) + "</Value></Eq>");
			num--;
			if (num > 1)
			{
				stringBuilder.Append("<Or>");
				num2++;
			}
		}
		while (num2 > 0)
		{
			stringBuilder.Append("</Or>");
			num2--;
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

	internal override void XmlHelper(ref SPChunkedStringBuffer strXml, int iRow, StringCollection scPropertyNames, XmlHelperFlags flags)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(4);
		dictionary["ows_TaskListId"] = base.List.ID.ToString(null, CultureInfo.InvariantCulture);
		dictionary["ows_EditFormURL"] = SPWorkflowTask.GetEditFormUrlForTask(this[iRow]);
		dictionary["ows_WorkflowFormURL"] = SPWorkflowTask.GetWorkflowFormUrlForTask(this[iRow]);
		dictionary["ows_FormData"] = SPEncode.HtmlEncode(SPWorkflowTask.GetWorkflowFormDataForTask(this[iRow]));
		flags |= XmlHelperFlags.Workflow;
		XmlHelperCore(ref strXml, iRow, scPropertyNames, dictionary, null, flags);
	}

	public SPListItem ItemFactory(int index)
	{
		if (index < 0 || index >= m_iRowCount)
		{
			throw new ArgumentOutOfRangeException();
		}
		return new SPWorkflowTask(this, index);
	}

	public void CopyTo(SPWorkflowTask[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}
}
