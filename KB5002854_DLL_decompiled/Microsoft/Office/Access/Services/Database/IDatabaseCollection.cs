using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.Access.Services.Database;

internal interface IDatabaseCollection
{
	IDatabase Get(IDatabaseConfiguration databaseConfiguration);

	IDatabase Get(string databaseName, int localeId = 0);

	void Create(IDatabaseConfiguration databaseConfiguration);

	void Rename(string databaseName, string newDatabaseName);

	void Delete(string databaseName);

	void DeleteAll(string databaseName);

	void Import(string databaseName, int localeId, Stream stream);

	void Export(string databaseName, int localeId, Stream stream);

	bool Exists(string databaseName);

	List<string> List(string pattern = null, DateTime? cutoffDate = null, bool orderByDate = false);

	int Count(string pattern = null, DateTime? cutoffDate = null);
}
