using System;
using Microsoft.SharePoint;

namespace Microsoft.PerformancePoint.Scorecards;

[CLSCompliant(false)]
public interface ISPFcoCache
{
	void Add(Guid webAppID, RepositoryLocation location, FirstClassElement element, SPListItem item);

	void AddAcls(SPListItem item);

	void Remove(Guid webAppID, RepositoryLocation location);
}
