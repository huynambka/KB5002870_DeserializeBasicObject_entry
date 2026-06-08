using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

internal interface IPsiServiceApplication
{
	string Username { get; }

	string Name { get; }

	Guid Id { get; }

	IEnumerable<IProjectDataStorage> Databases { get; }

	string GetServiceApplicationName();

	HashSet<Guid> ReadProjectSiteIdsFromDatabase(SPContentDatabase database, Guid? siteId, bool onlineOnly = false);
}
