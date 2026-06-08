using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface IIdentifierCollection : Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IIdentifier>, IEnumerable<IIdentifier>, IEnumerable
{
}
