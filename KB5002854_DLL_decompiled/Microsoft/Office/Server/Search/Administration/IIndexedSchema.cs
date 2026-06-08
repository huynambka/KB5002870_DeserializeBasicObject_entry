using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal interface IIndexedSchema
{
	bool ContainsManagedProperty(string name, SearchObjectOwner owner);

	IEnumerable<string> QueryManagedProperties(string filterTerm, string lastPropertyName, int count, bool forward, SearchObjectOwner owner);

	bool ContainsCrawledProperty(string name, SearchObjectOwner owner);

	IEnumerable<string> QueryCrawledProperties(string filterTerm, string lastPropertyName, int count, bool forward, SearchObjectOwner owner);
}
