using System;
using System.Web;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.SocialData;

internal class SocialDataGlobal
{
	internal const int MaxCommentLength = 4000;

	internal const int MaxRatingFeedbackLength = 2000;

	internal const int MaxRowCount = 1000;

	internal const int MaxSocialTitleLength = 500;

	internal const int MaxTermLabelLength = 255;

	internal const int MaxUrlLength = 2084;

	internal const string normalizedPageUrlCacheName = "_normalizedPageUrlForSocialItem";

	internal const string sprocBulkDelete = "dbo.proc_Admin_RemoveSocialItems";

	internal const string sprocCommentsAdd = "dbo.proc_SocialComments_Add";

	internal const string sprocCommentsCount = "dbo.proc_SocialComments_Count";

	internal const string sprocCommentsDelete = "dbo.proc_SocialComments_Delete";

	internal const string sprocCommentsGet = "dbo.proc_SocialComments_Get";

	internal const string sprocCommentsGetByTag = "dbo.proc_SocialComments_GetForUserWithTag";

	internal const string sprocCommentsGetByTime = "dbo.proc_SocialComments_GetByTime";

	internal const string sprocCommentsGetDeletes = "dbo.proc_SocialComments_GetDeletes";

	internal const string sprocCommentsGetForReplicationByTime = "dbo.proc_SocialComments_GetForReplicationByTime";

	internal const string sprocCommentsGetForReplicationByUser = "dbo.proc_SocialComments_GetForReplicationByUser";

	internal const string sprocCommentsGetForUrl = "dbo.proc_SocialComments_GetForUrl";

	internal const string sprocCommentsGetForUrlByTime = "dbo.proc_SocialComments_GetForUrlByTime";

	internal const string sprocCommentsGetForUser = "dbo.proc_SocialComments_GetForUser";

	internal const string sprocCommentsReplicateForDelete = "dbo.proc_SocialComments_ReplicateForDelete";

	internal const string sprocCommentsReplicateForLive = "dbo.proc_SocialComments_ReplicateForLive";

	internal const string sprocCommentsUpdate = "dbo.proc_SocialComments_Update";

	internal const string sprocCompactChangeLogs = "dbo.proc_Admin_CompactChangeLogs";

	internal const string sprocGetUsers = "dbo.proc_Social_GetUsers";

	internal const string sprocRatingsAdd = "dbo.proc_SocialRatings_Add";

	internal const string sprocRatingsCount = "dbo.proc_SocialRatings_Count";

	internal const string sprocRatingsDelete = "dbo.proc_SocialRatings_Delete";

	internal const string sprocRatingsDeleteUser = "dbo.proc_SocialRatings_DeleteForUser";

	internal const string sprocRatingsGet = "dbo.proc_SocialRatings_Get";

	internal const string sprocRatingsGetAverage = "dbo.proc_SocialRatings_GetAverage";

	internal const string sprocRatingsGetByTime = "dbo.proc_SocialRatings_GetByTime";

	internal const string sprocRatingsGetDeletes = "dbo.proc_SocialRatings_GetDeletes";

	internal const string sprocRatingsGetForReplicationByTime = "dbo.proc_SocialRatings_GetForReplicationByTime";

	internal const string sprocRatingsGetForReplicationByUser = "dbo.proc_SocialRatings_GetForReplicationByUser";

	internal const string sprocRatingsGetForUpdate = "dbo.proc_SocialRatings_GetRatingsForUpdate";

	internal const string sprocRatingsGetForUrl = "dbo.proc_SocialRatings_GetForUrl";

	internal const string sprocRatingsGetForUser = "dbo.proc_SocialRatings_GetForUser";

	internal const string sprocRatingsGetLastAverageSyncTime = "dbo.proc_SocialRatings_GetLastAverageSyncTime";

	internal const string sprocRatingsRefreshAverages = "dbo.proc_SocialRatings_RefreshAverages";

