using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Vroom.Helpers;

[CollectionDataContract]
public sealed class MRUItemCollection : List<MruItem>
{
	public MRUItemCollection()
	{
	}

	public MRUItemCollection(IEnumerable<MruItem> items)
		: base(items)
	{
	}
}
