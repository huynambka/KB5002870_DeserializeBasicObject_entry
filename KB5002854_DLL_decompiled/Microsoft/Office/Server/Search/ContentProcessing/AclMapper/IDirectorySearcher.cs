using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public interface IDirectorySearcher
{
	IEnumerable<IDirectorySearchResult> Execute(string ldapLocation, string filter, IDictionary<string, SpoDsSearchResult.PropertyType> propertiesToGet);
}
