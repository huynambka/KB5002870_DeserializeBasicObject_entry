using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface INamedPropertyDictionary : IReadOnlyNamedDictionary<object>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, object>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
}
