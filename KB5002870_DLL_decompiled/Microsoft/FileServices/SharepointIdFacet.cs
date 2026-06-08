using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "sharepointIds", RequiredRight = ResourceRight.None, ServerTypeId = "8571A5D6-FE5B-4312-B7CC-3F8D7A861A22", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SharepointIdFacet
{
	[ClientCallableProperty(Name = "listItemUniqueId", RequiredRight = ResourceRight.None)]
	public string ListItemUniqueId { get; set; }

	[ClientCallableProperty(Name = "listItemId", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string ListItemId { get; set; }

	[ClientCallableProperty(Name = "tenantId", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string TenantId { get; set; }

	[ClientCallableProperty(Name = "siteId", RequiredRight = ResourceRight.None)]
	public string SiteId { get; set; }

	[ClientCallableProperty(Name = "syncResourceId", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string SyncResourceId { get; set; }

	[ClientCallableProperty(Name = "webId", RequiredRight = ResourceRight.None)]
	public string WebId { get; set; }

	[ClientCallableProperty(Name = "listId", RequiredRight = ResourceRight.None)]
	public string ListId { get; set; }

	[ClientCallableProperty(Name = "tenantDisplayName", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string TenantDisplayName { get; set; }

	[ClientCallableProperty(Name = "siteUrl", RequiredRight = ResourceRight.None, SetProperty = false)]
	public string SiteUrl { get; set; }

	[ClientCallableProperty(Name = "shareId", RequiredRight = ResourceRight.None, SetProperty = false)]
	public Guid? ShareId { get; set; }

	internal SharepointIdFacet()
	{
	}

	internal SharepointIdFacet(SharepointIdFacet sharepointIdFacetToCopy)
	{
		ListId = sharepointIdFacetToCopy.ListId;
		ListItemId = sharepointIdFacetToCopy.ListItemId;
		ListItemUniqueId = sharepointIdFacetToCopy.ListItemUniqueId;
		SiteId = sharepointIdFacetToCopy.SiteId;
		SiteUrl = sharepointIdFacetToCopy.SiteUrl;
		SyncResourceId = sharepointIdFacetToCopy.SyncResourceId;
		TenantId = sharepointIdFacetToCopy.TenantId;
		WebId = sharepointIdFacetToCopy.WebId;
	}

	internal SharepointIdFacet(string siteId, string webId, string listId, string listItemUniqueId, string listItemId, string siteUrl)
	{
		if (!string.IsNullOrEmpty(listItemUniqueId))
		{
			listItemUniqueId = FileServiceHelper.EnsureConsistentGuidFormat(listItemUniqueId);
		}
		ListItemUniqueId = listItemUniqueId;
		ListItemId = listItemId;
		ListId = listId;
		WebId = webId;
		SiteId = siteId;
		SiteUrl = siteUrl;
		if (listItemUniqueId != null)
		{
			SyncResourceId = listItemUniqueId.Replace("-", string.Empty);
		}
	}

	internal SharepointIdFacet(Guid siteId, Guid webId, Guid listId, Guid listItemUniqueId, string listItemId, string siteUrl)
		: this(siteId.ToString(), webId.ToString(), listId.ToString(), listItemUniqueId.ToString(), listItemId, siteUrl)
	{
	}
}
