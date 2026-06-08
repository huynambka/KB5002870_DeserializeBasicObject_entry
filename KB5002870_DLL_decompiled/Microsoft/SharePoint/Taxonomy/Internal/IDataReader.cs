using System;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal interface IDataReader : IDisposable
{
	string LocalName { get; }

	bool Contains(string name);

	bool GetBoolean(string name);

	DateTime GetDateTime(string name);

	Guid GetGuid(string name);

	int GetInt(string name);

	string GetString(string name);

	bool TryGetBoolean(string name, bool defaultValue);

	DateTime TryGetDateTime(string name, DateTime defaultValue);

	Guid TryGetGuid(string name, Guid defaultValue);

	int TryGetInt(string name, int defaultValue);

	bool IsNull(string name);

	bool NextResult();

	bool Read();

	string ReadAll();
}
