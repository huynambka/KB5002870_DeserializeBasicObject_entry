using System;
using Microsoft.SharePoint;

namespace Microsoft.PerformancePoint.Scorecards;

[CLSCompliant(false)]
public interface ISPItemDao
{
	FirstClassElement Create(ISPFcoCache cache, Guid webSiteID, string listUrl, FirstClassElement element);

	FirstClassElement Update(ISPFcoCache cache, Guid webSiteID, FirstClassElement element);

	void Delete(ISPFcoCache cache, Guid webSiteID, RepositoryLocation location);

	FirstClassElement Get(ISPFcoCache cache, Guid webSiteID, RepositoryLocation location);

	FirstClassElement Get(ISPFcoCache cache, Guid webSiteID, RepositoryLocation location, SPListItem item);

	string GetId();

	bool DoesUserHavePermissions(ISPFcoCache cache, Guid webSiteID, RepositoryLocation location, SPBasePermissions permissions);
}
