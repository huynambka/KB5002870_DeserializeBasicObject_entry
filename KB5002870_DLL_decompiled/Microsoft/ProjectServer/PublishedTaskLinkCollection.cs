using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "14241A07-7175-4653-9862-D87BA410419C", CollectionChildItemType = typeof(PublishedTaskLink), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/TaskLinks")]
public class PublishedTaskLinkCollection : TaskLinkCollection, IEnumerable<PublishedTaskLink>, IEnumerable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/TaskLinks";

	private PublishedTaskLinkCollection _original;

	private Lazy<Dictionary<Guid, PublishedTaskLink>> _taskLinks;

	internal PublishedTaskLinkCollection()
	{
		Func<Dictionary<Guid, PublishedTaskLink>> valueFactory = () => (from r in base.ProjectData.Dependency.OfType<ProjectDataSet.DependencyRow>()
			where (!base.StartId.HasValue || base.StartId.Value == r.LINK_PRED_UID) && (!base.EndId.HasValue || base.EndId.Value == r.LINK_SUCC_UID)
			select r).ToDictionary((ProjectDataSet.DependencyRow r) => r.LINK_UID, (ProjectDataSet.DependencyRow r) => CreateTaskLink(r));
		_taskLinks = new Lazy<Dictionary<Guid, PublishedTaskLink>>(valueFactory);
	}

	internal PublishedTaskLinkCollection CreateFilteredCollection(Guid? startId, Guid? endId)
	{
		if (!startId.HasValue && !endId.HasValue)
		{
			return this;
		}
		PublishedTaskLinkCollection publishedTaskLinkCollection = new PublishedTaskLinkCollection();
		publishedTaskLinkCollection.ProjectEntity = base.ProjectEntity;
		publishedTaskLinkCollection.ProjectData = base.ProjectData;
		publishedTaskLinkCollection.StartId = startId;
		publishedTaskLinkCollection.EndId = endId;
		publishedTaskLinkCollection._original = this;
		return publishedTaskLinkCollection;
	}

	private PublishedTaskLink CreateTaskLink(ProjectDataSet.DependencyRow row)
	{
		PublishedTaskLink publishedTaskLink = new PublishedTaskLink();
		publishedTaskLink.ClientId = row.LINK_UID;
		publishedTaskLink.Collection = this;
		publishedTaskLink.ProjectData = base.ProjectData;
		publishedTaskLink.DependencyRow = row;
		return publishedTaskLink;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PublishedTaskLink GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PublishedTaskLink GetByGuid(Guid uid)
	{
		PublishedTaskLink value = null;
		if (_original == null)
		{
			_taskLinks.Value.TryGetValue(uid, out value);
		}
		else
		{
			value = _original.GetByGuid(uid);
			if (!IncludeInFilter(value.Start, value.End))
			{
				value = null;
			}
		}
		return value;
	}

	public IEnumerator<PublishedTaskLink> GetEnumerator()
	{
		IEnumerable<PublishedTaskLink> source = ((_original == null) ? _taskLinks.Value.Values.AsEnumerable() : _original.Where((PublishedTaskLink link) => IncludeInFilter(link.Start, link.End)));
		return source.OrderBy((PublishedTaskLink t) => t.Start.TaskRow.GetValue<int>("TASK_ID")).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
