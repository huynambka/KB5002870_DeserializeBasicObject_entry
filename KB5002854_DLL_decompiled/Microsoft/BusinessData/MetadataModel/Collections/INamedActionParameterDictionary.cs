using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface INamedActionParameterDictionary : IReadOnlyNamedDictionary<IActionParameter>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IActionParameter>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IActionParameter>>, IEnumerable<KeyValuePair<string, IActionParameter>>, IEnumerable
{
}
