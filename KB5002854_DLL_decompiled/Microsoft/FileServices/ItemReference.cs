using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "itemReference", RequiredRight = ResourceRight.None, ServerTypeId = "1C867935-E0F6-4F2D-8D88-5FFB26D3D78E", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true)]
internal sealed class ItemReference
{
	[ClientCallableProperty(Name = "driveId", RequiredRight = ResourceRight.None)]
	public string DriveId { get; set; }

	[ClientCallableProperty(Name = "driveType", RequiredRight = ResourceRight.None)]
	public string DriveType { get; set; }

	[ClientCallableProperty(Name = "id", RequiredRight = ResourceRight.None)]
	public string Id { get; set; }

	[ClientCallableProperty(Name = "listId", RequiredRight = ResourceRight.None)]
	public string ListId { get; set; }

	[ClientCallableProperty(Name = "path", RequiredRight = ResourceRight.None)]
	public string Path { get; set; }

	[ClientCallableProperty(Name = "siteId", RequiredRight = ResourceRight.None)]
	public string SiteId { get; set; }

	public SharepointIdFacet SharepointIds { get; set; }

	[ClientCallableProperty(Name = "sharepointIds", RequiredForHttpPutRequest = false, RequiredRight = ResourceRight.None, ExcludeFromDefaultRetrieve = true)]
	public SharepointIdFacet SharepointIdsForServerRuntime
	{
		get
		{
			RESTfulQuery currentQuery = SPObjectFactory.Instance.CurrentQuery;
			if (currentQuery != null)
			{
				RestSelectExpandQuery restSelectExpandQuery = currentQuery.Select;
				if (restSelectExpandQuery != null && restSelectExpandQuery.Properties.ContainsKey("sharepointIds"))
				{
					return SharepointIds;
				}
			}
			return null;
		}
		set
		{
			SharepointIds = value;
		}
	}
}
