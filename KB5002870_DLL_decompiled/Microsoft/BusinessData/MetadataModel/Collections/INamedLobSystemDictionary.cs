using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface INamedLobSystemDictionary : IReadOnlyNamedDictionary<ILobSystem>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, ILobSystem>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, ILobSystem>>, IEnumerable<KeyValuePair<string, ILobSystem>>, IEnumerable
{
}
