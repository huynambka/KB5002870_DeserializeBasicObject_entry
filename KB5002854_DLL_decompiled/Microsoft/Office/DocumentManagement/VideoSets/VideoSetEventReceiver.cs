using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.VideoSets;

internal class VideoSetEventReceiver : SPItemEventReceiver
{
	internal static readonly string ReceiverName = typeof(VideoSetEventReceiver).Name;

	internal static readonly int SequenceNumber = 2500;

	internal static readonly int MaxTryNumber = 100;

	internal static string VideoSetEventReceiverIsVideoFileMonitoredScope = "VideoSetEventReceiverIsVideoFileMonitoredScope";

	internal static string VideoSetEventReceiverGrowUpMonitoredScope = "VideoSetEventReceiverGrowUpMonitoredScope";

	public override void ItemAdded(SPItemEventProperties properties)
	{
		HandleItemChangeEvent(properties);
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		HandleItemChangeEvent(properties);
	}

	private static void HandleItemChangeEvent(SPItemEventProperties properties)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull((object)properties, "properties");
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			ULS.SendTraceTag(8778443u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: start.");
			SPMonitoredScope val = new SPMonitoredScope(VideoSetEventReceiverIsVideoFileMonitoredScope, 10u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(0) });
			string fileName;
			string videoSetName;
			try
			{
				string afterUrl = properties.AfterUrl;
				ULS.SendTraceTag(8778444u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: AfterUrl is {0}.", afterUrl);
				if (string.IsNullOrWhiteSpace(afterUrl))
				{
					ULS.SendTraceTag(8778445u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: early return since the AfterUrl of the item is null or empty.");
					return;
				}
				if (!VideoSetUtility.IsVideoFile(afterUrl, out fileName, out videoSetName, out var _))
				{
					ULS.SendTraceTag(8778446u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: early return since it is not a video file.");
					return;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			SPMonitoredScope val2 = new SPMonitoredScope(VideoSetEventReceiverGrowUpMonitoredScope, 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
			try
			{
				SPWeb web = properties.Web;
				if (!CommonUtility.RoutingHelpers.IsRoutingEnabledInWeb(web))
				{
					TryGrowVideoFileIntoVideoSet(properties.ListItem, properties.List, web, fileName, videoSetName);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
	}

	internal static SPListItem TryGrowVideoFileIntoVideoSet(SPListItem item, SPList list, SPWeb web, string fileName, string videoSetName)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull((object)web, "web");
		CommonUtilities.ConfirmNotNull((object)list, "list");
		CommonUtilities.ConfirmNotNull((object)item, "item");
		SPListItem result = item;
		SPContentTypeId videoSetCTId = SPContentTypeId.Empty;
		if (VideoSetUtility.DoesListHasVideoSetContentType(list, out videoSetCTId))
		{
			SPFile file = item.File;
			CommonUtilities.ConfirmNotNull((object)file, "itemFile");
			ULS.SendTraceTag(1835742831u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: the length of the itemFile is {0}.", file.Length);
			SPFolder parentFolder = file.ParentFolder;
			CommonUtilities.ConfirmNotNull((object)parentFolder, "parentFolder");
			if (file.Length > 0)
			{
				if (!SPFolderHierarchy.IsInsideDocSetOrChildContentType(parentFolder, list, out var _, out var _) && !VideoSet.IsVideoSet(parentFolder.ProgID))
				{
					result = VideoSetGrowUp(web, item, parentFolder, videoSetCTId, fileName, videoSetName);
				}
				else if (VideoSet.IsVideoSet(parentFolder.ProgID))
				{
					ULS.SendTraceTag(1835742832u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: the item is in a video set.");
					if (!string.IsNullOrEmpty(CommonUtilities.GetUrlValueFromFieldIfContains(item.File.ParentFolder.Item, SPBuiltInFieldId.AlternateThumbnailUrl)))
					{
						ULS.SendTraceTag(791691u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: extracting metadata from additional video rendition.");
						VideoThumbnailingUtility.ExtractMetadata(item);
					}
				}
			}
		}
		else
		{
			ULS.SendTraceTag(791690u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: no video set content type is present on the list - nothing to do.");
		}
		return result;
	}

	private static SPListItem VideoSetGrowUp(SPWeb web, SPListItem item, SPFolder parentFolder, SPContentTypeId videoSetCTId, string fileName, string videoSetName)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		string text = VideoSetUtility.MakeUniqueVideoSetName(videoSetName, parentFolder, web, MaxTryNumber);
		ULS.SendTraceTag(1835742834u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoSet EventReceiver: the video set name is {0}.", text);
		VideoSet videoSet = VideoSet.CreateVideoSet(parentFolder, text, videoSetCTId);
		CommonUtilities.ConfirmNotNull((object)videoSet, "videoSet");
		ULS.SendTraceTag(1835742835u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoSet EventReceiver: the video set is successfully created.");
		string text2 = CommonUtilities.ConcatUrls(videoSet.ServerRelativeUrl, fileName);
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			SPFile file = web.GetFile(SPUrlUtility.CombineUrl(web.Url, item.Url));
			ULS.SendTraceTag(3541068u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "FeatureUsageEvent: Video uploaded to " + web.Url + " size is " + file.Length + " bytes .");
			file.MoveTo(text2, (SPMoveOperations)64, false);
		}
		ULS.SendTraceTag(1835742836u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoSet EventReceiver: the video file is moved to {0}.", text2);
		videoSet.DefaultEncoding = text2;
		VideoThumbnailingUtility.ExtractThumbnailAndMetadata(videoSet);
		ULS.SendTraceTag(317632u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Medium, "VideoSet EventReceiver: the thumbnail and metadata extractions are done.");
		if (string.IsNullOrEmpty(videoSet.PreviewImageUrl))
		{
			videoSet.PreviewImageUrl = CommonUtilities.ConcatUrls(web.Site.Url, "/Style Library/Media Player/VideoPreview.png");
		}
		videoSet.DefaultOwnerToCreatedBy();
		videoSet.Save();
		return videoSet.Item;
	}

	private static void VideoSetDeleteFakeItem(SPListItem item)
	{
		using (EventReceiverUtility.GetDisabledEventFiringScope())
		{
			ULS.SendTraceTag(1835742837u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: enter the fake video set grow up.");
			((SPItem)item).Delete();
			ULS.SendTraceTag(1835742838u, ULSCat.msoulscat_DLC_DocumentSets, ULSTraceLevel.Verbose, "VideoSet EventReceiver: leave the fake video set grow up.");
		}
	}
}
