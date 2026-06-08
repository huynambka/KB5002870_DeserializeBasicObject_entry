using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface INamedMethodInstanceDictionary : IReadOnlyNamedDictionary<IMethodInstance>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IMethodInstance>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IMethodInstance>>, IEnumerable<KeyValuePair<string, IMethodInstance>>, IEnumerable
{
}
