using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.CrossFarm
{
	// Token: 0x020006B9 RID: 1721
	internal static class SPCrossFarmMessenger
	{
		// Token: 0x06004383 RID: 17283 RVA: 0x00217550 File Offset: 0x00215750
		internal static string SendCrossFarmMessage(string userObjectId, string messageType, byte[] messagePayload, string targetSite = null, string messageId = null, UserObjectTypeEnum userObjectType = UserObjectTypeEnum.LoginName)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmMessenger.SendCrossFarmMessage", TaggingUtilities.ReserveTag(22426459U), TaggingUtilities.ReserveTag(22426460U), TaggingUtilities.ReserveTag(22426461U), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_Messenger, SPOperationId.CrossFarm_Messenger_SendCrossFarmMessage, SPLogType.Engagement, null))
			{
				if (string.IsNullOrEmpty(userObjectId))
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22426462U), "UserObjectId is NULL/Empty", null);
					ULS.SendTraceTag(22426463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserObjectId is NULL/Empty");
					throw new ArgumentNullException("userObjectId");
				}
				string text = ((targetSite != null) ? targetSite : SPContext.Current.Site.Url);
				if (string.IsNullOrEmpty(messageId))
				{
					messageId = Guid.NewGuid().ToString();
				}
				ULS.SendTraceTag(19539215U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin sending  CrossFarm message from Messenger for {0} {1} {2}", new object[] { messageType, text, messageId });
				try
				{
					SPCrossFarmMessagePayload spcrossFarmMessagePayload = new SPCrossFarmMessagePayload();
					spcrossFarmMessagePayload.Id = messageId;
					spcrossFarmMessagePayload.UserObjectId = userObjectId;
					spcrossFarmMessagePayload.UserObjectType = userObjectType;
					spcrossFarmMessagePayload.MessageType = messageType;
					spcrossFarmMessagePayload.MessageContent = messagePayload;
					spcrossFarmMessagePayload.MessageVersion = 0;
					spcrossFarmMessagePayload.CreatedDateTime = DateTime.UtcNow;
					spcrossFarmMessagePayload.Serialize();
					SPCrossFarmMessenger.EnqueueCrossFarmMessage(text, spcrossFarmMessagePayload);
					spreliabilityMonitor.Success(null);
					ULS.SendTraceTag(19539216U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Succceeded sending  CrossFarm message from Messenger for {0} {1}.", new object[] { messageType, messageId });
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(19539217U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "failed sending  CrossFarm message from Messenger with {0}.", new object[] { ex });
					throw;
				}
				text2 = messageId;
			}
			return text2;
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x0021773C File Offset: 0x0021593C
		internal static void AddCrossFarmMessage(string targetSiteUrl, SPCrossFarmMessagePayload messagePayload)
		{
			if (string.IsNullOrEmpty(targetSiteUrl))
			{
				targetSiteUrl = SPContext.Current.Site.Url;
			}
			ULS.SendTraceTag(25179140U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Adding cross-farm message {0} for site {1}.", new object[] { messagePayload.Id, targetSiteUrl });
			SPCrossFarmMessenger.EnqueueCrossFarmMessage(targetSiteUrl, messagePayload);
		}

		// Token: 0x06004385 RID: 17285 RVA: 0x0021784C File Offset: 0x00215A4C
		private static void EnqueueCrossFarmMessage(string targetSiteUrl, SPCrossFarmMessagePayload messagePayload)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmMessenger.EnqueCrossFarmMessage", TaggingUtilities.ReserveTag(23863394U), TaggingUtilities.ReserveTag(23863395U), TaggingUtilities.ReserveTag(23863424U), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_Messenger, SPOperationId.CrossFarm_Messenger_EnqueueCrossFarmMessage, SPLogType.Engagement, messagePayload.CustomInfoToLog()))
			{
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						byte[] array = messagePayload.Serialize();
						using (SPSite spsite = new SPSite(targetSiteUrl))
						{
							spsite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPCrossFarmJobDefinition.SPCrossFarmtWorkItemType, Guid.Empty, new Guid?(spsite.RootWeb.ID), spsite.ID, 0, false, new Guid?(Guid.Empty), new Guid?(Guid.Empty), spsite.RootWeb.CurrentUser.ID, array, messagePayload.MessageType, new Guid?(Guid.Empty), true, true);
						}
					});
					spreliabilityMonitor.Success(messagePayload.CustomInfoToLog());
					ULS.SendTraceTag(23863425U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Succceeded enqueued  CrossFarm message from Messenger for {0} {1}.", new object[] { messagePayload.MessageType, messagePayload.Id });
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, messagePayload.CustomInfoToLog());
					ULS.SendTraceTag(23863426U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "failed enqueing CrossFarm message from Messenger with {0}.", new object[] { ex });
					throw;
				}
			}
		}
	}
}
