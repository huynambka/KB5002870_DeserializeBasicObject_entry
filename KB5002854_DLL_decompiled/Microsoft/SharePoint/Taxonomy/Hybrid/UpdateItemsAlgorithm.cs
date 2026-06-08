using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal abstract class UpdateItemsAlgorithm : IUpdateItemsAlgorithm
{
	private const int BatchSize = 256;

	private const bool CommitNow = true;

	private const bool CommitIfNecessary = false;

	private const bool SmallBatchSize = true;

	protected List<TermGroup> remoteGroupCollection;

	protected List<TermSet> remoteTermSetCollection;

	protected List<Term> remoteTermCollection;

	private Hashtable remoteTermDescriptions;

	private List<Guid> remoteDeletedGroupIds;

	private List<Guid> remoteDeletedTermSetIds;

	private List<Tuple<Guid, Guid>> remoteDeletedTermIds;

	private Dictionary<string, string> userNameMapperResult;

	private UserPrincipalNameMapper userNameMapper;

	protected TermStore termStore;

	private Hashtable groupCache;

	private Hashtable termSetCache;

	private Hashtable termCache;

	private Hashtable deprecatedTerms;

	private bool fullProperties;

	private bool firstUpdate;

	protected HashSet<Guid> targetGroupIds;

	private int currentBatch;

	private HybridTaxonomyStatus updateStatus;

	public TermStore TermStore
	{
		set
		{
			termStore = value;
		}
	}

	public HashSet<Guid> TargetGroupIds
	{
		set
		{
			targetGroupIds = value;
		}
	}

	internal UpdateItemsAlgorithm()
	{
		groupCache = new Hashtable();
		termSetCache = new Hashtable();
		termCache = new Hashtable();
		deprecatedTerms = new Hashtable();
		userNameMapperResult = null;
		userNameMapper = null;
		updateStatus = HybridTaxonomyStatus.Successful;
	}

	public virtual HybridTaxonomyStatus UpdateTaxonomyItems(RemoteDataPack remoteDataPack, UserPrincipalNameMapper userPrincipalNameMapper, bool isFullProperties, bool isFirstUpdate)
	{
		userNameMapper = userPrincipalNameMapper;
		CommonUtilities.ConfirmNotNull(termStore, "LocalTermStore");
		CommonUtilities.ConfirmNotNull(targetGroupIds, "TargetGroupIds");
		CommonUtilities.ConfirmNotNull(userNameMapper, "UserNameMapper");
		ParseRemoteDataPack(remoteDataPack);
		fullProperties = isFullProperties;
		firstUpdate = isFirstUpdate;
		DeleteItems();
		WriteItems();
		termStore.FlushCache();
		return updateStatus;
	}

	private void ParseRemoteDataPack(RemoteDataPack remoteDataPack)
	{
		remoteGroupCollection = remoteDataPack.GroupCollection;
		remoteTermSetCollection = remoteDataPack.TermSetCollection;
		remoteTermCollection = remoteDataPack.TermCollection;
		remoteTermDescriptions = remoteDataPack.TermDescriptions;
		remoteDeletedGroupIds = remoteDataPack.DeletedGroupIds;
		remoteDeletedTermSetIds = remoteDataPack.DeletedTermSetIds;
		remoteDeletedTermIds = remoteDataPack.DeletedTermIds;
		CommonUtilities.ConfirmNotNull(remoteGroupCollection, "RemoteGroupCollection");
		CommonUtilities.ConfirmNotNull(remoteTermSetCollection, "RemoteTermSetCollection");
		CommonUtilities.ConfirmNotNull(remoteTermCollection, "RemoteTermCollection");
		CommonUtilities.ConfirmNotNull(remoteTermDescriptions, "RemoteTermDescriptions");
		CommonUtilities.ConfirmNotNull(remoteDeletedGroupIds, "RemoteDeletedGroupIds");
		CommonUtilities.ConfirmNotNull(remoteDeletedTermSetIds, "RemoteDeletedTermSetIds");
		CommonUtilities.ConfirmNotNull(remoteDeletedTermIds, "RemoteDeletedTermIds");
		ULS.SendTraceTag(18932819u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Parsing remote data pack. Total deleted groups: {0}, total deleted term sets: {1}, total deleted terms: {2}", remoteDataPack.DeletedGroupIds.Count, remoteDataPack.DeletedTermSetIds.Count, remoteDataPack.DeletedTermIds.Count);
		ULS.SendTraceTag(18932820u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Parsing remote data pack. Total modified groups: {0}, total modified term sets: {1}, total modified terms: {2}", remoteDataPack.GroupCollection.Count, remoteDataPack.TermSetCollection.Count, remoteDataPack.TermCollection.Count);
	}

	private void WriteItems()
	{
		GetUserNameMapperResult();
		WriteGroups();
		WriteTermSets();
		WriteTerms();
	}

	private void WriteGroups()
	{
		ULS.SendTraceTag(18932821u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to write groups to local termstore");
		BuildGroupSkeleton();
		UpdateGroupProperties();
		ULS.SendTraceTag(18932822u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished writing groups to local termstore");
	}

	private void WriteTermSets()
	{
		ULS.SendTraceTag(18932823u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to write termsets to local termstore");
		BuildTermSetSkeleton();
		UpdateTermSetProperties();
		ULS.SendTraceTag(18932824u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished writing termsets to local termstore");
	}

	private void WriteTerms()
	{
		ULS.SendTraceTag(18932825u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to write terms to local termstore");
		Hashtable mergedTermTable = new Hashtable();
		Queue<Term> remoteTermQueue = new Queue<Term>(remoteTermCollection);
		BuildTermSkeleton(remoteTermQueue);
		UpdateTermProperties(mergedTermTable);
		RecoverMergedTermRelationship(mergedTermTable);
		RecoverDeprecatedTerms();
		ULS.SendTraceTag(18932826u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished writing terms to local termstore");
	}

	private void DeleteItems()
	{
		ULS.SendTraceTag(18932827u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to delete items in local termstore.");
		foreach (Guid remoteDeletedGroupId in remoteDeletedGroupIds)
		{
			DeleteGroup(remoteDeletedGroupId);
		}
		foreach (Guid remoteDeletedTermSetId in remoteDeletedTermSetIds)
		{
			DeleteTermSet(remoteDeletedTermSetId);
		}
		foreach (Tuple<Guid, Guid> remoteDeletedTermId in remoteDeletedTermIds)
		{
			DeleteTerm(remoteDeletedTermId.Item1, remoteDeletedTermId.Item2);
		}
		ULS.SendTraceTag(18932828u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished deleting items in local termstore.");
	}

	private void BuildGroupSkeleton()
	{
		foreach (TermGroup item in remoteGroupCollection)
		{
			if (IsTargetGroup(((TaxonomyItem)item).Id))
			{
				ULS.SendTraceTag(18932829u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Writing group. Group name is {0}, guid is {1}.", ((TaxonomyItem)item).Name, ((TaxonomyItem)item).Id.ToString());
				Group obj = termStore.GetGroup(((TaxonomyItem)item).Id);
				string name = ConcatItemNameAndItemId((TaxonomyItem)(object)item);
				if (obj == null)
				{
					obj = termStore.CreateGroup(name, ((TaxonomyItem)item).Id);
				}
				else
				{
					obj.Name = name;
				}
				if (fullProperties)
				{
					MakeLocalWriteable(obj, item);
				}
				else
				{
					MakeLocalReadOnly(obj);
				}
				groupCache.Add(obj.Id, obj);
			}
		}
		CommitAll(commitNow: true);
	}

	private void UpdateGroupProperties()
	{
		foreach (TermGroup item in remoteGroupCollection)
		{
			if (groupCache.ContainsKey(((TaxonomyItem)item).Id))
			{
				ULS.SendTraceTag(18932830u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updating group properties. Group name is {0}, guid is {1}.", ((TaxonomyItem)item).Name, ((TaxonomyItem)item).Id);
				Group obj = groupCache[((TaxonomyItem)item).Id] as Group;
				if (obj.Name != ((TaxonomyItem)item).Name)
				{
					obj.Name = ((TaxonomyItem)item).Name;
				}
				if (obj.Description != item.Description)
				{
					obj.Description = item.Description;
				}
			}
		}
		CommitAll(commitNow: true);
	}

	private void MakeLocalReadOnly(Group group)
	{
		CommonUtilities.ConfirmNotNull(termStore, "TermStore");
		ReadOnlyCollection<string> groupManagerPrincipalNames = group.GroupManagerPrincipalNames;
		ReadOnlyCollection<string> contributorPrincipalNames = group.ContributorPrincipalNames;
		foreach (string item in groupManagerPrincipalNames)
		{
			group.DeleteGroupManager(item);
		}
		foreach (string item2 in contributorPrincipalNames)
		{
			group.DeleteContributor(item2);
		}
	}

	private void MakeLocalWriteable(Group group, TermGroup remoteGroup)
	{
		foreach (string groupManagerPrincipalName in remoteGroup.GroupManagerPrincipalNames)
		{
			string resolvedName = ResolveUserName(groupManagerPrincipalName);
			if (!string.IsNullOrEmpty(resolvedName))
			{
				RunCodeIgnoreIncorrectPrincipal(delegate
				{
					group.AddGroupManager(resolvedName);
				});
			}
		}
		foreach (string contributorPrincipalName in remoteGroup.ContributorPrincipalNames)
		{
			string resolvedName2 = ResolveUserName(contributorPrincipalName);
			if (!string.IsNullOrEmpty(resolvedName2))
			{
				RunCodeIgnoreIncorrectPrincipal(delegate
				{
					group.AddContributor(resolvedName2);
				});
			}
		}
	}

	private void BuildTermSetSkeleton()
	{
		foreach (TermSet item in remoteTermSetCollection)
		{
			TermSet termSet = termStore.GetTermSet(((TaxonomyItem)item).Id);
			if (!IsTargetGroup(((TaxonomyItem)item.Group).Id))
			{
				if (termSet != null && IsTargetGroup(termSet.Group.Id))
				{
					termSet.Delete();
				}
				continue;
			}
			ULS.SendTraceTag(18932831u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Writing termset. TermSet name is {0}, guid is {1}.", ((TaxonomyItem)item).Name, ((TaxonomyItem)item).Id.ToString());
			string name = ConcatItemNameAndItemId((TaxonomyItem)(object)item);
			if (termSet == null)
			{
				Group obj = termStore.GetGroup(((TaxonomyItem)item.Group).Id);
				if (obj == null)
				{
					ULS.SendTraceTag(18932832u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Could not find parent group when creating termset. Group guid is {0}. Termset name is {1}, guid is {2}.", ((TaxonomyItem)item.Group).Id.ToString(), ((TaxonomyItem)item).Name, ((TaxonomyItem)item).Id.ToString());
					updateStatus |= HybridTaxonomyStatus.ItemOperationFailure;
					continue;
				}
				termSet = obj.CreateTermSet(name, ((TaxonomyItem)item).Id);
			}
			else if (termSet.Group.Id != ((TaxonomyItem)item.Group).Id)
			{
				Group obj2 = termStore.GetGroup(((TaxonomyItem)item.Group).Id);
				if (obj2 == null)
				{
					ULS.SendTraceTag(18932833u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Could not find parent group when moving termset. Group guid is {0}. Termset name is {1}, guid is {2}.", ((TaxonomyItem)item.Group).Id.ToString(), ((TaxonomyItem)item).Name, ((TaxonomyItem)item).Id.ToString());
					updateStatus |= HybridTaxonomyStatus.ItemOperationFailure;
					continue;
				}
				RenameTermSetName(item, termSet, force: true, newNameIsId: true);
				termSet.Move(obj2);
			}
			else
			{
				RenameTermSetName(item, termSet, force: false, newNameIsId: true);
			}
			termSetCache.Add(((TaxonomyItem)item).Id, termSet);
			CommitAll(commitNow: false);
		}
		CommitAll(commitNow: true);
	}

	private void RenameTermSetName(TermSet remoteTermSet, TermSet localTermSet, bool force, bool newNameIsId)
	{
		CommonUtilities.ConfirmNotNull(termStore, "TermStore");
		string value = ConcatItemNameAndItemId((TaxonomyItem)(object)remoteTermSet);
		foreach (KeyValuePair<string, string> name in remoteTermSet.Names)
		{
			int num = int.Parse(name.Key, CultureInfo.InvariantCulture);
			if (termStore.Languages.Contains(num) && (!localTermSet.Names.TryGetValue(num, out var value2) || value2 != name.Value || force))
			{
				if (newNameIsId)
				{
					localTermSet.SetName(value, num);
				}
				else
				{
					localTermSet.SetName(name.Value, num);
				}
			}
		}
	}

	private void UpdateTermSetProperties()
	{
		foreach (TermSet item in remoteTermSetCollection)
		{
			if (!termSetCache.ContainsKey(((TaxonomyItem)item).Id))
			{
				continue;
			}
			ULS.SendTraceTag(18932834u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updating termset properties. TermSet name is {0}, guid is {1}.", ((TaxonomyItem)item).Name, ((TaxonomyItem)item).Id.ToString());
			TermSet termSet = termSetCache[((TaxonomyItem)item).Id] as TermSet;
			RenameTermSetName(item, termSet, force: false, newNameIsId: false);
			if (termSet.Description != item.Description)
			{
				termSet.Description = item.Description;
			}
			if (termSet.IsAvailableForTagging != ((TermSetItem)item).IsAvailableForTagging)
			{
				termSet.IsAvailableForTagging = ((TermSetItem)item).IsAvailableForTagging;
			}
			if (termSet.CustomSortOrder != ((TermSetItem)item).CustomSortOrder)
			{
				termSet.CustomSortOrder = ((TermSetItem)item).CustomSortOrder;
			}
			SetCustomProperties((TermSetItem)(object)item, termSet);
			string text = TrimClaim(termSet.Owner);
			string mappedUser = ResolveUserName(((TermSetItem)item).Owner);
			if (text != mappedUser)
			{
				RunCodeIgnoreIncorrectPrincipal(delegate
				{
					termSet.Owner = mappedUser;
				});
			}
			termSet.Contact = item.Contact;
			foreach (string stakeholder in termSet.Stakeholders)
			{
				bool flag = false;
				text = TrimClaim(stakeholder);
				foreach (string stakeholder2 in item.Stakeholders)
				{
					mappedUser = ResolveUserName(stakeholder2);
					if (mappedUser == text)
					{
						flag = true;
						break;
					}
				}
				if (!flag && !string.IsNullOrEmpty(stakeholder))
				{
					termSet.DeleteStakeholder(stakeholder);
				}
			}
			foreach (string stakeholder3 in item.Stakeholders)
			{
				bool flag2 = false;
				mappedUser = ResolveUserName(stakeholder3);
				foreach (string stakeholder4 in termSet.Stakeholders)
				{
					text = TrimClaim(stakeholder4);
					if (text == mappedUser)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2 && !string.IsNullOrEmpty(mappedUser))
				{
					RunCodeIgnoreIncorrectPrincipal(delegate
					{
						termSet.AddStakeholder(mappedUser);
					});
				}
			}
			bool flag3 = fullProperties && item.IsOpenForTermCreation;
			if (termSet.IsOpenForTermCreation != flag3)
			{
				termSet.IsOpenForTermCreation = flag3;
			}
			CommitAll(commitNow: false);
		}
		CommitAll(commitNow: true);
	}

	private void BuildTermSkeleton(Queue<Term> remoteTermQueue)
	{
		int count = remoteTermQueue.Count;
		Dictionary<Tuple<Guid, Guid>, int> enqueueCount = new Dictionary<Tuple<Guid, Guid>, int>();
		List<Term> remotePinnedTerms = new List<Term>();
		while (remoteTermQueue.Count != 0)
		{
			Term val = remoteTermQueue.Dequeue();
			if (!IsTargetGroup(((TaxonomyItem)val.TermSet.Group).Id))
			{
				continue;
			}
			Tuple<Guid, Guid> uniqueId = new Tuple<Guid, Guid>(((TaxonomyItem)val.TermSet).Id, ((TaxonomyItem)val).Id);
			bool flag = false;
			if (!TryWriteTerm(val, remotePinnedTerms) && !(flag = IsBadTerm(enqueueCount, count, uniqueId)))
			{
				remoteTermQueue.Enqueue(val);
				continue;
			}
			if (flag)
			{
				updateStatus |= HybridTaxonomyStatus.ItemOperationFailure;
			}
			CommitAll(commitNow: false);
		}
		CommitAll(commitNow: true);
		HandlePinnedTerms(remotePinnedTerms);
	}

	private void UpdateTermProperties(Hashtable mergedTermTable)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (Term item in remoteTermCollection)
		{
			Term term = null;
			Tuple<Guid, Guid> key = new Tuple<Guid, Guid>(((TaxonomyItem)item.TermSet).Id, ((TaxonomyItem)item).Id);
			if (!IsTargetGroup(((TaxonomyItem)item.TermSet.Group).Id))
			{
				continue;
			}
			if (termCache.ContainsKey(key))
			{
				term = termCache[key] as Term;
			}
			else if (item.IsPinned)
			{
				term = termStore.GetTerm(((TaxonomyItem)item.TermSet).Id, ((TaxonomyItem)item).Id);
			}
			if (term != null)
			{
				ULS.SendTraceTag(18932835u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updating term properties. Term name is {0}. Term guid is {1}. TermSet guid is {2}.", ((TaxonomyItem)item).Name, ((TaxonomyItem)item).Id.ToString(), ((TaxonomyItem)item.TermSet).Id.ToString());
				if (hashSet.Contains(((TaxonomyItem)item).Id) || term.IsPinned)
				{
					SetTermLocalizedProperties(item, term);
				}
				else
				{
					SetTermProperties(item, term, remoteTermDescriptions[((TaxonomyItem)item).Id] as Dictionary<int, ClientResult<string>>, mergedTermTable);
					hashSet.Add(((TaxonomyItem)item).Id);
				}
				CommitAll(commitNow: false, smallBatchSize: true);
			}
		}
		CommitAll(commitNow: true);
	}

	private void SetTermLocalizedProperties(Term remoteTerm, Term localTerm)
	{
		SetLocalCustomProperties(remoteTerm, localTerm);
		if (((TermSetItem)remoteTerm).CustomSortOrder != localTerm.CustomSortOrder)
		{
			localTerm.CustomSortOrder = ((TermSetItem)remoteTerm).CustomSortOrder;
		}
		if (localTerm.IsAvailableForTagging != ((TermSetItem)remoteTerm).IsAvailableForTagging)
		{
			localTerm.IsAvailableForTagging = ((TermSetItem)remoteTerm).IsAvailableForTagging;
		}
	}

	private static bool IsBadTerm(Dictionary<Tuple<Guid, Guid>, int> enqueueCount, int maxEnqueue, Tuple<Guid, Guid> uniqueId)
	{
		checked
		{
			if (enqueueCount.ContainsKey(uniqueId))
			{
				enqueueCount[uniqueId]++;
			}
			else
			{
				enqueueCount.Add(uniqueId, 1);
			}
			if (enqueueCount[uniqueId] >= maxEnqueue)
			{
				ULS.SendTraceTag(18932864u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Detected infinite loop when writing terms to local termstore. Term guid is {0}. TermSet guid is {1}.", uniqueId.Item2.ToString(), uniqueId.Item1.ToString());
				return true;
			}
			return false;
		}
	}

	private void HandlePinnedTerms(List<Term> remotePinnedTerms)
	{
		ULS.SendTraceTag(18932865u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to write pinned terms.");
		foreach (Term remotePinnedTerm in remotePinnedTerms)
		{
			ULS.SendTraceTag(18932866u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Writing pinned term: {0}, {1}.", ((TaxonomyItem)remotePinnedTerm).Name, ((TaxonomyItem)remotePinnedTerm).Id.ToString());
			Term term = termStore.GetTerm(((TaxonomyItem)remotePinnedTerm.PinSourceTermSet).Id, ((TaxonomyItem)remotePinnedTerm).Id);
			if (term == null)
			{
				ULS.SendTraceTag(18932867u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Could not find pin source term for term: {0}, {1}.", ((TaxonomyItem)remotePinnedTerm).Name, ((TaxonomyItem)remotePinnedTerm).Id.ToString());
				updateStatus |= HybridTaxonomyStatus.ItemOperationFailure;
				continue;
			}
			TermSetItem parent = GetParent(remotePinnedTerm);
			if (parent == null)
			{
				ULS.SendTraceTag(18932868u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Could not find parent TermSetItem for {0} when trying to pin this term.", ((TaxonomyItem)remotePinnedTerm).Id.ToString());
				updateStatus |= HybridTaxonomyStatus.ItemOperationFailure;
			}
			else
			{
				EnableAllTerm(term);
				parent.ReuseTermWithPinning(term);
				CommitAll(commitNow: false);
			}
		}
		CommitAll(commitNow: true);
		ULS.SendTraceTag(18932869u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finish writing pinned terms.");
	}

	private void RecoverMergedTermRelationship(Hashtable mergedTermTable)
	{
		ULS.SendTraceTag(18932870u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to recover merged term relationship.");
		foreach (Tuple<Term, IEnumerable<Guid>> value in mergedTermTable.Values)
		{
			Term term = value.Item1;
			if (term.SourceTerm.TermSet.Id == termStore.OrphanedTermsTermSet.Id)
			{
				term.SourceTerm.ReassignSourceTerm(term);
				ULS.SendTraceTag(18932871u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "The merged target term is in OrphanedTerms termset. Reassign source term. Term guid: {0}. TermSet guid: {1}.", term.Id.ToString(), term.TermSet.Id.ToString());
			}
			else
			{
				term = term.SourceTerm;
			}
			TermSetItem termSetItem = ((term.Parent == null) ? ((TermSetItem)term.TermSet) : ((TermSetItem)term.Parent));
			string text = Guid.NewGuid().ToString();
			foreach (Guid item in value.Item2)
			{
				if (term.MergedTermIds.Contains(item))
				{
					continue;
				}
				if (!SPKillSwitch.IsActivated(new Guid("1B94ADF9-1D50-4962-8CAC-28F027F6FF9A"), "8/23/2017", "SOX_MultiGeoTaxonomyDeleteOrphanedTermKillSwitch"))
				{
					Term term2 = termStore.OrphanedTermsTermSet.GetTerm(item);
					if (term2 != null && !term2.IsReused)
					{
						term2.Delete();
						CommitAll(commitNow: true);
						ULS.SendTraceTag(24417883u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deleted orphaned term. Id: {0}, deleted: {1}", term2.Id);
					}
				}
				Term term3 = termSetItem.CreateTerm(text, termStore.WorkingLanguage, item);
				term3.Merge(term);
			}
			foreach (Label allLabel in term.GetAllLabels(termStore.WorkingLanguage))
			{
				if (string.Equals(allLabel.Value, text))
				{
					allLabel.Delete();
					break;
				}
			}
			CommitAll(commitNow: true);
		}
		ULS.SendTraceTag(18932872u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished recovering merged term relationship.");
	}

	private bool TryWriteTerm(Term remoteTerm, List<Term> remotePinnedTerms)
	{
		ULS.SendTraceTag(18932873u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Try to write term to local termstore. Term name is {0}, guid is {1}. TermSet guid is {2}.", ((TaxonomyItem)remoteTerm).Name, ((TaxonomyItem)remoteTerm).Id.ToString(), ((TaxonomyItem)remoteTerm.TermSet).Id.ToString());
		TermSet termSet = null;
		if (remoteTerm.IsPinned)
		{
			bool? serverObjectIsNull = ((ClientObject)remoteTerm.PinSourceTermSet).ServerObjectIsNull;
			if (serverObjectIsNull != true && serverObjectIsNull.HasValue && (termSet = termStore.GetTermSet(((TaxonomyItem)remoteTerm.PinSourceTermSet).Id)) != null && targetGroupIds.Contains(termSet.Group.Id))
			{
				if (remoteTerm.IsPinnedRoot)
				{
					remotePinnedTerms.Add(remoteTerm);
				}
				DeleteTerm(((TaxonomyItem)remoteTerm.TermSet).Id, ((TaxonomyItem)remoteTerm).Id);
				ULS.SendTraceTag(18932874u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Return true. The term is pinned. Term guid is {0}. TermSet guid is {1}.", ((TaxonomyItem)remoteTerm).Id.ToString(), ((TaxonomyItem)remoteTerm.TermSet).Id.ToString());
				return true;
			}
		}
		Term term = termStore.GetTerm(((TaxonomyItem)remoteTerm.TermSet).Id, ((TaxonomyItem)remoteTerm).Id);
		if (term != null && term.IsPinned)
		{
			if (!DeleteTerm(term.TermSet.Id, term.Id))
			{
				ULS.SendTraceTag(18932875u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Return false. Can't delete the term since it isn't pin root. Term guid is {0}. TermSet guid is {1}.", ((TaxonomyItem)remoteTerm).Id.ToString(), ((TaxonomyItem)remoteTerm.TermSet).Id.ToString());
				return false;
			}
			term = null;
		}
		if (term == null)
		{
			TermSetItem parent = GetParent(remoteTerm);
			if (parent == null)
			{
				ULS.SendTraceTag(18932876u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Return false. Can not find term parent when trying to create or resue term. Term guid is {0}. TermSet guid is {1}.", ((TaxonomyItem)remoteTerm).Id.ToString(), ((TaxonomyItem)remoteTerm.TermSet).Id.ToString());
				return false;
			}
			term = CreateOrReuseTerm(remoteTerm, parent);
		}
		else if (!ParentIsSame(remoteTerm, term))
		{
			TermSetItem parent2 = GetParent(remoteTerm);
			if (parent2 == null)
			{
				ULS.SendTraceTag(18932877u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Return false. Can not find term parent when trying to move term. Term guid is {0}. TermSet guid is {1}.", ((TaxonomyItem)remoteTerm).Id.ToString(), ((TaxonomyItem)remoteTerm.TermSet).Id.ToString());
				return false;
			}
			RenameDefaultTermLabel(remoteTerm, term);
			MoveTerm(term, parent2);
		}
		else if (!DefaultLabelIsSame(remoteTerm, term))
		{
			RenameDefaultTermLabel(remoteTerm, term);
		}
		if (remoteTerm.IsSourceTerm && !term.IsSourceTerm)
		{
			term.SourceTerm.ReassignSourceTerm(term);
		}
		EnableTerm(term);
		Tuple<Guid, Guid> key = new Tuple<Guid, Guid>(((TaxonomyItem)remoteTerm.TermSet).Id, term.Id);
		if (!termCache.ContainsKey(key))
		{
			termCache.Add(key, term);
		}
		ULS.SendTraceTag(18932878u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Return true. The term write successfully. Term guid is {0}. TermSet name is {1}. TermSet guid is {2}.", term.Id.ToString(), term.TermSet.Name, term.TermSet.Id.ToString());
		return true;
	}

	private bool DefaultLabelIsSame(Term remoteTerm, Term term)
	{
		foreach (Label item in (ClientObjectCollection<Label>)(object)remoteTerm.Labels)
		{
			if (termStore.Languages.Contains(item.Language) && item.IsDefaultForLanguage && !string.Equals(item.Value, term.GetDefaultLabel(item.Language)))
			{
				return false;
			}
		}
		return true;
	}

	private void RenameDefaultTermLabel(Term remoteTerm, Term term)
	{
		CommonUtilities.ConfirmNotNull(termStore, "TermStore");
		if (term.IsPinned)
		{
			term = term.SourceTerm;
		}
		string text = ConcatItemNameAndItemId((TaxonomyItem)(object)remoteTerm);
		foreach (Label label in term.Labels)
		{
			if (label.IsDefaultForLanguage && label.Value != text)
			{
				label.Value = text;
			}
		}
	}

	private void MoveTerm(Term term, TermSetItem parent)
	{
		CommonUtilities.ConfirmNotNull(termStore, "TermStore");
		if (parent is TermSet parentTermSet)
		{
			term.Move(parentTermSet);
		}
		else
		{
			term.Move(parent as Term);
		}
		ULS.SendTraceTag(18932879u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Moved term. Term guid is {0}. TermSet name is {1}. TermSet guid is {2}", term.Id.ToString(), term.TermSet.Name, term.TermSet.Id.ToString());
	}

	private bool ParentIsSame(Term remoteTerm, Term localTerm)
	{
		CommonUtilities.ConfirmNotNull(termStore, "TermStore");
		Guid empty = Guid.Empty;
		Guid empty2 = Guid.Empty;
		empty = (((ClientObject)remoteTerm.Parent).ServerObjectIsNull.Value ? ((TaxonomyItem)remoteTerm.TermSet).Id : ((TaxonomyItem)remoteTerm.Parent).Id);
		empty2 = ((localTerm.Parent == null) ? localTerm.TermSet.Id : localTerm.Parent.Id);
		if (!(empty == empty2))
		{
			return false;
		}
		return true;
	}

	private TermSetItem GetParent(Term remoteTerm)
	{
		if (((ClientObject)remoteTerm.Parent).ServerObjectIsNull == false)
		{
			return termStore.GetTerm(((TaxonomyItem)remoteTerm.TermSet).Id, ((TaxonomyItem)remoteTerm.Parent).Id);
		}
		return termStore.GetTermSet(((TaxonomyItem)remoteTerm.TermSet).Id);
	}

	private Term CreateOrReuseTerm(Term remoteTerm, TermSetItem localParent)
	{
		Term term = null;
		Term term2 = null;
		term2 = GetTermToReuse(((TaxonomyItem)remoteTerm).Id);
		if (term2 != null)
		{
			RenameDefaultTermLabel(remoteTerm, term2);
			term = localParent.ReuseTerm(term2, reuseBranch: false);
			ULS.SendTraceTag(18932880u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Reused term. Term guid is {0}. TermSet name is {1}, TermSet guid is {2}. Source TermSet guid is {3}.", term.Id.ToString(), term.TermSet.Name, term.TermSet.Id.ToString(), term2.TermSet.Id.ToString());
		}
		else
		{
			string name = ConcatItemNameAndItemId((TaxonomyItem)(object)remoteTerm);
			term = localParent.CreateTerm(name, termStore.WorkingLanguage, ((TaxonomyItem)remoteTerm).Id);
			ULS.SendTraceTag(18932881u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Created term. Term guid is {0}. TermSet name is {1}. TermSet guid is {2}.", term.Id.ToString(), term.TermSet.Name, term.TermSet.Id.ToString());
		}
		return term;
	}

	private Term GetTermToReuse(Guid termId)
	{
		Term term = null;
		term = termStore.GetTerm(termId);
		if (term != null && termStore.OrphanedTermsTermSet.Id == term.TermSet.Id)
		{
			if (term.ReusedTerms.Count != 0)
			{
				term = term.ReusedTerms[0];
			}
			else
			{
				term.Delete();
				termStore.CommitAll();
				term = null;
			}
		}
		if (term != null && term.IsDeprecated)
		{
			EnableTerm(term);
		}
		return term;
	}

	private void SetTermProperties(Term remoteTerm, Term localTerm, Dictionary<int, ClientResult<string>> remoteTermDescription, Hashtable mergedTermTable)
	{
		if (!mergedTermTable.ContainsKey(localTerm.Id) && remoteTerm.MergedTermIds.Count() != 0)
		{
			mergedTermTable.Add(localTerm.Id, new Tuple<Term, IEnumerable<Guid>>(localTerm, remoteTerm.MergedTermIds));
		}
		string text = TrimClaim(localTerm.Owner);
		string mappedUser = ResolveUserName(((TermSetItem)remoteTerm).Owner);
		if (text != mappedUser)
		{
			RunCodeIgnoreIncorrectPrincipal(delegate
			{
				localTerm.Owner = mappedUser;
			});
		}
		SetTermLocalizedProperties(remoteTerm, localTerm);
		SetCustomProperties((TermSetItem)(object)remoteTerm, localTerm);
		foreach (KeyValuePair<int, ClientResult<string>> item in remoteTermDescription)
		{
			if (item.Value.Value != localTerm.GetDescription(item.Key))
			{
				localTerm.SetDescription(item.Value.Value, item.Key);
			}
		}
		SetTermLabels(remoteTerm, localTerm);
		if (!remoteTerm.IsDeprecated)
		{
			deprecatedTerms.Remove(((TaxonomyItem)remoteTerm).Id);
		}
		else if (!deprecatedTerms.ContainsKey(((TaxonomyItem)remoteTerm).Id))
		{
			deprecatedTerms.Add(((TaxonomyItem)remoteTerm).Id, localTerm);
		}
		if (remoteTerm.IsSourceTerm != localTerm.IsSourceTerm)
		{
			ULS.SendTraceTag(18932882u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "The source term of local term: {0} is different from remote.", localTerm.Id.ToString());
		}
	}

	private void SetTermLabels(Term remoteTerm, Term localTerm)
	{
		foreach (Label label2 in localTerm.Labels)
		{
			if (label2.IsDefaultForLanguage)
			{
				continue;
			}
			Label val = null;
			foreach (Label item in (ClientObjectCollection<Label>)(object)remoteTerm.Labels)
			{
				if (item.Value == label2.Value && item.Language == label2.Language && !item.IsDefaultForLanguage)
				{
					val = item;
					break;
				}
			}
			if (val == null)
			{
				label2.Delete();
			}
		}
		foreach (Label item2 in (ClientObjectCollection<Label>)(object)remoteTerm.Labels)
		{
			if (!termStore.Languages.Contains(item2.Language))
			{
				continue;
			}
			Label label = null;
			foreach (Label label3 in localTerm.Labels)
			{
				if (item2.Language == label3.Language && (label3.Value == item2.Value || (item2.IsDefaultForLanguage && label3.IsDefaultForLanguage)))
				{
					label = label3;
					break;
				}
			}
			if (label == null)
			{
				localTerm.CreateLabel(item2.Value, item2.Language, item2.IsDefaultForLanguage);
			}
			else if (label.Value != item2.Value)
			{
				label.Value = item2.Value;
			}
		}
	}

	private void SetCustomProperties(TermSetItem remoteTermSetItem, TermSetItem localTermSetItem)
	{
		CommonUtilities.ConfirmNotNull(termStore, "TermStore");
		KeyValuePair<string, string>[] array = localTermSetItem.CustomProperties.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<string, string> keyValuePair = array[i];
			if (!remoteTermSetItem.CustomProperties.ContainsKey(keyValuePair.Key))
			{
				localTermSetItem.DeleteCustomProperty(keyValuePair.Key);
			}
		}
		KeyValuePair<string, string>[] array2 = remoteTermSetItem.CustomProperties.ToArray();
		for (int j = 0; j < array2.Length; j++)
		{
			KeyValuePair<string, string> keyValuePair2 = array2[j];
			if (!localTermSetItem.CustomProperties.TryGetValue(keyValuePair2.Key, out var value) || !string.Equals(keyValuePair2.Value, value))
			{
				localTermSetItem.SetCustomProperty(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
	}

	private void SetLocalCustomProperties(Term remoteTerm, Term localTerm)
	{
		CommonUtilities.ConfirmNotNull(termStore, "TermStore");
		CommonUtilities.ConfirmNotNull(localTerm, "LocalTerm");
		CommonUtilities.ConfirmNotNull(remoteTerm, "RemoteTerm");
		KeyValuePair<string, string>[] array = localTerm.LocalCustomProperties.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<string, string> keyValuePair = array[i];
			if (!remoteTerm.LocalCustomProperties.ContainsKey(keyValuePair.Key))
			{
				localTerm.DeleteLocalCustomProperty(keyValuePair.Key);
			}
		}
		KeyValuePair<string, string>[] array2 = remoteTerm.LocalCustomProperties.ToArray();
		for (int j = 0; j < array2.Length; j++)
		{
			KeyValuePair<string, string> keyValuePair2 = array2[j];
			if (!localTerm.LocalCustomProperties.TryGetValue(keyValuePair2.Key, out var value) || !string.Equals(keyValuePair2.Value, value))
			{
				localTerm.SetLocalCustomProperty(keyValuePair2.Key, keyValuePair2.Value);
			}
		}
	}

	private void RecoverDeprecatedTerms()
	{
		ULS.SendTraceTag(18932883u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to recover deprecated term.");
		foreach (Term value in deprecatedTerms.Values)
		{
			DeprecateTerm(value);
			CommitAll(commitNow: false);
		}
		CommitAll(commitNow: true);
		ULS.SendTraceTag(18932884u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finish recovering deprecated term.");
	}

	private void EnableTerm(Term term)
	{
		if (term != null && term.IsDeprecated)
		{
			term.EnsureValidItem();
			term.EnsureNotOrphanedTermsTermSet();
			term.BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
			term.SharedTerm.IsDeprecated = false;
			deprecatedTerms.Add(term.Id, term);
			CommitAll(commitNow: true);
			ULS.SendTraceTag(18932885u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Enable term: term guid {0}, termset guid {1}, termset name {2}.", term.Id.ToString(), term.TermSet.Id.ToString(), term.TermSet.Name);
		}
	}

	private void EnableAllTerm(Term term)
	{
		EnableTerm(term);
		foreach (Term term2 in term.Terms)
		{
			EnableAllTerm(term2);
		}
	}

	private void DeprecateTerm(Term term)
	{
		CommonUtilities.ConfirmNotNull(termStore, "TermStore");
		if (term != null && !term.IsDeprecated)
		{
			term.EnsureValidItem();
			term.EnsureNotOrphanedTermsTermSet();
			term.BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
			term.SharedTerm.IsDeprecated = true;
		}
	}

	private void DeleteGroup(Guid groupId)
	{
		Group obj = termStore.GetGroup(groupId);
		if (obj == null || !IsTargetGroup(obj.Id))
		{
			return;
		}
		foreach (TermSet termSet in obj.TermSets)
		{
			termSet.Delete();
		}
		obj.Delete();
		CommitAll(commitNow: true);
		ULS.SendTraceTag(18932886u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deleted group. Group guid is {0}", groupId.ToString());
	}

	private void DeleteTermSet(Guid termSetId)
	{
		TermSet termSet = termStore.GetTermSet(termSetId);
		if (termSet != null && IsTargetGroup(termSet.Group.Id))
		{
			termSet.Delete();
			CommitAll(commitNow: true);
			ULS.SendTraceTag(18932887u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deleted termset. TermSet guid is {0}", termSetId.ToString());
		}
	}

	private bool DeleteTerm(Guid termSetId, Guid termId)
	{
		Term term = termStore.GetTerm(termSetId, termId);
		if (term == null || term.Id != termId || !IsTargetGroup(term.ParentGroup.Id))
		{
			return true;
		}
		if (term.IsPinned && !term.IsPinnedRoot)
		{
			if (!firstUpdate)
			{
				return false;
			}
			while (!term.IsPinnedRoot)
			{
				term = term.Parent;
			}
		}
		foreach (Term reusedPinnedTerm in term.ReusedPinnedTerms)
		{
			DeleteTerm(reusedPinnedTerm.TermSet.Id, reusedPinnedTerm.Id);
		}
		term.Delete();
		CommitAll(commitNow: true);
		ULS.SendTraceTag(18932888u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Deleted term. Term guid is {0}. TermSet guid is {1}.", termId.ToString(), termSetId.ToString());
		return true;
	}

	private void CommitAll(bool commitNow, bool smallBatchSize = false)
	{
		if (commitNow || (smallBatchSize && currentBatch >= 256))
		{
			termStore.CommitAll();
			currentBatch = 0;
			return;
		}
		if (smallBatchSize)
		{
			currentBatch = checked(currentBatch + 1) % 32;
		}
		else
		{
			currentBatch = checked(currentBatch + 1) % 256;
		}
		if (currentBatch == 0)
		{
			termStore.CommitAll();
		}
	}

	private void GetUserNameMapperResult()
	{
		List<string> list = new List<string>();
		if (fullProperties)
		{
			foreach (TermGroup item in remoteGroupCollection)
			{
				list.AddRange(item.GroupManagerPrincipalNames);
				list.AddRange(item.ContributorPrincipalNames);
			}
		}
		foreach (TermSet item2 in remoteTermSetCollection)
		{
			list.Add(((TermSetItem)item2).Owner);
			list.AddRange(item2.Stakeholders);
		}
		list.AddRange(remoteTermCollection.Select((Term remoteTerm) => ((TermSetItem)remoteTerm).Owner));
		HashSet<string> cloudUserPrincipalNames = new HashSet<string>(list.Where((string name) => !string.IsNullOrEmpty(name)));
		try
		{
			userNameMapperResult = userNameMapper.GetMappedPrincipalNamesInOnPremises(cloudUserPrincipalNames);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18994378u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Getting mapped user result failed. Error message: {0}", ex.Message);
			userNameMapperResult = new Dictionary<string, string>();
			updateStatus |= HybridTaxonomyStatus.IDMappingFailure;
		}
	}

	private string ResolveUserName(string userName)
	{
		if (string.IsNullOrWhiteSpace(userName))
		{
			return string.Empty;
		}
		CommonUtilities.ConfirmNotNull(userNameMapperResult, "UserNameMapperResult");
		if (userNameMapperResult.TryGetValue(userName, out var value) && !string.IsNullOrEmpty(value))
		{
			return value;
		}
		ULS.SendTraceTag(18994379u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Resolving user name failed. User name is {0}", userName);
		updateStatus |= HybridTaxonomyStatus.IDMappingFailure;
		return string.Empty;
	}

	private string TrimClaim(string claim)
	{
		if (string.IsNullOrEmpty(claim))
		{
			return string.Empty;
		}
		return userNameMapper.TrimClaim(claim);
	}

	private static string ConcatItemNameAndItemId(TaxonomyItem item)
	{
		string text = item.Id.ToString("D");
		int num = checked(255 - text.Length - 1);
		string text2 = ((item.Name.Length > num) ? item.Name.Substring(0, num) : item.Name);
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { text2, text });
	}

	private void RunCodeIgnoreIncorrectPrincipal(Action codeToRun)
	{
		try
		{
			codeToRun();
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(19772929u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Taxonomy Replication: the principal is not valid: {0}", ex);
			updateStatus |= HybridTaxonomyStatus.InvalidPrincipalFailure;
		}
	}

	private bool IsTargetGroup(Guid groupId)
	{
		return targetGroupIds.Contains(groupId);
	}
}
