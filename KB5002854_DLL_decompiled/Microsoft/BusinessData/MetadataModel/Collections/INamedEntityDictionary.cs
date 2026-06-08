using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface INamedEntityDictionary : IReadOnlyNamedDictionary<IEntity>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IEntity>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IEntity>>, IEnumerable<KeyValuePair<string, IEntity>>, IEnumerable
{
}
