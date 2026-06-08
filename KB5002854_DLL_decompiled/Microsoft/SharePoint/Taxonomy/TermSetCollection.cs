using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Generic;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "659DF998-3955-45fa-B64E-3D6CA277A97A", CollectionChildItemType = typeof(TermSet), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TermSetCollection : TaxonomyItemCollection<TermSet>
{
	internal static TermSetCollection CreateTermSetCollection(List<SharedTermSet> sharedTermSets, TermStore termStore)
	{
		Collection<TermSet> collection = new Collection<TermSet>();
		foreach (SharedTermSet sharedTermSet in sharedTermSets)
		{
			TermSet termSet = TermSet.TryCreateTermSet(sharedTermSet, termStore);
			if (termSet != null)
			{
				collection.Add(termSet);
			}
		}
		return new TermSetCollection(collection);
	}

	private TermSetCollection()
	{
	}

	internal TermSetCollection(Collection<TermSet> collection)
		: base(collection)
	{
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermSet GetById(Guid index)
	{
		return base[index];
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TermSet GetByName(string index)
	{
		return base[index];
	}

	internal override Guid GetGuidIndex(TermSet collectionMember)
	{
		CommonUtilities.ConfirmNotNull(collectionMember, "collectionMember");
		return collectionMember.Id;
	}

	internal override string GetStringIndex(TermSet collectionMember)
	{
		CommonUtilities.ConfirmNotNull(collectionMember, "collectionMember");
		return collectionMember.Name;
	}
}
