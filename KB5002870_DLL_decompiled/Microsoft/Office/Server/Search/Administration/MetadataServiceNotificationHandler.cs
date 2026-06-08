using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.Office.Server.Search.Administration;

public class MetadataServiceNotificationHandler : INotificationHandler
{
	private const string SearchPeopleTermSetGroupName = "People";

	private const string SearchNavTermSetVerCustPropName = "SearchCenterNavVer";

	private const string SearchNavTermSetVerCustPropValue = "15";

	private static readonly Guid SearchDictionariesGroupGUID = new Guid("D87B6A37-C801-4A36-9046-6296D4779C87");

	private static readonly Guid CustomDictionaryTermSetGUID_CompanyInclusions = new Guid("C866CA65-F095-4A16-9249-028D500F7703");

	private static readonly Guid CustomDictionaryTermSetGUID_CompanyExclusions = new Guid("D41A92EC-33DC-4720-BD03-3A00287653E4");

	private static readonly Guid CustomDictionaryTermSetGUID_QuerySpellCheckInclusions = new Guid("22035077-2E30-450F-99AC-889A3BEC24D8");

	private static readonly Guid CustomDictionaryTermSetGUID_QuerySpellCheckExclusions = new Guid("190A2C19-CB43-4B06-B5BB-DB50945AEFBF");

	void INotificationHandler.TermStorePartitionCreated(Microsoft.SharePoint.Taxonomy.TermStore store)
	{
		if (store == null)
		{
			ULS.SendTraceTag(893665u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "input taxonomy store is null");
		}
		else
		{
			provisionOOBSearchTermSets(store);
		}
	}

	private void provisionOOBSearchTermSets(Microsoft.SharePoint.Taxonomy.TermStore store)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			ULS.SendTraceTag(1155926u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "making sure the term store is default keyword term store.");
			if ((SPPersistedObject)(object)store.SharedServiceProxy == (SPPersistedObject)null || !store.SharedServiceProxy.IsDefaultKeywordTaxonomy)
			{
				ULS.SendTraceTag(893667u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "input taxonomy store is not the default keyword term store, don't provision search term sets in it.");
				return;
			}
			ULS.SendTraceTag(1155927u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "calling ProvisionTermSets(store) with elevated privileges");
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					provisionTermSets(store);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1155928u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "exception was thrown creating OOB global term sets. {0}", ex.GetType());
			throw;
		}
	}

	private void provisionTermSets(Microsoft.SharePoint.Taxonomy.TermStore store)
	{
		Group obj = null;
		obj = provisionGroup(store, StringResourceManager.GetString(LocStringId.Groups_PeopleGroup), Guid.NewGuid());
		if (obj != null)
		{
			TermSet termSet = ProvisionTermSet(obj, StringResourceManager.GetString(LocStringId.TermSets_JobTitle), SearchProvisionUtils.GlobalSearchPeopleTermSetGUID_JobTitle);
			termSet.IsOpenForTermCreation = true;
			termSet.Owner = string.Empty;
			TermSet termSet2 = ProvisionTermSet(obj, StringResourceManager.GetString(LocStringId.TermSets_Department), SearchProvisionUtils.GlobalSearchPeopleTermSetGUID_Department);
			termSet2.IsOpenForTermCreation = true;
			termSet2.Owner = string.Empty;
			TermSet termSet3 = ProvisionTermSet(obj, StringResourceManager.GetString(LocStringId.TermSets_Location), SearchProvisionUtils.GlobalSearchPeopleTermSetGUID_Location);
			termSet3.IsOpenForTermCreation = true;
			termSet3.Owner = string.Empty;
		}
		else
		{
			ULS.SendTraceTag(893716u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "taxonomy group is null");
		}
		obj = provisionGroup(store, StringResourceManager.GetString(LocStringId.SearchDictionariesGroupName), SearchDictionariesGroupGUID);
		if (obj != null)
		{
			provisionCustomDictionaryTermSet(obj, StringResourceManager.GetString(LocStringId.CompanyInclusionsTermSetName), CustomDictionaryTermSetGUID_CompanyInclusions);
			provisionCustomDictionaryTermSet(obj, StringResourceManager.GetString(LocStringId.CompanyExclusionsTermSetName), CustomDictionaryTermSetGUID_CompanyExclusions);
			provisionCustomDictionaryTermSet(obj, StringResourceManager.GetString(LocStringId.QuerySpellingInclusionsTermSetName), CustomDictionaryTermSetGUID_QuerySpellCheckInclusions);
			provisionCustomDictionaryTermSet(obj, StringResourceManager.GetString(LocStringId.QuerySpellingExclusionsTermSetName), CustomDictionaryTermSetGUID_QuerySpellCheckExclusions);
		}
		else
		{
			ULS.SendTraceTag(893717u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "taxonomy group is null");
		}
		ULS.SendTraceTag(2476115u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, store.HashTagsTermSet.Id.ToString());
		store.CommitAll();
	}

	private void provisionCustomDictionaryTermSet(Group group, string termSetName, Guid termSetId)
	{
		TermSet termSet = ProvisionTermSet(group, termSetName, termSetId);
		if (termSet != null)
		{
			termSet.SetCustomProperty("IsCustomDictionary", "true");
			termSet.Owner = string.Empty;
		}
	}

	private Microsoft.SharePoint.Taxonomy.TermStore GetTermStore(SPSite site)
	{
		TaxonomySession taxonomySession = new TaxonomySession(site);
		if (taxonomySession == null)
		{
			ULS.SendTraceTag(893722u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "session is null");
		}
		return taxonomySession.DefaultKeywordsTermStore;
	}

	private Group provisionGroup(Microsoft.SharePoint.Taxonomy.TermStore store, string groupName, Guid groupId)
	{
		Group obj = null;
		ULS.SendTraceTag(893725u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Looking up the term set group ({0}).", groupName);
		try
		{
			return store.Groups[groupName];
		}
		catch (ArgumentOutOfRangeException)
		{
			ULS.SendTraceTag(893726u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Term set group ({0}) was not found. Create it now.", groupName);
			return store.CreateGroup(groupName, groupId);
		}
	}

	private static TermSet ProvisionTermSet(Group group, string termSetname, Guid guid)
	{
		foreach (TermSet termSet2 in group.TermSets)
		{
			if (termSet2.CustomProperties.ContainsKey("SearchCenterNavVer"))
			{
				string text = termSet2.CustomProperties["SearchCenterNavVer"];
				if (termSetname.Equals(termSet2.Name, StringComparison.InvariantCultureIgnoreCase) && "15".Equals(text, StringComparison.InvariantCultureIgnoreCase))
				{
					ULS.SendTraceTag(893729u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "A termset of the right version ({0}) is found. No need to provisioning now. Exit!", text);
					return termSet2;
				}
			}
		}
		ULS.SendTraceTag(893730u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "No termset of the right version ({0}) is found. Provision it now.", "15");
		TermSet termSet = null;
		termSet = ((!guid.Equals(Guid.Empty)) ? group.CreateTermSet(termSetname, guid) : group.CreateTermSet(termSetname));
		termSet.SetCustomProperty("SearchCenterNavVer", "15");
		return termSet;
	}
}
