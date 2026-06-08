using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.CrossFarm;

internal static class SPCrossFarmMessenger
{
	internal static string SendCrossFarmMessage(string userObjectId, string messageType, byte[] messagePayload, string targetSite = null, string messageId = null, UserObjectTypeEnum userObjectType = UserObjectTypeEnum.LoginName)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmMessenger.SendCrossFarmMessage", TaggingUtilities.ReserveTag(22426459u), TaggingUtilities.ReserveTag(22426460u), TaggingUtilities.ReserveTag(22426461u), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_Messenger, SPOperationId.CrossFarm_Messenger_SendCrossFarmMessage);
		if (string.IsNullOrEmpty(userObjectId))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22426462u), "UserObjectId is NULL/Empty");
			ULS.SendTraceTag(22426463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "UserObjectId is NULL/Empty");
			throw new ArgumentNullException("userObjectId");
		}
		string text = ((targetSite != null) ? targetSite : SPContext.Current.Site.Url);
		if (string.IsNullOrEmpty(messageId))
		{
			messageId = Guid.NewGuid().ToString();
		}
		ULS.SendTraceTag(19539215u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin sending  CrossFarm message from Messenger for {0} {1} {2}", messageType, text, messageId);
		try
		{
			SPCrossFarmMessagePayload sPCrossFarmMessagePayload = new SPCrossFarmMessagePayload();
			sPCrossFarmMessagePayload.Id = messageId;
			sPCrossFarmMessagePayload.UserObjectId = userObjectId;
			sPCrossFarmMessagePayload.UserObjectType = userObjectType;
			sPCrossFarmMessagePayload.MessageType = messageType;
			sPCrossFarmMessagePayload.MessageContent = messagePayload;
			sPCrossFarmMessagePayload.MessageVersion = 0;
			sPCrossFarmMessagePayload.CreatedDateTime = DateTime.UtcNow;
			sPCrossFarmMessagePayload.Serialize();
			EnqueueCrossFarmMessage(text, sPCrossFarmMessagePayload);
			sPReliabilityMonitor.Success();
			ULS.SendTraceTag(19539216u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Succceeded sending  CrossFarm message from Messenger for {0} {1}.", messageType, messageId);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			ULS.SendTraceTag(19539217u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "failed sending  CrossFarm message from Messenger with {0}.", ex);
			throw;
		}
		return messageId;
	}

	internal static void AddCrossFarmMessage(string targetSiteUrl, SPCrossFarmMessagePayload messagePayload)
	{
		if (string.IsNullOrEmpty(targetSiteUrl))
		{
			targetSiteUrl = SPContext.Current.Site.Url;
		}
		ULS.SendTraceTag(25179140u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Adding cross-farm message {0} for site {1}.", messagePayload.Id, targetSiteUrl);
		EnqueueCrossFarmMessage(targetSiteUrl, messagePayload);
	}

	private static void EnqueueCrossFarmMessage(string targetSiteUrl, SPCrossFarmMessagePayload messagePayload)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPCrossFarmMessenger.EnqueCrossFarmMessage", TaggingUtilities.ReserveTag(23863394u), TaggingUtilities.ReserveTag(23863395u), TaggingUtilities.ReserveTag(23863424u), SPComponentId.CrossFarm, SPFeatureId.CrossFarm_Messenger, SPOperationId.CrossFarm_Messenger_EnqueueCrossFarmMessage, SPLogType.Engagement, messagePayload.CustomInfoToLog());
		try
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				byte[] rgbBinaryPayload = messagePayload.Serialize();
				using SPSite sPSite = new SPSite(targetSiteUrl);
				sPSite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPCrossFarmJobDefinition.SPCrossFarmtWorkItemType, Guid.Empty, sPSite.RootWeb.ID, sPSite.ID, 0, fSetWebId: false, Guid.Empty, Guid.Empty, sPSite.RootWeb.CurrentUser.ID, rgbBinaryPayload, messagePayload.MessageType, Guid.Empty, useExponentialRetryBackOff: true, noAdminCheck: true);
			});
			sPReliabilityMonitor.Success(messagePayload.CustomInfoToLog());
			ULS.SendTraceTag(23863425u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Succceeded enqueued  CrossFarm message from Messenger for {0} {1}.", messagePayload.MessageType, messagePayload.Id);
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex, messagePayload.CustomInfoToLog());
			ULS.SendTraceTag(23863426u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "failed enqueing CrossFarm message from Messenger with {0}.", ex);
			throw;
		}
	}
}
