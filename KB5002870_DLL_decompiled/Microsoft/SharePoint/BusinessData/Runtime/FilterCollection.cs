using System.Collections;
using System.Collections.Generic;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class FilterCollection : ReadOnlyCollection<IFilter>, IFilterCollection, IReadOnlyCollection<IFilter>, IEnumerable<IFilter>, IEnumerable
{
	internal FilterCollection()
		: base(5)
	{
	}

	internal FilterCollection(int capacity)
		: base(capacity)
	{
	}
}
