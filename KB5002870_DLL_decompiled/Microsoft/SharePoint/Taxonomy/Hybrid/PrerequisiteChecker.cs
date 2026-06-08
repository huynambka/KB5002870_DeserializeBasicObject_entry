using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Taxonomy;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.Hybrid;

internal class PrerequisiteChecker
{
	private RemoteService remoteService;

	private LocalService localService;

	internal PrerequisiteChecker(RemoteService remoteService, LocalService localService)
	{
		this.remoteService = remoteService;
		this.localService = localService;
	}

	internal void CheckReplicationPrerequisite(HashSet<Guid> targetGroupIds)
	{
		CheckReplicationLanguages();
		CheckReplicationGroupPrerequisite(targetGroupIds);
	}

	private void CheckReplicationLanguages()
	{
		CheckLanguages(isReplication: true);
	}

	private void CheckMigrationLanguages()
	{
		CheckLanguages(isReplication: false);
	}

	private void CheckLanguages(bool isReplication)
	{
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(18932802u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to check languages between remote termstore and local termstore");
		if (isReplication)
		{
			List<string> list = new List<string>();
			foreach (int language in remoteService.Languages)
			{
				if (!localService.Languages.Contains(language))
				{
					ULS.SendTraceTag(18932803u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "This language : {0} is not installed in local termstore.", language);
					list.Add(language.ToString(CultureInfo.InvariantCulture));
				}
			}
			if (list.Count != 0)
			{
				throw new SPException(Resources.GetFormattedString("ReplicationDifferentLanguageError", string.Join(" ", list)), -7);
			}
		}
		else
		{
			List<string> list2 = new List<string>();
			foreach (int language2 in localService.Languages)
			{
				if (!remoteService.Languages.Contains(language2))
				{
					ULS.SendTraceTag(18932804u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "This language : {0} is not installed in remote termstore", language2);
					list2.Add(language2.ToString(CultureInfo.InvariantCulture));
				}
			}
			if (list2.Count != 0)
			{
				throw new SPException(Resources.GetFormattedString("MigrationDifferentLanguageError", string.Join(" ", list2)), -6);
			}
		}
		ULS.SendTraceTag(18932805u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished checking languages between remote termstore and local termstore");
	}

	private void CheckReplicationGroupPrerequisite(HashSet<Guid> targetGroupIds)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(18932806u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Starting to check group prerequisite for replication");
		CommonUtilities.ConfirmNotNull(targetGroupIds, "TargetGroupIds");
		if (targetGroupIds.Count == 0)
		{
			ULS.SendTraceTag(18994376u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "No global group is specified or exists in online term store for replication.");
			throw new SPException(Resources.GetString("ReplicationTargetGroupIdsEmptyError"), -8);
		}
		List<string> list = new List<string>();
		foreach (Guid targetGroupId in targetGroupIds)
		{
			if (remoteService.IsSpecialGroup(targetGroupId))
			{
				ULS.SendTraceTag(18994377u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The target groups of replication contain special group. Special group id: {0}.", targetGroupId);
				list.Add(targetGroupId.ToString());
			}
		}
		if (list.Count != 0)
		{
			throw new SPException(Resources.GetFormattedString("ReplicationTargetGroupIdsContainSpecialGroupError", string.Join(" ", list)), -9);
		}
		GroupCollection localRawGroups = localService.LocalRawGroups;
		foreach (TermGroup item in (ClientObjectCollection<TermGroup>)(object)remoteService.RemoteRawGroups)
		{
			if (!remoteService.IsSpecialGroup(((TaxonomyItem)item).Id) && targetGroupIds.Contains(((TaxonomyItem)item).Id))
			{
				Group obj = null;
				try
				{
					obj = localRawGroups.GetByName(((TaxonomyItem)item).Name);
				}
				catch (ArgumentOutOfRangeException)
				{
					continue;
				}
				if (obj.Id != ((TaxonomyItem)item).Id && !targetGroupIds.Contains(obj.Id))
				{
					ULS.SendTraceTag(18932807u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Local termstore and remote termstore both have group: {0}, but guids are different.", ((TaxonomyItem)item).Name);
					list.Add(((TaxonomyItem)item).Name);
				}
			}
		}
		if (list.Count != 0)
		{
			throw new SPException(Resources.GetFormattedString("ReplicationSameGroupNameButNotId", string.Join(" ", list)), -10);
		}
		ULS.SendTraceTag(18932808u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Finished checking group prerequisite for replication");
	}
}
