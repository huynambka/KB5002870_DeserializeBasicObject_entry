using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "1202EB4A-EFED-43BC-A5DD-DDAF11276F7A", CollectionChildItemType = typeof(PublishedProjectResource), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/ProjectResources")]
public class PublishedProjectResourceCollection : ProjectResourceCollection, IEnumerable<PublishedProjectResource>, IEnumerable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/ProjectResources";

	private Lazy<Dictionary<Guid, PublishedProjectResource>> _resources;

	internal PublishedProjectResourceCollection()
	{
		Func<Dictionary<Guid, PublishedProjectResource>> valueFactory = () => base.ProjectData.ProjectResource.OfType<ProjectDataSet.ProjectResourceRow>().ToDictionary((ProjectDataSet.ProjectResourceRow r) => r.RES_UID, (ProjectDataSet.ProjectResourceRow r) => CreateProjectResource(r));
		_resources = new Lazy<Dictionary<Guid, PublishedProjectResource>>(valueFactory);
	}

	private PublishedProjectResource CreateProjectResource(ProjectDataSet.ProjectResourceRow row)
	{
		PublishedProjectResource publishedProjectResource = new PublishedProjectResource();
		publishedProjectResource.ClientId = row.RES_UID;
		publishedProjectResource.Collection = this;
		publishedProjectResource.ProjectData = base.ProjectData;
		publishedProjectResource.ProjectResourceRow = row;
		return publishedProjectResource;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PublishedProjectResource GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = OperationType.Read, CacheReturnValue = true)]
	public PublishedProjectResource GetByGuid(Guid uid)
	{
		_resources.Value.TryGetValue(uid, out var value);
		return value;
	}

	public IEnumerator<PublishedProjectResource> GetEnumerator()
	{
		return _resources.Value.Values.OrderBy((PublishedProjectResource r) => r.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
