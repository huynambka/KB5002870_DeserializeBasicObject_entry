using System;
using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services;

internal interface IDatabaseStorageHost : IDisposable
{
	bool IsTest { get; }

	bool Archivable { get; }

	string DatabaseName { get; }

	IDatabaseConfiguration DatabaseConfiguration { get; }

	DateTime LastAccessedDate { get; }

	DatabaseStorageState StorageState { get; }

	DateTime ColdDate { get; }

	bool IsCold();

	bool ShouldNotArchive();

	void Archive();

	void Restore();

	void Activate(bool asyncRestore);

	void UpdateAccessedDate();

	void UpdateStorageState();

	void RepairStorageState();

	void SetStorageState(DatabaseStorageState expectedState, DatabaseStorageState newState);

	bool ExistsInStorage();

	void SetAsCold();
}
