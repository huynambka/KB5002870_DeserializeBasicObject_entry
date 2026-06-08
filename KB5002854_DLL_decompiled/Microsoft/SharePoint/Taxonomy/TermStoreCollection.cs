using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "E4A57A1E-7778-43ff-A88A-D5A61B231AFA", CollectionChildItemType = typeof(TermStore), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TermStoreCollection : IndexedCollection<TermStore>
{
	private TermStoreCollection()
	{
	}

	internal TermStoreCollection(Collection<TermStore> collection)
		: base(collection)
	{
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermStore GetById(Guid index)
	{
		return base[index];
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermStore GetByName(string index)
	{
		return base[index];
	}

	internal override Guid GetGuidIndex(TermStore collectionMember)
	{
		CommonUtilities.ConfirmNotNull(collectionMember, "collectionMember");
		return collectionMember.Id;
	}

	internal override string GetStringIndex(TermStore collectionMember)
	{
		CommonUtilities.ConfirmNotNull(collectionMember, "collectionMember");
		return collectionMember.Name;
	}
}
