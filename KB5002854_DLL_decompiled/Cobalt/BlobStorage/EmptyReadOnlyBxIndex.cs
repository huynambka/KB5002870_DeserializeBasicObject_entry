using System.Collections;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.BlobStorage;

public class EmptyReadOnlyBxIndex : EmptyReadOnlySortedDictionary<BinaryId, BxStore.IndexValueAndBsn>, IReadOnlyBxIndex, ISortedDictionary<BinaryId, BxStore.IndexValueAndBsn>, IDictionary<BinaryId, BxStore.IndexValueAndBsn>, ICollection<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>>, IEnumerable<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>>, IEnumerable
{
	public static readonly IReadOnlyBxIndex Empty = new EmptyReadOnlyBxIndex();

	private EmptyReadOnlyBxIndex()
	{
	}

	public IList<BxStore.IndexEntry> QueryChanges(ulong bsn)
	{
		return new BxStore.IndexEntry[0];
	}
}
