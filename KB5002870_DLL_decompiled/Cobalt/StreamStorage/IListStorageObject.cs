using System.Collections;
using System.Collections.Generic;

namespace Cobalt.StreamStorage;

public interface IListStorageObject : IStorageObject, IList<IStorageObject>, ICollection<IStorageObject>, IEnumerable<IStorageObject>, IEnumerable
{
}
