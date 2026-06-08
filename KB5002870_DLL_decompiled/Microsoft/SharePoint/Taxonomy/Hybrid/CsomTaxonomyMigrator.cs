using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.Internal.Hybrid;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class CsomTaxonomyMigrator : ITaxonomyMigrator
{
	private HashSet<Term> localPinnedRootTerms;

	private HashSet<Term> localPinnedTerms;

	private HashSet<Tuple<Guid, Guid>> deprecatedTermGuids;

	private HashSet<Tuple<Guid, Guid>> sourceTermMembershipGuids;

	private RemoteService remoteService;

	private LocalService localService;

	private UserPrincipalNameMapper userPrincipalNameMapper;

	internal CsomTaxonomyMigrator(TermStore remoteTermStore, TermStore localTermStore, UserPrincipalNameMapper userPrincipalNameMapper)
	{
		CommonUtilities.ConfirmNotNull(localTermStore, "localTermStore");
		localService = new LocalService(localTermStore);
		CommonUtilities.ConfirmNotNull(remoteTermStore, "remoteTermStore");
		remoteService = new RemoteService(remoteTermStore, fetchSpecialGroupIds: false);
		CommonUtilities.ConfirmNotNull(userPrincipalNameMapper, "userPrincipalNameMapper");
		this.userPrincipalNameMapper = userPrincipalNameMapper;
		localPinnedRootTerms = new HashSet<Term>();
		localPinnedTerms = new HashSet<Term>();
		deprecatedTermGuids = new HashSet<Tuple<Guid, Guid>>();
		sourceTermMembershipGuids = new HashSet<Tuple<Guid, Guid>>();
	}

	void ITaxonomyMigrator.MigrateGroups(string[] groupNames)
	{
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.HybridTaxonomyMigration))
		{
			throw new NotImplementedException();
		}
		DateTime utcNow = DateTime.UtcNow;
		TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_MigrationStarted");
		CommonUtilities.ConfirmNotNull(groupNames, "groupNames");
		remoteService.InitializeMigration();
		EnsureValidGroups(groupNames);
		EnsureAllLanguagesExist();
		Dictionary<string, string> mappedUserPrincipalNamesInCloud = userPrincipalNameMapper.GetMappedUserPrincipalNamesInCloud(localService.GetAllPrincipalNames(groupNames));
		List<string> list = (from keyValuePair in mappedUserPrincipalNamesInCloud
			where string.IsNullOrEmpty(keyValuePair.Value) && !string.IsNullOrEmpty(keyValuePair.Key)
			select keyValuePair.Key).ToList();
		if (list.Count > 0)
		{
			foreach (string item in list)
			{
				Console.WriteLine(item);
			}
			Console.Write(Resources.GetString("TaxonomyMigrationIDMappingFailure").Replace("\\n", "\n"));
			Console.Out.Flush();
			while (true)
			{
				string text = Console.ReadLine();
				if (text != null)
				{
					string a = text.Trim();
					if (string.Equals(a, "Y", StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					if (string.Equals(a, "N", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(18994375u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Taxonomy migration: id mapping failed. The migration is canceled.");
						TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_MigrationAbortedAsIdMappingFailure");
						return;
					}
					Console.Write(Resources.GetString("TaxonomyMigrationIDMappingFailure").Replace("\\n", "\n"));
					Console.Out.Flush();
				}
			}
			ULS.SendTraceTag(18994374u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Taxonomy migration: id mapping failed. The error is ignored and continuing");
			TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_MigrationIgnoreIdMappingFailure");
		}
		remoteService.SetMappedPrincipalNames(mappedUserPrincipalNamesInCloud);
		foreach (string groupName in groupNames)
		{
			try
			{
				MigrateGroup(groupName);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(18941376u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Taxonomy migration: Exception in migrating group");
				throw;
			}
		}
		SetRemainingTermProperties();
		TaxonomyUserEngagement.WriteLog("SharePointHybridTaxonomy_MigrationItemCount", new Dictionary<string, object>
		{
			{ "GroupCount", remoteService.MigratedGroupCount },
			{ "TermSetCount", remoteService.MigrateTermSetCount },
			{ "TermCount", remoteService.MigratedTermCount }
		}, (DateTime.UtcNow - utcNow).TotalMilliseconds);
	}

	private void MigrateGroup(string groupName)
	{
		Group byName = localService.Groups.GetByName(groupName);
		MigrateGroup(byName);
	}

	private void MigrateGroup(Group group)
	{
		remoteService.CreateGroup(group);
		foreach (TermSet termSet in group.TermSets)
		{
			remoteService.CreateTermSet(termSet);
			foreach (Term item2 in termSet.GetAllTermsIncludeDeprecated())
			{
				if (!item2.IsPinned)
				{
					remoteService.CreateTerm(item2);
					Tuple<Guid, Guid> item = new Tuple<Guid, Guid>(item2.TermSet.Id, item2.Id);
					if (item2.IsDeprecated)
					{
						deprecatedTermGuids.Add(item);
					}
					if (item2.IsSourceTerm)
					{
						sourceTermMembershipGuids.Add(item);
					}
				}
				else
				{
					localPinnedTerms.Add(item2);
					if (item2.IsPinnedRoot)
					{
						localPinnedRootTerms.Add(item2);
					}
				}
			}
		}
		remoteService.ExecuteClientQueryWithRetry();
	}

	private void EnsureValidGroups(string[] groupNames)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		foreach (string text in groupNames)
		{
			Group obj = null;
			try
			{
				obj = localService.Groups.GetByName(text);
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new SPException(Resources.GetFormattedString("GroupDoesNotExist", text), -3);
			}
			foreach (TermSet termSet in obj.TermSets)
			{
				if (remoteService.IsSpecialTermSet(termSet.Id))
				{
					throw new SPException(Resources.GetFormattedString("GroupContainsSpecialTermSet", text, termSet.Name), -4);
				}
			}
			foreach (TermGroup item in (ClientObjectCollection<TermGroup>)(object)remoteService.RemoteRawGroups)
			{
				if (((TaxonomyItem)item).Name.Equals(obj.Name, StringComparison.OrdinalIgnoreCase) || ((TaxonomyItem)item).Id == obj.Id)
				{
					throw new SPException(Resources.GetFormattedString("MigrationSameGroupNameOrIdError", ((TaxonomyItem)item).Name), -5);
				}
			}
		}
	}

	private void EnsureAllLanguagesExist()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		foreach (int language in localService.Languages)
		{
			if (!remoteService.Languages.Contains(language))
			{
				throw new SPException(Resources.GetFormattedString("MigrationDifferentLanguageError", language), -6);
			}
		}
	}

	private void SetRemainingTermProperties()
	{
		foreach (Term localPinnedRootTerm in localPinnedRootTerms)
		{
			remoteService.CreatePinedRootTerm(localPinnedRootTerm);
		}
		remoteService.ExecuteClientQueryWithRetry();
		foreach (Term localPinnedTerm in localPinnedTerms)
		{
			remoteService.SetPinnedTermLocalProperties(localPinnedTerm);
		}
		remoteService.ExecuteClientQueryWithRetry();
		foreach (Tuple<Guid, Guid> deprecatedTermGuid in deprecatedTermGuids)
		{
			remoteService.SetDeprecatedTerm(deprecatedTermGuid);
		}
		remoteService.ExecuteClientQueryWithRetry();
		foreach (Tuple<Guid, Guid> sourceTermMembershipGuid in sourceTermMembershipGuids)
		{
			remoteService.ReassignSourceTerm(sourceTermMembershipGuid);
		}
		remoteService.ExecuteClientQueryWithRetry();
	}
}
