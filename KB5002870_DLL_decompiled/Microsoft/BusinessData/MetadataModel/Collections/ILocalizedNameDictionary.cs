using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface ILocalizedNameDictionary : Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<int, string>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<int, string>>, IEnumerable<KeyValuePair<int, string>>, IEnumerable
{
}
