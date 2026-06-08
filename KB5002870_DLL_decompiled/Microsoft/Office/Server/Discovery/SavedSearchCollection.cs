using System.Collections.Generic;

namespace Microsoft.Office.Server.Discovery;

public class SavedSearchCollection : List<SavedSearch>
{
	internal SavedSearchCollection(IList<SavedSearch> savedSearches)
		: base((IEnumerable<SavedSearch>)savedSearches)
	{
	}
}
