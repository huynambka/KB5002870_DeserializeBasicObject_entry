using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class LocalService
{
	private TermStore termStore;

	private GroupCollection localRawGroups;

	private List<Guid> localTermSetIds;

	internal GroupCollection Groups => LocalRawGroups;

	public string Url => termStore.Session.Context.UrlOrEmpty;

	public IEnumerable<int> Languages => termStore.Languages;

	public GroupCollection LocalRawGroups
	{
		get
		{
			if (localRawGroups == null)
			{
				return localRawGroups = termStore.Groups;
			}
			return localRawGroups;
		}
	}

	public HashSet<Guid> LocalTermSetIds
	{
		get
		{
			if (localTermSetIds == null)
			{
				localTermSetIds = new List<Guid>();
				foreach (Group localRawGroup in LocalRawGroups)
				{
					if (!localRawGroup.IsSystemGroup && !localRawGroup.IsSiteCollectionGroup)
					{
						TermSetCollection termSets = localRawGroup.TermSets;
						localTermSetIds.AddRange(termSets.Select((TermSet termSet) => termSet.Id));
					}
				}
			}
			return new HashSet<Guid>(localTermSetIds);
		}
	}

	internal IEnumerable<string> GetAllPrincipalNames(string[] groupNames)
	{
		try
		{
			foreach (string name in groupNames)
			{
				Group group = Groups.GetByName(name);
				foreach (string groupManagerPrincipalName in group.GroupManagerPrincipalNames)
				{
					yield return groupManagerPrincipalName;
				}
				foreach (string contributorPrincipalName in group.ContributorPrincipalNames)
				{
					yield return contributorPrincipalName;
				}
				foreach (TermSet termSet in group.TermSets)
				{
					foreach (string stakeholder in termSet.Stakeholders)
					{
						yield return stakeholder;
					}
					if (!string.IsNullOrEmpty(termSet.Owner))
					{
						yield return termSet.Owner;
					}
					foreach (Term term in termSet.GetAllTermsIncludeDeprecated())
					{
						if (!string.IsNullOrEmpty(term.Owner))
						{
							yield return term.Owner;
						}
					}
				}
			}
		}
		finally
		{
		}
	}

	internal LocalService(TermStore termStore)
	{
		this.termStore = termStore;
		localTermSetIds = null;
		localRawGroups = null;
	}

	public HybridTaxonomyStatus UpdateTaxonomyItems(IUpdateItemsAlgorithm updateItemsAlgorithm, UserPrincipalNameMapper userNameMapper, RemoteDataPack remoteDataPack, bool isFullProperties, bool isFirstUpdate, HashSet<Guid> targetGroupIds)
	{
		updateItemsAlgorithm.TermStore = termStore;
		updateItemsAlgorithm.TargetGroupIds = targetGroupIds;
		return updateItemsAlgorithm.UpdateTaxonomyItems(remoteDataPack, userNameMapper, isFullProperties, isFirstUpdate);
	}

	public static IUpdateItemsAlgorithm GetUpdateItemsAlgorithm(bool isIncremental)
	{
		if (isIncremental)
		{
			return new UpdateIncrementalItemsAlgorithm();
		}
		return new UpdateFullItemsAlgorithm();
	}
}
