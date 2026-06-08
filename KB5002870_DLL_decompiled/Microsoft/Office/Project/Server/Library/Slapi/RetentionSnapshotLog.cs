using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class RetentionSnapshotLog : SPSimpleUsageEvent
{
	internal Guid SiteSubscriptionId;

	internal DateTime RetentionStartTime;

	internal DateTime RetentionEndTime;

	internal int DeleteItemCount;

	internal int TagDeleteItemCount;

	internal int ApplyTagItemCount;

	internal int ResetTagItemCount;

	internal int DelayedDeletionItemsCount;

	internal int DaysBetweenLastRun;

	internal int StartReviewItemCount;

	internal int CompleteReviewItemCount;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteSubscriptionId", SiteSubscriptionId);
			dictionary.Add("RetentionStartTime", RetentionStartTime);
			dictionary.Add("RetentionEndTime", RetentionEndTime);
			dictionary.Add("DeleteItemCount", DeleteItemCount);
			dictionary.Add("TagDeleteItemCount", TagDeleteItemCount);
			dictionary.Add("ApplyTagItemCount", ApplyTagItemCount);
			dictionary.Add("ResetTagItemCount", ResetTagItemCount);
			dictionary.Add("DelayedDeletionItemsCount", DelayedDeletionItemsCount);
			dictionary.Add("DaysBetweenLastRun", DaysBetweenLastRun);
			dictionary.Add("StartReviewItemCount", StartReviewItemCount);
			dictionary.Add("CompleteReviewItemCount", CompleteReviewItemCount);
			return dictionary;
		}
	}

	public RetentionSnapshotLog(Guid pSiteSubscriptionId, DateTime pRetentionStartTime, DateTime pRetentionEndTime, int pDeleteItemCount, int pTagDeleteItemCount, int pApplyTagItemCount, int pResetTagItemCount, int pDelayedDeletionItemsCount, int pDaysBetweenLastRun, int pStartReviewItemCount, int pCompleteReviewItemCount)
	{
		SiteSubscriptionId = pSiteSubscriptionId;
		RetentionStartTime = pRetentionStartTime;
		RetentionEndTime = pRetentionEndTime;
		DeleteItemCount = pDeleteItemCount;
		TagDeleteItemCount = pTagDeleteItemCount;
		ApplyTagItemCount = pApplyTagItemCount;
		ResetTagItemCount = pResetTagItemCount;
		DelayedDeletionItemsCount = pDelayedDeletionItemsCount;
		DaysBetweenLastRun = pDaysBetweenLastRun;
		StartReviewItemCount = pStartReviewItemCount;
		CompleteReviewItemCount = pCompleteReviewItemCount;
	}

	internal RetentionSnapshotLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("RetentionSnapshotLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteSubscriptionId, DateTime pRetentionStartTime, DateTime pRetentionEndTime, int pDeleteItemCount, int pTagDeleteItemCount, int pApplyTagItemCount, int pResetTagItemCount, int pDelayedDeletionItemsCount, int pDaysBetweenLastRun, int pStartReviewItemCount, int pCompleteReviewItemCount)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteSubscriptionId", pSiteSubscriptionId);
		dictionary.Add("RetentionStartTime", pRetentionStartTime);
		dictionary.Add("RetentionEndTime", pRetentionEndTime);
		dictionary.Add("DeleteItemCount", pDeleteItemCount);
		dictionary.Add("TagDeleteItemCount", pTagDeleteItemCount);
		dictionary.Add("ApplyTagItemCount", pApplyTagItemCount);
		dictionary.Add("ResetTagItemCount", pResetTagItemCount);
		dictionary.Add("DelayedDeletionItemsCount", pDelayedDeletionItemsCount);
		dictionary.Add("DaysBetweenLastRun", pDaysBetweenLastRun);
		dictionary.Add("StartReviewItemCount", pStartReviewItemCount);
		dictionary.Add("CompleteReviewItemCount", pCompleteReviewItemCount);
		SPSimpleUsageEventLog.WriteLog("RetentionSnapshotLog", dictionary);
	}
}
