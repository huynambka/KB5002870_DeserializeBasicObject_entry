using System;
using System.Collections.Generic;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPListCollection
{
	ISPWeb Web { get; set; }

	IEnumerable<ISPList> GetAllLists(bool includeSystemLists);

	ISPList GetList(Guid listId, bool fetchMetadata);

	ISPList GetListByName(string name, bool shouldThrowIfNotFound);
}
