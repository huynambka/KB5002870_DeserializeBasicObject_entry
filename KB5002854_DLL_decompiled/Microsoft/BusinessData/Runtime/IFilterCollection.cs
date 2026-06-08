using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;

namespace Microsoft.BusinessData.Runtime;

public interface IFilterCollection : Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IFilter>, IEnumerable<IFilter>, IEnumerable
{
}
