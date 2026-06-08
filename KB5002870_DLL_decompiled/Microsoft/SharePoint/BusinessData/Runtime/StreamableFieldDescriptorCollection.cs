using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class StreamableFieldDescriptorCollection : ReadOnlyCollection<IStreamableFieldDescriptor>, IStreamableFieldDescriptorCollection, IReadOnlyCollection<IStreamableFieldDescriptor>, IEnumerable<IStreamableFieldDescriptor>, IEnumerable
{
	public StreamableFieldDescriptorCollection()
	{
	}

	public StreamableFieldDescriptorCollection(int size)
		: base(size)
	{
	}
}
