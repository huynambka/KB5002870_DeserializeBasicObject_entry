using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class RemoteService
{
	private const int MinBatchSize = 16;

	private const int MaxRetryCount = 5;

	private Dictionary<Guid, TermGroup> remoteTermStoreGroups;

	private Dictionary<Guid, TermSet> remoteTermStoreTermSets;

	private Dictionary<Tuple<Guid, Guid>, Term> remoteTermStoreTermMemeberships;

	private Dictionary<Guid, Term> remoteTermStoreTerms;

	private Dictionary<string, string> mappedPrincipalNames;

	private TaxonomyCsomBatch currentBatch;

	private int csomRequestCount;

	private int batchSize = 128;

	private TermStore termStore;

	private ClientContext clientContext;

	private HashSet<Guid> specialGroupIds;

	private HashSet<Guid> specialTermSetIds = new HashSet<Guid>
	{
		SearchDictionaryTermSetGuidCompanyInclusions, SearchDictionaryTermSetGuidCompanyExclusions, SearchDictionaryTermSetGuidQuerySpellCheckInclusions, SearchDictionaryTermSetGuidQuerySpellCheckExclusions, PeopleTermSetGuidLocation, PeopleTermSetGuidDepartment, PeopleTermSetGuidJobTitle, SearchTermSetCommunitySiteNavigation, SearchTermSetGenericSiteNavigation, SearchTermSetMySiteNavigation,
		SystemTermSetHashtags
	};

	private static readonly Guid SearchDictionaryGroupGuid = new Guid("D87B6A37-C801-4A36-9046-6296D4779C87");

	private static readonly Guid SearchDictionaryTermSetGuidCompanyInclusions = new Guid("C866CA65-F095-4A16-9249-028D500F7703");

	private static readonly Guid SearchDictionaryTermSetGuidCompanyExclusions = new Guid("D41A92EC-33DC-4720-BD03-3A00287653E4");

	private static readonly Guid SearchDictionaryTermSetGuidQuerySpellCheckInclusions = new Guid("22035077-2E30-450F-99AC-889A3BEC24D8");

	private static readonly Guid SearchDictionaryTermSetGuidQuerySpellCheckExclusions = new Guid("190A2C19-CB43-4B06-B5BB-DB50945AEFBF");

	private static readonly Guid PeopleTermSetGuidLocation = new Guid("b49f64b3-4722-4336-9a5c-56c326b344d4");

	private static readonly Guid PeopleTermSetGuidDepartment = new Guid("8ed8c9ea-7052-4c1d-a4d7-b9c10bffea6f");

	private static readonly Guid PeopleTermSetGuidJobTitle = new Guid("386095d1-c68d-4c6d-b587-48ddaf1aecc9");

	private static readonly Guid SearchTermSetCommunitySiteNavigation = new Guid("93556E24-926E-4279-9885-C3C015A05C31");

	private static readonly Guid SearchTermSetGenericSiteNavigation = new Guid("5ED9F9DA-F87C-4f97-BED8-587D5651DC83");

	private static readonly Guid SearchTermSetMySiteNavigation = new Guid("55347571-36C0-4bec-A309-259C306813FF");

	private static readonly Guid SystemTermSetHashtags = new Guid("3ceb0050-69a1-40e7-a427-83e2fac80c27");

	internal int MigratedGroupCount => remoteTermStoreGroups.Count;

	internal int MigrateTermSetCount => remoteTermStoreTermSets.Count;

	internal int MigratedTermCount => remoteTermStoreTermMemeberships.Count;

	public TermGroupCollection RemoteRawGroups => termStore.Groups;

	public IEnumerable<int> Languages => termStore.Languages;

	internal void InitializeMigration()
	{
		remoteTermStoreGroups = new Dictionary<Guid, TermGroup>();
		remoteTermStoreTermSets = new Dictionary<Guid, TermSet>();
		remoteTermStoreTermMemeberships = new Dictionary<Tuple<Guid, Guid>, Term>();
		remoteTermStoreTerms = new Dictionary<Guid, Term>();
		currentBatch = new TaxonomyCsomBatch();
		csomRequestCount = 0;
		((ClientRuntimeContext)clientContext).Load<TermStore>(termStore, new Expression<Func<TermStore, object>>[5]
		{
			(TermStore ts) => ts.DefaultLanguage,
			(TermStore ts) => ts.Languages,
			(TermStore ts) => ts.WorkingLanguage,
			(TermStore ts) => ts.Id,
			(TermStore ts) => ClientObjectQueryableExtension.Include<TermGroup>((IQueryable<TermGroup>)ts.Groups, new Expression<Func<TermGroup, object>>[4]
			{
				(TermGroup g) => ((TaxonomyItem)g).Name,
				(TermGroup g) => ((TaxonomyItem)g).Id,
				(TermGroup g) => g.IsSystemGroup,
				(TermGroup g) => g.IsSiteCollectionGroup
			})
		});
		((ClientRuntimeContext)clientContext).ExecuteQuery();
	}

	internal void SetMappedPrincipalNames(Dictionary<string, string> mappedUserNames)
	{
		mappedPrincipalNames = mappedUserNames;
	}

	internal void CreateGroup(Group group)
	{
		CommonUtilities.ConfirmNotNull(mappedPrincipalNames, "mappedPrincipalNames");
		currentBatch.AddGroup(group);
		TermGroup val = termStore.CreateGroup(group.Name, group.Id);
		val.Description = group.Description;
		foreach (SPAce<TaxonomyRights> groupManager in group.GroupManagers)
		{
			string value = null;
			mappedPrincipalNames.TryGetValue(groupManager.PrincipalName, out value);
			if (value != null)
			{
				val.AddGroupManager(value);
				continue;
			}
			ULS.SendTraceTag(18994339u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to map the group manager identity: {0}, group manager: {1}", group.Name, groupManager.PrincipalName);
		}
		foreach (SPAce<TaxonomyRights> contributor in group.Contributors)
		{
			string value2 = null;
			mappedPrincipalNames.TryGetValue(contributor.PrincipalName, out value2);
			if (value2 != null)
			{
				val.AddContributor(value2);
				continue;
			}
			ULS.SendTraceTag(18994368u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to map the group contributor identity: {0}, group contributor: {1}", group.Name, contributor.PrincipalName);
		}
		remoteTermStoreGroups[group.Id] = val;
		CommitBatchRequest();
	}

	internal void CreateTermSet(TermSet termSet)
	{
		CommonUtilities.ConfirmNotNull(mappedPrincipalNames, "mappedPrincipalNames");
		currentBatch.AddTermSet(termSet);
		TermGroup val = remoteTermStoreGroups[termSet.Group.Id];
		TermSet val2 = val.CreateTermSet(termSet.Name, termSet.Id, termStore.DefaultLanguage);
		val2.Description = termSet.Description;
		val2.Contact = termSet.Contact;
		val2.IsOpenForTermCreation = termSet.IsOpenForTermCreation;
		((TermSetItem)val2).IsAvailableForTagging = termSet.IsAvailableForTagging;
		((TermSetItem)val2).CustomSortOrder = termSet.CustomSortOrder;
		string value = null;
		if (!string.IsNullOrEmpty(termSet.Owner))
		{
			mappedPrincipalNames.TryGetValue(termSet.Owner, out value);
			if (value != null)
			{
				((TermSetItem)val2).Owner = value;
			}
			else
			{
				((TermSetItem)val2).Owner = string.Empty;
				ULS.SendTraceTag(18994369u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to map the owner identity of Term Set: {0}, owner: {1}", termSet.Name, termSet.Owner);
			}
		}
		else
		{
			((TermSetItem)val2).Owner = string.Empty;
		}
		foreach (KeyValuePair<string, string> customProperty in termSet.CustomProperties)
		{
			((TermSetItem)val2).SetCustomProperty(customProperty.Key, customProperty.Value);
		}
		foreach (string stakeholder in termSet.Stakeholders)
		{
			mappedPrincipalNames.TryGetValue(stakeholder, out value);
			if (value != null)
			{
				val2.AddStakeholder(value);
				continue;
			}
			ULS.SendTraceTag(18994370u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to map the stakeholder identity of Term Set: {0}, stakeholder: {1}", termSet.Name, stakeholder);
		}
		remoteTermStoreTermSets[termSet.Id] = val2;
		CommitBatchRequest();
	}

	internal void CreateTerm(Term term)
	{
		Tuple<Guid, Guid> key = new Tuple<Guid, Guid>(term.TermSet.Id, term.Id);
		if (remoteTermStoreTermMemeberships.ContainsKey(key))
		{
			return;
		}
		TermSetItem val;
		if (term.Parent != null)
		{
			Tuple<Guid, Guid> key2 = new Tuple<Guid, Guid>(term.TermSet.Id, term.Parent.Id);
			if (!remoteTermStoreTermMemeberships.ContainsKey(key2))
			{
				CreateTerm(term.Parent);
			}
			val = (TermSetItem)(object)remoteTermStoreTermMemeberships[key2];
		}
		else
		{
			val = (TermSetItem)(object)remoteTermStoreTermSets[term.TermSet.Id];
		}
		Term val2 = null;
		if (!remoteTermStoreTerms.ContainsKey(term.Id))
		{
			currentBatch.AddSourceTerm(term);
			val2 = CreateSourceTerm(val, term);
			remoteTermStoreTerms[term.Id] = val2;
		}
		else
		{
			val2 = val.ReuseTerm(remoteTermStoreTerms[term.Id], false);
		}
		val2 = SetTermLocalProperties(term, val2);
		remoteTermStoreTermMemeberships[key] = val2;
		currentBatch.AddTermMembership(term);
		CommitBatchRequest();
	}

	private Term CreateSourceTerm(TermSetItem parent, Term term)
	{
		CommonUtilities.ConfirmNotNull(mappedPrincipalNames, "mappedPrincipalNames");
		Term val = parent.CreateTerm(term.Name, termStore.DefaultLanguage, term.Id);
		string value = null;
		if (!string.IsNullOrEmpty(term.Owner))
		{
			mappedPrincipalNames.TryGetValue(term.Owner, out value);
			if (value != null)
			{
				((TermSetItem)val).Owner = value;
			}
			else
			{
				((TermSetItem)val).Owner = string.Empty;
				ULS.SendTraceTag(18994371u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Failed to map the owner identity of Term: {0}, owner: {1}", term.Name, term.Owner);
			}
		}
		else
		{
			((TermSetItem)val).Owner = string.Empty;
		}
		foreach (KeyValuePair<int, string> description in term.SharedTerm.Descriptions)
		{
			val.SetDescription(description.Value, description.Key);
		}
		foreach (KeyValuePair<int, string> defaultLabel in term.SharedTerm.DefaultLabels)
		{
			if (defaultLabel.Key != termStore.DefaultLanguage || !defaultLabel.Value.Equals(term.Name, StringComparison.OrdinalIgnoreCase))
			{
				val.CreateLabel(defaultLabel.Value, defaultLabel.Key, true);
			}
		}
		foreach (KeyValuePair<int, List<string>> nonDefaultLabel in term.SharedTerm.NonDefaultLabels)
		{
			foreach (string item in nonDefaultLabel.Value)
			{
				val.CreateLabel(item, nonDefaultLabel.Key, false);
			}
		}
		foreach (KeyValuePair<string, string> customProperty in term.CustomProperties)
		{
			((TermSetItem)val).SetCustomProperty(customProperty.Key, customProperty.Value);
		}
		foreach (Guid mergedTermId in term.MergedTermIds)
		{
			Term val2 = parent.CreateTerm(mergedTermId.ToString(), termStore.DefaultLanguage, mergedTermId);
			val = val2.Merge(val);
			Label byValue = val.Labels.GetByValue(mergedTermId.ToString());
			byValue.DeleteObject();
		}
		return val;
	}

	internal void SetDeprecatedTerm(Tuple<Guid, Guid> uniqueKey)
	{
		currentBatch.AddDeprecatedTerm(uniqueKey);
		Term val = remoteTermStoreTermMemeberships[uniqueKey];
		val.Deprecate(true);
		CommitBatchRequest();
	}

	internal void SetPinnedTermLocalProperties(Term term)
	{
		currentBatch.AddPinnedTerm(term);
		Term termInTermSet = termStore.GetTermInTermSet(term.TermSet.Id, term.Id);
		SetTermLocalProperties(term, termInTermSet);
		CommitBatchRequest();
	}

	internal void ReassignSourceTerm(Tuple<Guid, Guid> uniqueKey)
	{
		currentBatch.AddSourceTermMembership(uniqueKey);
		Term val = remoteTermStoreTermMemeberships[uniqueKey];
		Term val2 = remoteTermStoreTerms[uniqueKey.Item2];
		if (val2 != val)
		{
			val2.ReassignSourceTerm(val);
		}
		CommitBatchRequest();
	}

	internal static Term SetTermLocalProperties(Term term, Term newTerm)
	{
		foreach (KeyValuePair<string, string> localCustomProperty in term.LocalCustomProperties)
		{
			newTerm.SetLocalCustomProperty(localCustomProperty.Key, localCustomProperty.Value);
		}
		((TermSetItem)newTerm).IsAvailableForTagging = term.IsAvailableForTagging;
		((TermSetItem)newTerm).CustomSortOrder = term.CustomSortOrder;
		return newTerm;
	}

	internal void CreatePinedRootTerm(Term term)
	{
		currentBatch.AddPinnedRootTerm(term);
		Tuple<Guid, Guid> key = new Tuple<Guid, Guid>(term.PinSourceTermSet.Id, term.Id);
		Term val = remoteTermStoreTermMemeberships[key];
		TermSetItem val2;
		if (term.Parent != null)
		{
			Tuple<Guid, Guid> key2 = new Tuple<Guid, Guid>(term.TermSet.Id, term.Parent.Id);
			val2 = (TermSetItem)(object)remoteTermStoreTermMemeberships[key2];
		}
		else
		{
			val2 = (TermSetItem)(object)remoteTermStoreTermSets[term.TermSet.Id];
		}
		val2.ReuseTermWithPinning(val);
		CommitBatchRequest();
	}

	internal void CommitBatchRequest()
	{
		checked
		{
			csomRequestCount++;
			if (csomRequestCount >= batchSize)
			{
				csomRequestCount = 0;
				ExecuteClientQueryWithRetry();
			}
		}
	}

	private static bool IsClientObjectNull(ClientObject clientObject)
	{
		if (clientObject == null)
		{
			return true;
		}
		if (!clientObject.ServerObjectIsNull.HasValue)
		{
			return false;
		}
		return clientObject.ServerObjectIsNull.Value;
	}

	private bool IsCurrentBatchSuccess()
	{
		ULS.SendTraceTag(18941325u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Begin refreshed current batch");
		foreach (Group group in currentBatch.Groups)
		{
			remoteTermStoreGroups[group.Id] = termStore.GetGroup(group.Id);
		}
		foreach (TermSet termSet in currentBatch.TermSets)
		{
			remoteTermStoreTermSets[termSet.Id] = termStore.GetTermSet(termSet.Id);
		}
		foreach (Term termMembership in currentBatch.TermMemberships)
		{
			remoteTermStoreTermMemeberships[new Tuple<Guid, Guid>(termMembership.TermSet.Id, termMembership.Id)] = termStore.GetTermInTermSet(termMembership.TermSet.Id, termMembership.Id);
		}
		foreach (Term sourceTerm in currentBatch.SourceTerms)
		{
			remoteTermStoreTerms[sourceTerm.Id] = remoteTermStoreTermMemeberships[new Tuple<Guid, Guid>(sourceTerm.TermSet.Id, sourceTerm.Id)];
		}
		ICollection<Term> collection = new Collection<Term>();
		foreach (Term pinnedRootTerm in currentBatch.PinnedRootTerms)
		{
			collection.Add(termStore.GetTermInTermSet(pinnedRootTerm.TermSet.Id, pinnedRootTerm.Id));
		}
		ICollection<Term> collection2 = new Collection<Term>();
		foreach (Tuple<Guid, Guid> sourceTermMembership in currentBatch.SourceTermMemberships)
		{
			Term termInTermSet = termStore.GetTermInTermSet(sourceTermMembership.Item1, sourceTermMembership.Item2);
			collection2.Add(termInTermSet);
			((ClientRuntimeContext)clientContext).Load<Term>(termInTermSet, new Expression<Func<Term, object>>[1]
			{
				(Term term) => term.IsSourceTerm
			});
		}
		((ClientRuntimeContext)clientContext).ExecuteQuery();
		ULS.SendTraceTag(18941326u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Refreshed current batch successfully");
		if (currentBatch.Groups.Any((Group group) => IsClientObjectNull((ClientObject)(object)remoteTermStoreGroups[group.Id])))
		{
			ULS.SendTraceTag(18941327u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not all Groups were created!");
			return false;
		}
		if (currentBatch.TermSets.Any((TermSet termSet) => IsClientObjectNull((ClientObject)(object)remoteTermStoreTermSets[termSet.Id])))
		{
			ULS.SendTraceTag(18941328u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not all Term Sets were created!");
			return false;
		}
		if (currentBatch.TermMemberships.Any((Term membership) => IsClientObjectNull((ClientObject)(object)remoteTermStoreTermMemeberships[new Tuple<Guid, Guid>(membership.TermSet.Id, membership.Id)])))
		{
			ULS.SendTraceTag(18941329u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not all memberships were created!");
			return false;
		}
		if (currentBatch.SourceTerms.Any((Term term) => IsClientObjectNull((ClientObject)(object)remoteTermStoreTerms[term.Id])))
		{
			ULS.SendTraceTag(18941330u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not all sources Terms were created!");
			return false;
		}
		if (collection.Any(IsClientObjectNull))
		{
			ULS.SendTraceTag(18941331u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not all pinned Terms were created!");
			return false;
		}
		if (collection2.Any((Term term) => !term.IsSourceTerm))
		{
			ULS.SendTraceTag(19694295u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Not all source term memberships were created!");
			return false;
		}
		if (currentBatch.DeprecatedTerms.Count() != 0)
		{
			ULS.SendTraceTag(18941332u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deprecated Terms is not empty");
			return false;
		}
		if (currentBatch.PinnedTerms.Count() != 0)
		{
			ULS.SendTraceTag(18994372u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Pinned Terms is not empty");
			return false;
		}
		return true;
	}

	private void ReCommitBatchRequest(int reCommitBatchSize = int.MaxValue)
	{
		ULS.SendTraceTag(18941333u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Re-commit current batch in Migration");
		int num = batchSize;
		batchSize = int.MaxValue;
		foreach (Group group in currentBatch.Groups)
		{
			remoteTermStoreGroups.Remove(group.Id);
		}
		foreach (TermSet termSet in currentBatch.TermSets)
		{
			remoteTermStoreTermSets.Remove(termSet.Id);
		}
		foreach (Term termMembership in currentBatch.TermMemberships)
		{
			remoteTermStoreTermMemeberships.Remove(new Tuple<Guid, Guid>(termMembership.TermSet.Id, termMembership.Id));
		}
		foreach (Term sourceTerm in currentBatch.SourceTerms)
		{
			remoteTermStoreTerms.Remove(sourceTerm.Id);
		}
		int actionCount = 0;
		int num2 = 0;
		foreach (Group group2 in currentBatch.Groups)
		{
			CreateGroup(group2);
			ExecuteClientQueryInBatch(ref actionCount, reCommitBatchSize);
		}
		checked
		{
			ULS.SendTraceTag(18941334u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Re-commit {0} group(s)", actionCount - num2);
			num2 = actionCount;
			foreach (TermSet termSet2 in currentBatch.TermSets)
			{
				CreateTermSet(termSet2);
				ExecuteClientQueryInBatch(ref actionCount, reCommitBatchSize);
			}
			ULS.SendTraceTag(18941335u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Re-commit {0} term set(s)", actionCount - num2);
			num2 = actionCount;
			foreach (Term termMembership2 in currentBatch.TermMemberships)
			{
				CreateTerm(termMembership2);
				ExecuteClientQueryInBatch(ref actionCount, reCommitBatchSize);
			}
			ULS.SendTraceTag(18941336u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Taxonomy migration: Re-commit {0} term(s)", actionCount - num2);
			num2 = actionCount;
			foreach (Term pinnedRootTerm in currentBatch.PinnedRootTerms)
			{
				CreatePinedRootTerm(pinnedRootTerm);
				ExecuteClientQueryInBatch(ref actionCount, reCommitBatchSize);
			}
			ULS.SendTraceTag(18941337u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Taxonomy migration: Re-commit {0} pinned root term(s)", actionCount - num2);
			num2 = actionCount;
			foreach (Tuple<Guid, Guid> deprecatedTerm in currentBatch.DeprecatedTerms)
			{
				SetDeprecatedTerm(deprecatedTerm);
				ExecuteClientQueryInBatch(ref actionCount, reCommitBatchSize);
			}
			ULS.SendTraceTag(18941338u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Taxonomy migration Re-commit {0} deprecated term(s)", actionCount - num2);
			num2 = actionCount;
			foreach (Tuple<Guid, Guid> sourceTermMembership in currentBatch.SourceTermMemberships)
			{
				ReassignSourceTerm(sourceTermMembership);
				ExecuteClientQueryInBatch(ref actionCount, reCommitBatchSize);
			}
			ULS.SendTraceTag(19694296u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Taxonomy migration Re-commit {0} source term membership(s)", actionCount - num2);
			num2 = actionCount;
			foreach (Term pinnedTerm in currentBatch.PinnedTerms)
			{
				SetPinnedTermLocalProperties(pinnedTerm);
				ExecuteClientQueryInBatch(ref actionCount, reCommitBatchSize);
			}
			ULS.SendTraceTag(18994373u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Taxonomy migration: Re-commit {0} pinned term(s)", actionCount - num2);
			((ClientRuntimeContext)clientContext).ExecuteQuery();
			ULS.SendTraceTag(18941339u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Taxonomy migration: Re-Commit current batch in Migration successful");
			csomRequestCount = 0;
			batchSize = num;
		}
	}

	private static bool IsServiceTimeOutException(ServerException exception)
	{
		return exception.ServerErrorTypeName.Equals("System.TimeoutException");
	}

	private static bool IsClientQueryException(ServerException exception)
	{
		return exception.ServerErrorTypeName.Equals("Microsoft.SharePoint.Client.InvalidClientQueryException");
	}

	private void ExecuteClientQueryInBatch(ref int actionCount, int currentBatchSize)
	{
		if (checked(++actionCount) % currentBatchSize == 0)
		{
			((ClientRuntimeContext)clientContext).ExecuteQuery();
		}
	}

	internal void ExecuteClientQueryWithRetry()
	{
		int num = 0;
		int num2 = 60000;
		int num3 = batchSize;
		ServerException ex = null;
		ULS.SendTraceTag(18941340u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Taxonomy migration: executing the client query with {0} actions", csomRequestCount);
		while (true)
		{
			try
			{
				if (num == 0)
				{
					((ClientRuntimeContext)clientContext).ExecuteQuery();
				}
				else if (ex != null && IsClientQueryException(ex))
				{
					num3 /= 2;
					ULS.SendTraceTag(18941341u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy migration: client message is too large, decrease the current batch size to {0}", num3);
					ReCommitBatchRequest(num3);
				}
				else if (!IsCurrentBatchSuccess())
				{
					ReCommitBatchRequest();
				}
				if (currentBatch != null)
				{
					currentBatch.CleanUp();
					ULS.SendTraceTag(18941342u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Taxonomy migration: cleaned up current batch");
				}
				ULS.SendTraceTag(18941343u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Taxonomy migration: Execute the client query successful");
				break;
			}
			catch (Exception ex2)
			{
				TaxonomyUserEngagement.WriteException("SharePointHybridTaxonomy_MigrationException", ex2);
				num = checked(num + 1);
				WebException ex3 = ex2 as WebException;
				ServerException ex4 = (ServerException)(object)((ex2 is ServerException) ? ex2 : null);
				if (ex3 != null)
				{
					ex = null;
					HttpWebResponse httpWebResponse = ex3.Response as HttpWebResponse;
					string text = "<null>";
					if (httpWebResponse != null)
					{
						text = httpWebResponse.StatusCode.ToString();
					}
					ULS.SendTraceTag(18941344u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy migration: commit request failed: {0}. Status code: {1}. Sleeping for {2} milliseconds before retrying. Retrying count: {3}", ex3, text, num2, num);
				}
				else
				{
					if (ex4 == null)
					{
						ULS.SendExceptionTag(18941347u, ULSCat.msoulscat_OSRV_Taxonomy, ex2, "Taxonomy migration: unexpected exception while executing client query, (retry times: {0}):", num);
						throw;
					}
					ULS.SendTraceTag(18941345u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy migration: commit request failed: {0} as server returns error. Sleeping for {1} milliseconds before retrying. Retrying count: {2}. ServerCorrelationId: {3}, ServerErrorTypeName: {4}", ex2, num2, num, ex4.ServerErrorTraceCorrelationId, ex4.ServerErrorTypeName);
					ex = ex4;
					if (IsServiceTimeOutException(ex))
					{
						if (batchSize / 2 >= 16)
						{
							batchSize /= 2;
						}
						ULS.SendTraceTag(18941346u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Taxonomy migration: encountered service time out exception, current batch size: {0}", batchSize);
					}
				}
				if (num == 5)
				{
					throw;
				}
				Thread.Sleep(num2);
				num2 = checked(num2 * 2);
			}
		}
	}

	public RemoteService(TermStore termStore, bool fetchSpecialGroupIds = true)
		: this(termStore, fetchSpecialGroupIds, treatSiteCollectionGroupAsSpecial: true)
	{
	}

	public RemoteService(TermStore termStore, bool fetchSpecialGroupIds, bool treatSiteCollectionGroupAsSpecial)
	{
		ref ClientContext reference = ref clientContext;
		ClientRuntimeContext context = ((ClientObject)termStore).Context;
		reference = (ClientContext)(object)((context is ClientContext) ? context : null);
		this.termStore = termStore;
		specialGroupIds = null;
		if (fetchSpecialGroupIds)
		{
			FetchSpecialGroupIds(treatSiteCollectionGroupAsSpecial);
		}
	}

	internal RemoteDataPack FetchTaxonomyItems(IFetchItemsAlgorithm fetchItemsAlgorithm, bool fullProperties, DateTime lastReplicationTime, HashSet<Guid> targetGroupIds)
	{
		CommonUtilities.ConfirmNotNull(specialGroupIds, "SpecialGroupIds");
		fetchItemsAlgorithm.SpecialGroupIds = specialGroupIds;
		fetchItemsAlgorithm.SpecialTermSetIds = specialTermSetIds;
		fetchItemsAlgorithm.RemoteTermStore = termStore;
		fetchItemsAlgorithm.TargetGroupIds = targetGroupIds;
		return fetchItemsAlgorithm.FetchTaxonomyItems(lastReplicationTime, fullProperties);
	}

	internal static IFetchItemsAlgorithm GetFetchItemsAlgorithm(bool isIncremental, int batchSize)
	{
		if (isIncremental)
		{
			return new FetchIncrementalItemsAlgorithm(batchSize);
		}
		return new FetchFullItemsAlgorithm(batchSize);
	}

	public bool IsSpecialGroup(Guid groupId)
	{
		CommonUtilities.ConfirmNotNull(specialGroupIds, "SpecialGroupIds");
		return specialGroupIds.Contains(groupId);
	}

	public bool IsSpecialTermSet(Guid termSetId)
	{
		return specialTermSetIds.Contains(termSetId);
	}

	public HashSet<Guid> GetAllGroupIds()
	{
		return new HashSet<Guid>(((IQueryable<TermGroup>)termStore.Groups).Where((Expression<Func<TermGroup, bool>>)((TermGroup g) => !IsSpecialGroup(((TaxonomyItem)g).Id))).Select((Expression<Func<TermGroup, Guid>>)((TermGroup g) => ((TaxonomyItem)g).Id)));
	}

	public HashSet<Guid> GetTargetGroupIds(HashSet<string> targetGroupNames)
	{
		CommonUtilities.ConfirmNotNull(targetGroupNames, "TargetGroupNames");
		return new HashSet<Guid>(((IQueryable<TermGroup>)termStore.Groups).Where((Expression<Func<TermGroup, bool>>)((TermGroup g) => targetGroupNames.Contains(((TaxonomyItem)g).Name, StringComparer.OrdinalIgnoreCase))).Select((Expression<Func<TermGroup, Guid>>)((TermGroup g) => ((TaxonomyItem)g).Id)));
	}

	public HashSet<string> GetTargetGroupNames(HashSet<Guid> targetGroupIds)
	{
		CommonUtilities.ConfirmNotNull(targetGroupIds, "TargetGroupIds");
		return new HashSet<string>(((IQueryable<TermGroup>)termStore.Groups).Where((Expression<Func<TermGroup, bool>>)((TermGroup g) => targetGroupIds.Contains(((TaxonomyItem)g).Id))).Select((Expression<Func<TermGroup, string>>)((TermGroup g) => ((TaxonomyItem)g).Name)));
	}

	public IDictionary<string, string> GetTargetContentTypeIds(HashSet<string> targetContentTypeNames)
	{
		return GetContentTypeIdentities(targetContentTypeNames, nameToId: true);
	}

	public IDictionary<string, string> GetTargetContentTypeNames(HashSet<string> targetContentTypeIds)
	{
		return GetContentTypeIdentities(targetContentTypeIds, nameToId: false);
	}

	private void FetchSpecialGroupIds(bool treatSiteCollectionGroupAsSpecial = true)
	{
		specialGroupIds = new HashSet<Guid>();
		specialGroupIds.Add(SearchDictionaryGroupGuid);
		foreach (TermGroup item in (ClientObjectCollection<TermGroup>)(object)termStore.Groups)
		{
			if (item.IsSystemGroup || (item.IsSiteCollectionGroup && treatSiteCollectionGroupAsSpecial))
			{
				specialGroupIds.Add(((TaxonomyItem)item).Id);
			}
		}
		foreach (Guid specialTermSetId in specialTermSetIds)
		{
			TermSet termSet = termStore.GetTermSet(specialTermSetId);
			((ClientRuntimeContext)clientContext).Load<TermSet>(termSet, new Expression<Func<TermSet, object>>[1]
			{
				(TermSet ts) => ((TaxonomyItem)ts.Group).Id
			});
			((ClientRuntimeContext)clientContext).ExecuteQuery();
			if (((ClientObject)termSet).ServerObjectIsNull == false)
			{
				specialGroupIds.Add(((TaxonomyItem)termSet.Group).Id);
			}
		}
	}

	private IDictionary<string, string> GetContentTypeIdentities(HashSet<string> originalContentTypeIdentities, bool nameToId)
	{
		CommonUtilities.ConfirmNotNull(originalContentTypeIdentities, "originalContentTypeIdentities");
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> contentTypeIdentitiesMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		CommonUtilities.RunCsomQueryWithRetries(delegate
		{
			ContentTypeCollection contentTypes = clientContext.Web.ContentTypes;
			((ClientRuntimeContext)clientContext).Load<ContentTypeCollection>(contentTypes, new Expression<Func<ContentTypeCollection, object>>[1]
			{
				(ContentTypeCollection cts) => ClientObjectQueryableExtension.Include<ContentType>((IQueryable<ContentType>)cts, new Expression<Func<ContentType, object>>[2]
				{
					(ContentType ct) => ct.StringId,
					(ContentType ct) => ct.Name
				})
			});
			((ClientRuntimeContext)clientContext).ExecuteQuery();
			foreach (ContentType item in (ClientObjectCollection<ContentType>)(object)contentTypes)
			{
				if (nameToId)
				{
					contentTypeIdentitiesMap[item.Name] = item.StringId;
				}
				else
				{
					contentTypeIdentitiesMap[item.StringId] = item.Name;
				}
			}
		}, 3);
		foreach (string originalContentTypeIdentity in originalContentTypeIdentities)
		{
			contentTypeIdentitiesMap.TryGetValue(originalContentTypeIdentity, out var value);
			dictionary[originalContentTypeIdentity] = value;
		}
		return dictionary;
	}
}
