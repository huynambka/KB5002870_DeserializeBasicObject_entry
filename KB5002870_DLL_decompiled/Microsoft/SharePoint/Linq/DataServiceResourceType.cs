using System;
using System.Data.Services.Providers;

namespace Microsoft.SharePoint.Linq;

internal class DataServiceResourceType : ResourceType
{
	public string Token { get; private set; }

	public SPItemMappingInfo ItemMappingInfo { get; private set; }

	public DataServiceResourceTypeKind DataServiceResourceTypeKind { get; private set; }

	public DataServiceResourceType(Type instanceType, string namespaceName, string name, bool isMediaLinkEntry, string token, SPItemMappingInfo itemMappingInfo, DataServiceResourceTypeKind dataServiceResourceTypeKind)
		: base(instanceType, ResourceTypeKind.EntityType, null, namespaceName, name, isAbstract: false)
	{
		Token = token;
		base.IsMediaLinkEntry = isMediaLinkEntry;
		ItemMappingInfo = itemMappingInfo;
		base.IsOpenType = false;
		base.CanReflectOnInstanceType = false;
		DataServiceResourceTypeKind = dataServiceResourceTypeKind;
	}
}
