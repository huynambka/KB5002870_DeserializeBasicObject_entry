using System.Collections;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.Collections;

namespace Cobalt.StreamStorage;

public interface IDictionaryStorageObject : IStorageObject, ISortedDictionary<BinaryId, IStorageObject>, IDictionary<BinaryId, IStorageObject>, ICollection<KeyValuePair<BinaryId, IStorageObject>>, IEnumerable<KeyValuePair<BinaryId, IStorageObject>>, IEnumerable
{
}
