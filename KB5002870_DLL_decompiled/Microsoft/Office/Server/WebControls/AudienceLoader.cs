using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Audience;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AudienceLoader
{
	internal SortedDictionary<Guid, bool> m_htAudiences;

	internal SortedDictionary<string, bool> m_htDistributionLists;

	internal SortedDictionary<string, bool> m_htSharepointGroups;

	public AudienceManager GetAudienceManager()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static IEqualityComparer<string> GetDLComparer()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public ArrayList GetUserAudienceIDs(bool needAudienceName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void EnsureCurrentUserAudienceIDs(bool needAudienceName)
	{
	}

	internal void EnsureCurrentUserAudienceIDs(bool needAudienceName, bool loadAudiences, bool loadMemberships, bool loadSharePointGroups)
	{
	}

	public bool IsUserMemberOfGlobalAudience(string guid)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsUserMemberOfSharePointGroup(string groupDisplayName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsUserMemberOfDL(string dlDistringuishedName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ConvertUserAudienceIdListToDictionary(ArrayList audienceIDs, ref ISet<string> newAudienceSet, ref ISet<string> newDlSet, ref ISet<string> newSharePointGroupSet)
	{
	}

	internal static void ConvertUserAudienceIdListToDictionary(ArrayList audienceIDs, bool loadAudiences, bool loadMemberships, bool loadSharePointGroups, ref ISet<string> newAudienceSet, ref ISet<string> newDlSet, ref ISet<string> newSharePointGroupSet)
	{
	}

	internal static void GetAudiencesFetchedDuringPageRequest(out SortedDictionary<Guid, bool> audiences, out SortedDictionary<string, bool> distributionLists, out SortedDictionary<string, bool> siteGroups)
	{
	}

	internal static void RegisterAudienceFetchedDuringPageRequest(Guid audienceId, bool isMember)
	{
	}

	internal static void RegisterAudienceFetchedDuringPageRequest(string distributionListId, bool isMember)
	{
	}

	internal static void RegisterSharePointGroupFetchedDuringPageRequest(string siteGroupId, bool isMember)
	{
	}

	public static AudienceLoader GetAudienceLoader()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
