using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal class SPTrackedItemMessengerNew
{
	private readonly SPTrackedItemCommunicationChannel channel;

	internal SPTrackedItemMessengerNew()
		: this(new SPTrackedItemCommunicationChannel())
	{
	}

	internal SPTrackedItemMessengerNew(SPTrackedItemCommunicationChannel channel)
	{
		this.channel = channel;
	}

	private Guid SendSharedWithInformation(IRReference trackedItem, string userObjectValue, UserObjectTypeEnum sharedToUserObjectType)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPTrackedItemMessenger.SendSharedWithInformation", TaggingUtilities.ReserveTag(23130787u), TaggingUtilities.ReserveTag(23130816u), TaggingUtilities.ReserveTag(23130817u));
		Guid result = Guid.Empty;
		try
		{
			SPTrackedItemMessage sPTrackedItemMessage = new SPTrackedItemMessage(userObjectValue, SPTrackedItemMessage.MessageAction.Share, trackedItem, sharedToUserObjectType);
			result = sPTrackedItemMessage.MessageId;
			string text = channel.SendMessage(userObjectValue, sPTrackedItemMessage.ToBytes(), sharedToUserObjectType);
			sPReliabilityMonitor.Success();
			WriteUsageLog(TaggingUtilities.ReserveTag(23130818u), "SendSharedWithMessage", sPTrackedItemMessage, text);
			ULS.SendTraceTag(23130819u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully enqueued the shared-with message with id {0}, MessageId: {1}", sPTrackedItemMessage.MessageId, text);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			ULS.SendTraceTag(23130820u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Caught an exception while trying to send the cross-farm message. Error: {0}", ex);
		}
		return result;
	}

	internal Guid[] TrySendSharedWithInformation(IList<string> sharedToUserObjects, IRReference trackedItem, UserObjectTypeEnum sharedToUserObjectType)
	{
		if (sharedToUserObjects == null || sharedToUserObjects.Count == 0)
		{
			ULS.SendTraceTag(23130821u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "No recipient is specified. Skip sending shared-with information.");
			return new Guid[0];
		}
		ULS.SendTraceTag(23130822u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Sending the shared-with messages for item [SiteId = '{0}', UniqueId = '{1}'].", trackedItem.RemoteItemSiteId, trackedItem.RemoteItemItemUniqueId);
		List<Guid> list = new List<Guid>();
		foreach (string sharedToUserObject in sharedToUserObjects)
		{
			Guid item = SendSharedWithInformation(trackedItem, sharedToUserObject, sharedToUserObjectType);
			list.Add(item);
		}
		return list.ToArray();
	}

	internal Guid[] TrySendSharedWithInformation(SharedWithContext sharedWithContext, IRReference trackedItem)
	{
		IList<string> sharedToUserObjects = sharedWithContext.SharedToUserObjects;
		if (sharedToUserObjects == null || sharedToUserObjects.Count == 0)
		{
			ULS.SendTraceTag(23942602u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "No recipient is specified. Skip sending shared-with information.");
			return new Guid[0];
		}
		ULS.SendTraceTag(23942603u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Sending the shared-with messages for item [SiteId = '{0}', UniqueId = '{1}'].", trackedItem.RemoteItemSiteId, trackedItem.RemoteItemItemUniqueId);
		List<Guid> list = new List<Guid>();
		foreach (string item2 in sharedToUserObjects)
		{
			Guid item = SendSharedWithInformation(trackedItem, item2, sharedWithContext.SharedToUserObjectType);
			list.Add(item);
		}
		return list.ToArray();
	}

	private static void WriteUsageLog(uint tag, string comment, SPTrackedItemMessage trackedItemMessage, string messageId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("MessageId", trackedItemMessage.MessageId);
		dictionary.Add("SiteId", trackedItemMessage.Reference.RemoteItemSiteId);
		dictionary.Add("ItemUniqueId", trackedItemMessage.Reference.RemoteItemItemUniqueId);
		dictionary.Add("CrossFarmMessageId", messageId);
		SPReliabilityMonitorBase.WriteUsageTag(tag, comment, null, default(Guid), dictionary);
	}
}
