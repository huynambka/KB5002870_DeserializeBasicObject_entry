using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "FEF2ACDD-8FB1-40b9-A8B0-CCD9512A9105", Name = "TermGroupCollection", CollectionChildItemType = typeof(Group), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class GroupCollection : TaxonomyItemCollection<Group>
{
	internal static GroupCollection CreateGroupCollection(List<SharedGroup> sharedGroups, TermStore termStore)
	{
		return CreateGroupCollection(sharedGroups, termStore, doIncludeSiteCollectionGroups: true);
	}

	internal static GroupCollection CreateGroupCollection(List<SharedGroup> sharedGroups, TermStore termStore, bool doIncludeSiteCollectionGroups)
	{
		Collection<Group> collection = new Collection<Group>();
		foreach (SharedGroup sharedGroup in sharedGroups)
		{
			if (doIncludeSiteCollectionGroups || (!doIncludeSiteCollectionGroups && sharedGroup.Type != GroupType.SiteCollectionGroup))
			{
				collection.Add(Group.CreateGroup(sharedGroup, termStore));
			}
		}
		return new GroupCollection(collection);
	}

	internal static GroupCollection CreateGroupCollection(List<SharedGroup> sharedGroups, TermStore termStore, SPSite site, Group localSiteCollectionGroup)
	{
		Collection<Group> collection = new Collection<Group>();
		foreach (SharedGroup sharedGroup in sharedGroups)
		{
			if (sharedGroup.Type != GroupType.SiteCollectionGroup || (localSiteCollectionGroup != null && !(sharedGroup.UniqueId != localSiteCollectionGroup.Id)) || sharedGroup.SiteCollectionUrls.Contains(site.Url))
			{
				collection.Add(Group.CreateGroup(sharedGroup, termStore));
			}
		}
		return new GroupCollection(collection);
	}

	private GroupCollection()
	{
	}

	internal GroupCollection(Collection<Group> collection)
		: base(collection)
	{
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal Group GetById(Guid index)
	{
		return base[index];
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal Group GetByName(string index)
	{
		return base[index];
	}

	internal override Guid GetGuidIndex(Group collectionMember)
	{
		CommonUtilities.ConfirmNotNull(collectionMember, "collectionMember");
		return collectionMember.Id;
	}

	internal override string GetStringIndex(Group collectionMember)
	{
		CommonUtilities.ConfirmNotNull(collectionMember, "collectionMember");
		return collectionMember.Name;
	}
}
