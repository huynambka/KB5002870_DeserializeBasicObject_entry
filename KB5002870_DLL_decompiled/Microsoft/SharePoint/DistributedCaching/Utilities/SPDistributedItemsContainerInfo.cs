using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[Guid("39F83A90-619B-41E5-994B-9B293D1FFE68")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPDistributedItemsContainerInfo : SPPersistedObject
{
	[Persisted]
	private SPDistributedItemsContainerAttributes _attributes;

	[Persisted]
	private SPDistributedCacheContainerType _containerType;

	internal SPDistributedItemsContainerAttributes Attributes => _attributes;

	internal SPDistributedCacheContainerType ContainerType => _containerType;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPDistributedItemsContainerInfo()
	{
	}

	public SPDistributedItemsContainerInfo(string name, SPDistributedItemsContainerAttributes attributes, SPDistributedCacheContainerType containerType, SPDistributedCacheClusterInfo parent)
		: base(name, parent)
	{
		_attributes = attributes;
		_containerType = containerType;
	}
}
