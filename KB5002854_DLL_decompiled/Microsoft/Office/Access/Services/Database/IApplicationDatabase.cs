using System.IO;

namespace Microsoft.Office.Access.Services.Database;

internal interface IApplicationDatabase
{
	ApplicationDatabaseType Type { get; }

	void Provision(bool fromPackage = false);

	void Upgrade(Stream package);
}
