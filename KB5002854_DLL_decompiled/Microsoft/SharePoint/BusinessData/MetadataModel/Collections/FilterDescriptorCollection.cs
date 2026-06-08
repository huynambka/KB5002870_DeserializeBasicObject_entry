using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class FilterDescriptorCollection : ReadOnlyCollection<IFilterDescriptor>, IFilterDescriptorCollection, IReadOnlyCollection<IFilterDescriptor>, IEnumerable<IFilterDescriptor>, IEnumerable
{
	public FilterDescriptorCollection()
		: base(5)
	{
	}

	public FilterDescriptorCollection(int capacity)
		: base(capacity)
	{
	}
}