	internal const string sprocRatingsReplicateForDelete = "dbo.proc_SocialRatings_ReplicateForDelete";

	internal const string sprocRatingsReplicateForLive = "dbo.proc_SocialRatings_ReplicateForLive";

	internal const string sprocRatingsSetLastAverageSyncTime = "dbo.proc_SocialRatings_SetLastAverageSyncTime";

	internal const string sprocSocialDataBulkDeleteOfUser = "dbo.proc_SocialData_BulkDeleteForUser";

	internal const string sprocSocialDataMergeSocialNotes = "dbo.proc_SocialData_MergeSocialNotes";

	internal const string sprocSocialDataMigrateSocialDataUrl = "dbo.proc_SocialData_MigrateSocialDataUrl";

	internal const string sprocTagsAdd = "dbo.proc_SocialTags_Add";

	internal const string sprocTagsCount = "dbo.proc_SocialTags_Count";

	internal const string sprocTagsDelete = "dbo.proc_SocialTags_Delete";

	internal const string sprocTagsDeleteForUser = "dbo.proc_SocialTags_DeleteForUser";

	internal const string sprocTagsGetByTime = "dbo.proc_SocialTags_GetByTime";

	internal const string sprocTagsGetDeletes = "dbo.proc_SocialTags_GetDeletes";

	internal const string sprocTagsGetForReplicationByTime = "dbo.proc_SocialTags_GetForReplicationByTime";

	internal const string sprocTagsGetForReplicationByUser = "dbo.proc_SocialTags_GetForReplicationByUser";

	internal const string sprocTagsGetForTerms = "dbo.proc_SocialTags_GetForTerms";

	internal const string sprocTagsGetForUrl = "dbo.proc_SocialTags_GetForUrl";

	internal const string sprocTagsGetForUrlByTime = "dbo.proc_SocialTags_GetForUrlByTime";

	internal const string sprocTagsGetForUrlByUser = "dbo.proc_SocialTags_GetForUrlByUser";

	internal const string sprocTagsGetForUser = "dbo.proc_SocialTags_GetForUser";

	internal const string sprocTagsGetTerms = "dbo.proc_SocialTags_GetTerms";

	internal const string sprocTagsGetTermsForUrl = "dbo.proc_SocialTags_GetTermsForUrl";

	internal const string sprocTagsGetTermsForUrlBase = "dbo.proc_SocialTags_GetTermsForUrlBase";

	internal const string sprocTagsGetTermsForUser = "dbo.proc_SocialTags_GetTermsForUser";

	internal const string sprocTagsGetUrlCountsForTerm = "dbo.proc_SocialTags_GetUrlCountsForTerm";

	internal const string sprocTagsGetUrlsForTerm = "dbo.proc_SocialTags_GetUrlsForTerm";

	internal const string sprocTagsGetUsersForTerm = "dbo.proc_SocialTags_GetUsersForTerm";

	internal const string sprocTagsMergeTerms = "dbo.proc_SocialTags_MergeTerms";

	internal const string sprocTagsRefreshTagClouds = "dbo.proc_SocialTags_RefreshTagClouds";

	internal const string sprocTagsReplicateForDelete = "dbo.proc_SocialTags_ReplicateForDelete";

	internal const string sprocTagsReplicateForLive = "dbo.proc_SocialTags_ReplicateForLive";

	internal const string sprocTagsUpdate = "dbo.proc_SocialTags_Update";

	internal const string strURLTagProfile = "tagprofile.aspx";

	internal static SPUrlZone CurrentZone
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Uri GetTagProfileUrl(SPServiceContext sc)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Uri GetTagProfileUrl(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, Guid partitionID, Guid termID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Uri GetThoughtsUrl(HttpContext context)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.SocialData.SocialItemType GetAvailableSocialItemType(HttpContext context)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static uint GetTermRank(SocialTerm term, uint nMaxRank, long min, long max)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsQuickTag(string keyword)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void LogCallStack()
	{
	}
}
