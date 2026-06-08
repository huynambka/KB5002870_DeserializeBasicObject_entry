using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.Access.Services.Design;

internal interface IDacManagerPeer
{
	void Install(string connectionString, Stream dacStream, string databaseName);

	void Extract(string connectionString, Stream dacStream, IEnumerable<Tuple<string, string>> includedData, string databaseName);

	void Upgrade(string connectionString, Stream dacStream, string databaseName);

	void ImportBacpac(string connectionString, Stream dacStream, string databaseName);

	void ExportBacpac(string connectionString, Stream dacStream, string databaseName);
}
