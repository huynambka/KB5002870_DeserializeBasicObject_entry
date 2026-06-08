using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.Office.Server.Data;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class PrivacyItemLoader
{
	internal int MySiteHostCompatibilityVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal long ViewerRecordId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal PrivacyItemLoader(UserProfile userProfile)
	{
	}

	internal List<Colleague> GetColleagues(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ColleaguesLoaded()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ColleaguesLoaded(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<long> GetColleagueIDs(int? mySiteHostCompatibilityVersion = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<long> GetColleagueIDs(Privacy privacyLevel, int? mySiteHostCompatibilityVersion = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ColleagueIDsLoaded()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ColleagueIDsLoaded(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<QuickLink> GetLinks(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<PersonalizationLink> GetPersonalizationLinks(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Refresh()
	{
	}

	internal List<Membership> GetMemberships(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<Membership> GetCommonMemberships(Privacy privacyLevel)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void AddViewerRecordIdToSqlCommand(SqlCommand cmd)
	{
	}

	internal Privacy GetColleaguePrivacy(SqlDataReader dataReader, long viewerRecordId, long colleagueRecordId, int mySiteHostCompatibilityVersion)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Privacy GetColleaguePrivacy(Privacy oldPrivacy, long viewerRecordId, long colleagueRecordId, int mySiteHostCompatibilityVersion)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Privacy GetColleaguePrivacy(SqlDataReader dataReader, long viewerRecordId, long colleagueRecordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.UserProfiles.ColleagueData GetColleagueData(SqlDataReader dataReader, long? colleagueRecordId, Privacy? itemPrivacy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void EnsureAllItemsLoaded(Privacy privacyLevel, int? mySiteHostCompatibilityVersion = null)
	{
	}

	internal Microsoft.Office.Server.UserProfiles.ColleagueCreatePrerequisiteData CheckColleagueManagerCreatePrerequisites(UserProfile colleagueProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool CheckColleagueRelationship(long colleagueRecordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool CheckColleagueRelationship(Guid colleagueUserId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Colleague GetColleagueObject(long colleagueRecordId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Dictionary<long, bool> CheckColleagueRelationships(IEnumerable<long> recordIds)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void CheckColleagueRelationshipsHelper(Dictionary<long, bool> relationships, SqlCommand cmd, SqlSession sqlSession)
	{
	}

	internal Dictionary<long, Colleague> GetColleagueObjects(long[] recordIds)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void GetColleagueObjectsHelper(Dictionary<long, Colleague> relationships, SqlCommand cmd, SqlSession sqlSession)
	{
	}
}
