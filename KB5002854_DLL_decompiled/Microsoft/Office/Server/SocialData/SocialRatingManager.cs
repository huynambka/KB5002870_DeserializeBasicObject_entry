using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.SocialData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SocialRatingManager : SocialDataManager
{
	internal const int MaximumRating = 5;

	internal const int NormalizationFactor = 20;

	public SocialRatingManager()
	{
	}

	public SocialRatingManager(SPServiceContext serviceContext)
	{
	}

	internal SocialRatingManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
	}

	internal SocialRating[] GetRatings(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialRating[] GetRatings(DateTime startTime, DateTime endTime, int maximumItemsToReturn)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialRating[] GetRatings(DateTime startTime, DateTime endTime, int maximumItemsToReturn, int startIndex)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialRating[] GetRatingsForReplication(UserProfile owner)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SocialRating[] GetRatingsForReplication(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal DeletedSocialRating[] GetDeletedRatings(DateTime startTime, DateTime endTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ReplicateLiveRating(SocialRating liveRating)
	{
	}

	internal void ReplicateDeletedRating(DeletedSocialRating deletedRating)
	{
	}

	internal SocialRatingAverage[] GetRatingAveragesForUpdate(DateTime lastRunTime, long lastAverageID, int batchSize)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void GetLastAverageSyncData(out DateTime lastSyncTime, out long lastAverageID)
	{
	}

	internal void SetLastAverageSyncData(DateTime lastSyncTime, long lastAverageID)
	{
	}

	internal void PropagateRating(SocialRatingAverage ratingAverage)
	{
	}

	internal static void ValidateRating(int rating)
	{
	}

	internal DateTime RefreshAverages(DateTime lastRunTime)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SocialRating[] GetRatings(UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SocialRating[] GetRatings(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal IEnumerable<SocialRating> GetRatingsOnUrl(Uri url, bool bypassSecurityTrimming = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<SocialRating> GetRatingsOnUrl(Uri url, long lastUserID, out bool hasMoreData, bool bypassSecurityTrimming = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public int GetCount(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SocialRating GetRating(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SocialRating GetRating(UserProfile user, Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public DateTime SetRating(Uri url, int rating)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public DateTime SetRating(Uri url, int rating, string title)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public DateTime SetRating(Uri url, int rating, FeedbackData analysisData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public DateTime SetRating(Uri url, int rating, string title, FeedbackData analysisData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void DeleteRating(Uri url)
	{
	}

	public void DeleteRating(UserProfile user)
	{
	}

	public SocialRatingAverage GetAverage(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void PropagateRating(Uri url)
	{
	}
}
