using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR;

internal abstract class TrackedItemMessageHandler : ICrossFarmMessageHandler
{
	private const int MaxRetryCount = 5;

	internal static string MessageType = "TrackedItem";

	string ICrossFarmMessageHandler.MessageType => MessageType;

	SPOperationId ICrossFarmMessageHandler.MessageOperationId => SPOperationId.CrossFarm_Handler_TrackedItem;

	SPOperationId ICrossFarmMessageHandler.MessageLatencyOperationId => SPOperationId.CrossFarm_TimerJob_LatencyTrackedItem;

	public bool ProcessMessage(string messageId, byte[] messageBytes)
	{
		ULS.SendTraceTag(20476051u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin processing SharedWith cross farm message Id: {0}.", messageId);
		SPTrackedItemMessage sPTrackedItemMessage = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPTrackedItemMessageHandler.UpdateTrackedItem", TaggingUtilities.ReserveTag(20476052u), TaggingUtilities.ReserveTag(20476053u), TaggingUtilities.ReserveTag(20476054u)))
		{
			try
			{
				sPTrackedItemMessage = GetTrackedItemMessage(messageBytes);
				WriteUsageTag(TaggingUtilities.ReserveTag(20476058u), "Message Received", sPTrackedItemMessage);
				if (!SPKillSwitch.IsActivated(ItemReferenceUtil.WriteToTrackedItemStorageProviderKillSwitch, "9/5/2017", "Switch to tracked item storage provider"))
				{
					if (string.IsNullOrEmpty(sPTrackedItemMessage.RecipientValue))
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24663956u), "The recipient value is null or empty.");
						WriteUsageTag(TaggingUtilities.ReserveTag(22357727u), "The recipient value is null or empty.", sPTrackedItemMessage);
						return true;
					}
					bool shouldRetryLater;
					string text = EnsureStorageSite(sPTrackedItemMessage.RecipientValue, sPTrackedItemMessage.RecipientType, out shouldRetryLater);
					if (string.IsNullOrEmpty(text))
					{
						if (shouldRetryLater)
						{
							ULS.SendTraceTag(24663954u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failed to get storage site Url due to temporary failure. Will retry later.");
							return false;
						}
						ULS.SendTraceTag(24663955u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find the storage site. Will drop the message.");
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21071127u), "Cannot find the storage site.");
						WriteUsageTag(TaggingUtilities.ReserveTag(22357728u), "Cannot find the storage site.", sPTrackedItemMessage);
						return true;
					}
					using (SPSite sPSite = new SPSite(text))
					{
						if (!ValidateStorageSite(sPTrackedItemMessage, sPReliabilityMonitor, sPSite, out shouldRetryLater))
						{
							return !shouldRetryLater;
						}
						UpdateTrackedItem(sPSite.RootWeb, sPTrackedItemMessage.Action, sPTrackedItemMessage.Reference);
						WriteUsageTag(TaggingUtilities.ReserveTag(20476061u), "Message processed successfully", sPTrackedItemMessage);
						sPReliabilityMonitor.Success();
					}
					return true;
				}
				if (string.IsNullOrEmpty(sPTrackedItemMessage.RecipientLoginName))
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24663956u), "The login name for the recipient is null or empty.");
					WriteUsageTag(TaggingUtilities.ReserveTag(22357727u), "The login name for the recipient is null or empty.", sPTrackedItemMessage);
					return true;
				}
				string text2 = sPTrackedItemMessage.RecipientValue;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = sPTrackedItemMessage.RecipientLoginName;
				}
				string oDBSiteUrl = GetODBSiteUrl(text2, sPTrackedItemMessage.RecipientType);
				if (string.IsNullOrEmpty(oDBSiteUrl) && sPTrackedItemMessage.RecipientType == UserObjectTypeEnum.LoginName)
				{
					ULS.SendTraceTag(24175310u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can not find odbSiteUrl for {0} with type {1}, and switch to email type.", text2, sPTrackedItemMessage.RecipientType);
					oDBSiteUrl = GetODBSiteUrl(sPTrackedItemMessage.RecipientValue, UserObjectTypeEnum.Email);
				}
				if (string.IsNullOrEmpty(oDBSiteUrl))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21071127u), "Cannot find ODB site.");
					WriteUsageTag(TaggingUtilities.ReserveTag(22357728u), "Cannot find ODB site.", sPTrackedItemMessage);
					return true;
				}
				using SPSite sPSite2 = new SPSite(oDBSiteUrl);
				if (sPSite2.ReadLocked)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349059u), "The odbSite is ReadLocked.");
					WriteUsageTag(TaggingUtilities.ReserveTag(23349060u), "The odbSite is ReadLocked.", sPTrackedItemMessage);
					return true;
				}
				if (sPSite2.WriteLocked)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349061u), "The odbSite is WriteLocked.");
					WriteUsageTag(TaggingUtilities.ReserveTag(23349062u), "The odbSite is WriteLocked.", sPTrackedItemMessage);
					return true;
				}
				if (sPSite2.ContentDatabase.IsReadOnly)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349063u), "The ContentDatabase of odbSite is ReadOnly.");
					WriteUsageTag(TaggingUtilities.ReserveTag(23349064u), "The ContentDatabase of odbSite is ReadOnly.", sPTrackedItemMessage);
					return true;
				}
				if (sPSite2.IsOverQuota)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349065u), "The IsOverQuota of the odbSite is true.");
					WriteUsageTag(TaggingUtilities.ReserveTag(23349066u), "The IsOverQuota of the odbSite is true.", sPTrackedItemMessage);
					return true;
				}
				if (sPSite2.ResourceQuotaExceeded)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349067u), "The ResourceQuotaExceeded of the odbSite is true.");
					WriteUsageTag(TaggingUtilities.ReserveTag(23349068u), "The ResourceQuotaExceeded of the odbSite is true.", sPTrackedItemMessage);
					return true;
				}
				if (!IsFlightEnabled(sPSite2))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21104464u), "Flight is not enabled for tenant.");
					WriteUsageTag(TaggingUtilities.ReserveTag(22069526u), "Flight is not enabled for tenant.", sPTrackedItemMessage);
					return true;
				}
				UpdateTrackedItem(sPSite2.RootWeb, sPTrackedItemMessage.Action, sPTrackedItemMessage.Reference);
				WriteUsageTag(TaggingUtilities.ReserveTag(20476061u), "Message processed successfully", sPTrackedItemMessage);
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21071128u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to process tracked item message. Error: {0}", ex);
				if (ex is SPException { ErrorCode: -2130575247 })
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23700937u), "The odb Site collection is locked.");
					WriteUsageTag(TaggingUtilities.ReserveTag(23700938u), "The odb Site collection is locked.", sPTrackedItemMessage);
					return true;
				}
				sPReliabilityMonitor.UnexpectedFailure(ex);
				throw;
			}
		}
		return true;
	}

	private bool ValidateStorageSite(SPTrackedItemMessage trackedItemMessage, SPReliabilityMonitor monitor, SPSite storageSite, out bool shouldRetryLater)
	{
		shouldRetryLater = false;
		if (storageSite.ReadLocked)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349059u), "The storage site is ReadLocked.");
			WriteUsageTag(TaggingUtilities.ReserveTag(23349060u), "The storage site is ReadLocked.", trackedItemMessage);
			return false;
		}
		if (storageSite.WriteLocked)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349061u), "The storage site is WriteLocked.");
			WriteUsageTag(TaggingUtilities.ReserveTag(23349062u), "The storage site is WriteLocked.", trackedItemMessage);
			return false;
		}
		if (storageSite.ContentDatabase.IsReadOnly)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349063u), "The ContentDatabase of storage site is ReadOnly.");
			WriteUsageTag(TaggingUtilities.ReserveTag(23349064u), "The ContentDatabase of storage site is ReadOnly.", trackedItemMessage);
			shouldRetryLater = true;
			return false;
		}
		if (storageSite.IsOverQuota)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349065u), "The IsOverQuota of the storage site is true.");
			WriteUsageTag(TaggingUtilities.ReserveTag(23349066u), "The IsOverQuota of the storage site is true.", trackedItemMessage);
			shouldRetryLater = true;
			return false;
		}
		if (storageSite.ResourceQuotaExceeded)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349067u), "The ResourceQuotaExceeded of the storage site is true.");
			WriteUsageTag(TaggingUtilities.ReserveTag(23349068u), "The ResourceQuotaExceeded of the storage site is true.", trackedItemMessage);
			shouldRetryLater = true;
			return false;
		}
		if (!IsFlightEnabled(storageSite))
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(21104464u), "Flight is not enabled for tenant.");
			WriteUsageTag(TaggingUtilities.ReserveTag(22069526u), "Flight is not enabled for tenant.", trackedItemMessage);
			return false;
		}
		return true;
	}

	private static void WriteUsageTag(uint tag, string devComment, SPTrackedItemMessage message)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("MessageId", message.MessageId);
		SPReliabilityMonitorBase.WriteUsageTag(tag, devComment, null, default(Guid), dictionary);
	}

	private void UpdateTrackedItem(SPWeb targetWeb, SPTrackedItemMessage.MessageAction type, IRReference reference)
	{
		int num = 0;
		while (true)
		{
			try
			{
				IRStorageManager storageManager = GetStorageManager(targetWeb);
				if (type == SPTrackedItemMessage.MessageAction.Share)
				{
					storageManager.ReferenceUpsert(reference);
					ULS.SendTraceTag(20476065u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The item '{0}' has been added successfully.", reference.ReferenceId);
				}
				else
				{
					ULS.SendTraceTag(20476066u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Got a message with an unexpected Type: {0}. Skip.", type);
				}
				break;
			}
			catch (Exception ex)
			{
				if (num >= 5)
				{
					ULS.SendTraceTag(20476096u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to create or update a tracked item. Error: {0}", ex);
					throw;
				}
				ULS.SendTraceTag(20476067u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to create or update a tracked item and will retry later. Error: {0}", ex);
			}
			num++;
		}
	}

	protected abstract IRStorageManager GetStorageManager(SPWeb targetWeb);

	protected abstract string GetODBSiteUrl(string userObjectValue);

	protected abstract string EnsureStorageSite(string userObjectValue, UserObjectTypeEnum userObjectType, out bool shouldRetryLater);

	protected abstract string GetODBSiteUrl(string userObjectValue, UserObjectTypeEnum userObjectType);

	protected abstract bool IsFlightEnabled(SPSite targetSite);

	private SPTrackedItemMessage GetTrackedItemMessage(byte[] messageData)
	{
		try
		{
			SPTrackedItemMessage sPTrackedItemMessage = SPTrackedItemMessage.FromBytes(messageData);
			ULS.SendTraceTag(20476097u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "TrackedItemMessageHandler.GetTrackedItemMessage: Received message with id '{0}'.", sPTrackedItemMessage.MessageId);
			return sPTrackedItemMessage;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20476098u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SharedWithMe cross farm message deserialization failed with {0}.", ex.Message);
			throw;
		}
	}
}
