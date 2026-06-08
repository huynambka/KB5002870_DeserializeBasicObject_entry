using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class UpdateFullItemsAlgorithm : UpdateItemsAlgorithm
{
	internal UpdateFullItemsAlgorithm()
	{
	}

	public override HybridTaxonomyStatus UpdateTaxonomyItems(RemoteDataPack remoteDataPack, UserPrincipalNameMapper userPrincipalNameMapper, bool isFullProperties, bool isFirstUpdate)
	{
		ULS.SendTraceTag(18932815u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to update full taxonomy items.");
		CommonUtilities.ConfirmNotNull(termStore, "LocalTermStore");
		CommonUtilities.ConfirmNotNull(targetGroupIds, "TargetGroupIds");
		PrepareDeletedItems(remoteDataPack);
		HybridTaxonomyStatus result = base.UpdateTaxonomyItems(remoteDataPack, userPrincipalNameMapper, isFullProperties, isFirstUpdate);
		ULS.SendTraceTag(18932816u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished updating full taxonomy items.");
		return result;
	}

	private void PrepareDeletedItems(RemoteDataPack remoteDataPack)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>(remoteDataPack.GroupCollection.Select((TermGroup g) => ((TaxonomyItem)g).Id));
		HashSet<Guid> hashSet2 = new HashSet<Guid>(remoteDataPack.TermSetCollection.Select((TermSet ts) => ((TaxonomyItem)ts).Id));
		HashSet<Tuple<Guid, Guid>> remoteExistTermIds = new HashSet<Tuple<Guid, Guid>>(remoteDataPack.TermCollection.Select((Term t) => new Tuple<Guid, Guid>(((TaxonomyItem)t.TermSet).Id, ((TaxonomyItem)t).Id)));
		foreach (Group group in termStore.Groups)
		{
			if (!targetGroupIds.Contains(group.Id))
			{
				continue;
			}
			if (!hashSet.Contains(group.Id))
			{
				remoteDataPack.DeletedGroupIds.Add(group.Id);
				continue;
			}
			foreach (TermSet termSet in group.TermSets)
			{
				if (!hashSet2.Contains(termSet.Id))
				{
					remoteDataPack.DeletedTermSetIds.Add(termSet.Id);
				}
				else
				{
					PrepareDeletedTerms(remoteDataPack, termSet, remoteExistTermIds);
				}
			}
		}
	}

	private void PrepareDeletedTerms(RemoteDataPack remoteDataPack, TermSetItem termSetItem, HashSet<Tuple<Guid, Guid>> remoteExistTermIds)
	{
		foreach (Term term in termSetItem.Terms)
		{
			Tuple<Guid, Guid> item = new Tuple<Guid, Guid>(term.TermSet.Id, term.Id);
			if (!remoteExistTermIds.Contains(item))
			{
				remoteDataPack.DeletedTermIds.Add(item);
			}
			else
			{
				PrepareDeletedTerms(remoteDataPack, term, remoteExistTermIds);
			}
		}
	}
}
