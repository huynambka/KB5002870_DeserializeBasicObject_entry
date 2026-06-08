using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "ACF943A6-9C79-41D4-B4C8-E212BE3A5CD1", CollectionChildItemType = typeof(ProjectDetailPage), CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/ProjectServer/ProjectDetailPages")]
public class ProjectDetailPageCollection : PJClientCallable, IEnumerable<ProjectDetailPage>, IEnumerable
{
	internal const string UrlSegment = "ProjectDetailPages";

	internal const string UrlPath = "ProjectServer/ProjectDetailPages";

	internal const string SampleUrl = "{apiroot}/ProjectServer/ProjectDetailPages";

	private Lazy<SPList> _list;

	private Lazy<Dictionary<Guid, ProjectDetailPage>> _pages;

	private ISet<Guid> _pageFilter;

	internal static ProjectDetailPageCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new ProjectDetailPageCollection()).Value;

	[ClientCallableProperty]
	public SPList List => _list.Value;

	private ProjectDetailPageCollection()
	{
		Func<SPList> valueFactory = delegate
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			SPList list = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				list = PJUtility.GetPDPListObject(base.Context);
			});
			return list;
		};
		_list = new Lazy<SPList>(valueFactory);
		_pages = new Lazy<Dictionary<Guid, ProjectDetailPage>>(() => (from i in ((IEnumerable)_list.Value.Items).OfType<SPListItem>()
			select CreatePage(i)).ToDictionary((ProjectDetailPage p) => p.ClientId));
	}

	private ProjectDetailPage CreatePage(SPListItem item)
	{
		ProjectDetailPage projectDetailPage = new ProjectDetailPage();
		projectDetailPage.ClientId = item.UniqueId;
		projectDetailPage.Item = item;
		return projectDetailPage;
	}

	public static ProjectDetailPageCollection CreateFilteredCollection(ISet<Guid> filter)
	{
		if (filter == null)
		{
			return Instance;
		}
		ProjectDetailPageCollection projectDetailPageCollection = new ProjectDetailPageCollection();
		projectDetailPageCollection._pageFilter = filter;
		return projectDetailPageCollection;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public ProjectDetailPage GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public ProjectDetailPage GetByGuid(Guid uid)
	{
		if (_pageFilter != null && !_pageFilter.Contains(uid))
		{
			return null;
		}
		_pages.Value.TryGetValue(uid, out var value);
		return value;
	}

	public IEnumerator<ProjectDetailPage> GetEnumerator()
	{
		IEnumerable<ProjectDetailPage> source = _pages.Value.Values.AsEnumerable();
		if (_pageFilter != null)
		{
			source = source.Where((ProjectDetailPage p) => _pageFilter.Contains(p.ClientId));
		}
		return source.OrderBy((ProjectDetailPage p) => p.PageType).ThenBy((ProjectDetailPage p) => p.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
