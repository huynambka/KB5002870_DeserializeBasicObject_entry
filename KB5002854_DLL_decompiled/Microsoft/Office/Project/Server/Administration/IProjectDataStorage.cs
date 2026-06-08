using System;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

public interface IProjectDataStorage
{
	SPDatabase SPDatabase { get; }

	string Name { get; }

	Guid Id { get; }

	SPServer Server { get; }

	bool NeedsUpgrade { get; }

	string GetConnectionString(DatabaseAccessLevel accessLevel);
}
