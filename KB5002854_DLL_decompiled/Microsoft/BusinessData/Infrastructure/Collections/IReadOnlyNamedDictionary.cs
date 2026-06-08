using System.Collections;
using System.Collections.Generic;

namespace Microsoft.BusinessData.Infrastructure.Collections;

public interface IReadOnlyNamedDictionary<TValue> : IReadOnlyDictionary<string, TValue>, IReadOnlyCollection<KeyValuePair<string, TValue>>, IEnumerable<KeyValuePair<string, TValue>>, IEnumerable
{
}
