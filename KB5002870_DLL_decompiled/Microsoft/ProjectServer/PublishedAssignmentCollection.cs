using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "AADC0700-8E4A-4E01-A294-169EBF725997", CollectionChildItemType = typeof(PublishedAssignment), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Assignments")]
public class PublishedAssignmentCollection : AssignmentCollection, IEnumerable<PublishedAssignment>, IEnumerable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Assignments";

	private PublishedAssignmentCollection _original;

	private Lazy<Dictionary<Guid, PublishedAssignment>> _assignments;

	internal PublishedAssignmentCollection()
	{
		Func<Dictionary<Guid, PublishedAssignment>> valueFactory = () => (from r in base.ProjectData.Assignment.OfType<ProjectDataSet.AssignmentRow>()
			where (!base.ResId.HasValue || base.ResId.Value == r.RES_UID) && (!base.TaskId.HasValue || base.TaskId.Value == r.TASK_UID)
			select CreateAssignment(r)).ToDictionary((PublishedAssignment a) => a.AssignmentRow.ASSN_UID);
		_assignments = new Lazy<Dictionary<Guid, PublishedAssignment>>(valueFactory);
	}

	internal PublishedAssignmentCollection CreateFilteredCollection(Guid? resId, Guid? taskId)
	{
		if (!resId.HasValue && !taskId.HasValue)
		{
			return this;
		}
		PublishedAssignmentCollection publishedAssignmentCollection = new PublishedAssignmentCollection();
		publishedAssignmentCollection.ProjectEntity = base.ProjectEntity;
		publishedAssignmentCollection.ProjectData = base.ProjectData;
		publishedAssignmentCollection.ResId = resId;
		publishedAssignmentCollection.TaskId = taskId;
		publishedAssignmentCollection._original = this;
		return publishedAssignmentCollection;
	}

	private PublishedAssignment CreateAssignment(ProjectDataSet.AssignmentRow row)
	{
		PublishedAssignment publishedAssignment = new PublishedAssignment();
		publishedAssignment.ClientId = row.ASSN_UID;
		publishedAssignment.Collection = this;
		publishedAssignment.ProjectData = base.ProjectData;
		publishedAssignment.AssignmentRow = row;
		return publishedAssignment;
	}

	private bool IncludeInFilter(PublishedAssignment assn)
	{
		if (assn == null || !assn.IsProjectSummaryTaskAssignment || assn.Resource == null)
		{
			return IncludeInFilter(assn.Resource, assn.Task);
		}
		return IncludeInFilter(assn.Resource.Id, assn.AssignmentRow.TASK_UID);
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PublishedAssignment GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PublishedAssignment GetByGuid(Guid uid)
	{
		PublishedAssignment value = null;
		if (_original == null)
		{
			_assignments.Value.TryGetValue(uid, out value);
		}
		else
		{
			value = _original.GetByGuid(uid);
			if (!IncludeInFilter(value))
			{
				value = null;
			}
		}
		return value;
	}

	public IEnumerator<PublishedAssignment> GetEnumerator()
	{
		IEnumerable<PublishedAssignment> source = ((_original == null) ? _assignments.Value.Values.AsEnumerable() : _original.Where((PublishedAssignment assn) => IncludeInFilter(assn)));
		return source.OrderBy((PublishedAssignment a) => (a.Task != null) ? a.Task.TaskRow.GetValue<int>("TASK_ID") : 0).ThenBy((PublishedAssignment a) => a.Resource.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
