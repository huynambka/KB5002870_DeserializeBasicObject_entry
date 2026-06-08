using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface INamedLobSystemInstanceDictionary : IReadOnlyNamedDictionary<ILobSystemInstance>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, ILobSystemInstance>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>, IEnumerable<KeyValuePair<string, ILobSystemInstance>>, IEnumerable
{
}
