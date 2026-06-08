using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[ClientCallableType(ServerTypeId = "E33CCA95-E780-4A9E-8704-FEE069A29E02", CollectionChildItemType = typeof(TypeDescriptor))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class TypeDescriptorCollection : ReadOnlyCollection<ITypeDescriptor>, ITypeDescriptorCollection, IReadOnlyCollection<ITypeDescriptor>, IEnumerable<ITypeDescriptor>, IEnumerable
{
	public TypeDescriptorCollection()
		: base(5)
	{
	}

	public TypeDescriptorCollection(int capacity)
		: base(capacity)
	{
	}
}
