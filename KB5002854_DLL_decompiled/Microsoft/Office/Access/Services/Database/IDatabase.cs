using System;

namespace Microsoft.Office.Access.Services.Database;

internal interface IDatabase : ILockable, IDisposable
{
	IDatabaseConfiguration Configuration { get; }

	string Name { get; }

	string ServerName { get; }

	IUserCollection Users { get; }

	ITableCollection Tables { get; }

	void SetRecursiveTriggers();

	void SetReadWrite(DatabaseReadWriteState state);

	void UpdateCapacity(int capacityGB);

	void UpdateCollation(string collation);

	decimal GetCapacityMB();

	decimal GetSizeMB();

	string GetCollation();

	bool IsReadOnly();

	void SetEncryption(bool off);

	void MoveToElasticPool(string elasticPoolName);
}
