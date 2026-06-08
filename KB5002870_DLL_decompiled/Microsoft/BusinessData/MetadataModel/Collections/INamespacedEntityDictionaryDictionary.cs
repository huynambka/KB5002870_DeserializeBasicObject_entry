using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface INamespacedEntityDictionaryDictionary : IReadOnlyNamedDictionary<INamedEntityDictionary>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, INamedEntityDictionary>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>, IEnumerable<KeyValuePair<string, INamedEntityDictionary>>, IEnumerable<IEntity>, IEnumerable
{
	int EntityCount { get; }

	new IEnumerator<IEntity> GetEnumerator();
}
