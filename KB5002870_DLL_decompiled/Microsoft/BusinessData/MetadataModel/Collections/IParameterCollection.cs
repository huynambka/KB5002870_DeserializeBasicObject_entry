using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.MetadataModel.Collections;

public interface IParameterCollection : Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IParameter>, IEnumerable<IParameter>, IEnumerable
{
}
