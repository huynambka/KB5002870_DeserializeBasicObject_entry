using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.TrackedItem;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BF9 RID: 7161
	internal class SPTrackedItemMessengerNew
	{
		// Token: 0x06011CAF RID: 72879 RVA: 0x006E1A44 File Offset: 0x006DFC44
		internal SPTrackedItemMessengerNew()
			: this(new SPTrackedItemCommunicationChannel())
		{
		}

		// Token: 0x06011CB0 RID: 72880 RVA: 0x006E1A51 File Offset: 0x006DFC51
		internal SPTrackedItemMessengerNew(SPTrackedItemCommunicationChannel channel)
		{
			this.channel = channel;
		}

		// Token: 0x06011CB1 RID: 72881 RVA: 0x006E1A60 File Offset: 0x006DFC60
		private Guid SendSharedWithInformation(IRReference trackedItem, string userObjectValue, UserObjectTypeEnum sharedToUserObjectType)
		{
			Guid guid2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPTrackedItemMessenger.SendSharedWithInformation", TaggingUtilities.ReserveTag(23130787U), TaggingUtilities.ReserveTag(23130816U), TaggingUtilities.ReserveTag(23130817U), SPLogType.Engagement, null))
			{
				Guid guid = Guid.Empty;
				try
				{
					SPTrackedItemMessage sptrackedItemMessage = new SPTrackedItemMessage(userObjectValue, SPTrackedItemMessage.MessageAction.Share, trackedItem, sharedToUserObjectType);
					guid = sptrackedItemMessage.MessageId;
					string text = this.channel.SendMessage(userObjectValue, sptrackedItemMessage.ToBytes(), sharedToUserObjectType);
					spreliabilityMonitor.Success(null);
					SPTrackedItemMessengerNew.WriteUsageLog(TaggingUtilities.ReserveTag(23130818U), "SendSharedWithMessage", sptrackedItemMessage, text);
					ULS.SendTraceTag(23130819U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Successfully enqueued the shared-with message with id {0}, MessageId: {1}", new object[] { sptrackedItemMessage.MessageId, text });
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(23130820U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Caught an exception while trying to send the cross-farm message. Error: {0}", new object[] { ex });
				}
				guid2 = guid;
			}
			return guid2;
		}

		// Token: 0x06011CB2 RID: 72882 RVA: 0x006E1B78 File Offset: 0x006DFD78
		internal Guid[] TrySendSharedWithInformation(IList<string> sharedToUserObjects, IRReference trackedItem, UserObjectTypeEnum sharedToUserObjectType)
		{
			if (sharedToUserObjects == null || sharedToUserObjects.Count == 0)
			{
				ULS.SendTraceTag(23130821U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "No recipient is specified. Skip sending shared-with information.");
				return new Guid[0];
			}
			ULS.SendTraceTag(23130822U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Sending the shared-with messages for item [SiteId = '{0}', UniqueId = '{1}'].", new object[] { trackedItem.RemoteItemSiteId, trackedItem.RemoteItemItemUniqueId });
			List<Guid> list = new List<Guid>();
			foreach (string text in sharedToUserObjects)
			{
				Guid guid = this.SendSharedWithInformation(trackedItem, text, sharedToUserObjectType);
				list.Add(guid);
			}
			return list.ToArray();
		}

		// Token: 0x06011CB3 RID: 72883 RVA: 0x006E1C40 File Offset: 0x006DFE40
		internal Guid[] TrySendSharedWithInformation(SharedWithContext sharedWithContext, IRReference trackedItem)
		{
			IList<string> sharedToUserObjects = sharedWithContext.SharedToUserObjects;
			if (sharedToUserObjects == null || sharedToUserObjects.Count == 0)
			{
				ULS.SendTraceTag(23942602U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "No recipient is specified. Skip sending shared-with information.");
				return new Guid[0];
			}
			ULS.SendTraceTag(23942603U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Sending the shared-with messages for item [SiteId = '{0}', UniqueId = '{1}'].", new object[] { trackedItem.RemoteItemSiteId, trackedItem.RemoteItemItemUniqueId });
			List<Guid> list = new List<Guid>();
			foreach (string text in sharedToUserObjects)
			{
				Guid guid = this.SendSharedWithInformation(trackedItem, text, sharedWithContext.SharedToUserObjectType);
				list.Add(guid);
			}
			return list.ToArray();
		}

		// Token: 0x06011CB4 RID: 72884 RVA: 0x006E1D18 File Offset: 0x006DFF18
		private static void WriteUsageLog(uint tag, string comment, SPTrackedItemMessage trackedItemMessage, string messageId)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("MessageId", trackedItemMessage.MessageId);
			dictionary.Add("SiteId", trackedItemMessage.Reference.RemoteItemSiteId);
			dictionary.Add("ItemUniqueId", trackedItemMessage.Reference.RemoteItemItemUniqueId);
			dictionary.Add("CrossFarmMessageId", messageId);
			SPReliabilityMonitorBase.WriteUsageTag(tag, comment, null, default(Guid), dictionary, null);
		}

		// Token: 0x0400BA5C RID: 47708
		private readonly SPTrackedItemCommunicationChannel channel;
	}
}
