using System.Collections;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.BlobStorage;

public interface IReadOnlyBxIndex : ISortedDictionary<BinaryId, BxStore.IndexValueAndBsn>, IDictionary<BinaryId, BxStore.IndexValueAndBsn>, ICollection<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>>, IEnumerable<KeyValuePair<BinaryId, BxStore.IndexValueAndBsn>>, IEnumerable
{
	IList<BxStore.IndexEntry> QueryChanges(ulong bsn);
}
