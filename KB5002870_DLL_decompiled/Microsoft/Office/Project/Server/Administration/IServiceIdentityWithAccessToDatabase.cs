using System;
using Microsoft.Office.Project.Server.Data;

namespace Microsoft.Office.Project.Server.Administration;

internal interface IServiceIdentityWithAccessToDatabase
{
	string Name { get; }

	SqlDatabaseRole[] SqlRolesTheIdentityMustBeIn { get; }

	string NewUsername { get; }

	Guid Id { get; }
}
