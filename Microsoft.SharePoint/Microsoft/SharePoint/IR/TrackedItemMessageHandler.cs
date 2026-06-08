using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.CrossFarm;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IR
{
	// Token: 0x02001BF6 RID: 7158
	internal abstract class TrackedItemMessageHandler : ICrossFarmMessageHandler
	{
		// Token: 0x170056DE RID: 22238
		// (get) Token: 0x06011C97 RID: 72855 RVA: 0x006E1044 File Offset: 0x006DF244
		string ICrossFarmMessageHandler.MessageType
		{
			get
			{
				return TrackedItemMessageHandler.MessageType;
			}
		}

		// Token: 0x170056DF RID: 22239
		// (get) Token: 0x06011C98 RID: 72856 RVA: 0x006E104B File Offset: 0x006DF24B
		SPOperationId ICrossFarmMessageHandler.MessageOperationId
		{
			get
			{
				return SPOperationId.CrossFarm_Handler_TrackedItem;
			}
		}

		// Token: 0x170056E0 RID: 22240
		// (get) Token: 0x06011C99 RID: 72857 RVA: 0x006E1052 File Offset: 0x006DF252
		SPOperationId ICrossFarmMessageHandler.MessageLatencyOperationId
		{
			get
			{
				return SPOperationId.CrossFarm_TimerJob_LatencyTrackedItem;
			}
		}

		// Token: 0x06011C9A RID: 72858 RVA: 0x006E105C File Offset: 0x006DF25C
		public bool ProcessMessage(string messageId, byte[] messageBytes)
		{
			ULS.SendTraceTag(20476051U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Begin processing SharedWith cross farm message Id: {0}.", new object[] { messageId });
			SPTrackedItemMessage sptrackedItemMessage = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPTrackedItemMessageHandler.UpdateTrackedItem", TaggingUtilities.ReserveTag(20476052U), TaggingUtilities.ReserveTag(20476053U), TaggingUtilities.ReserveTag(20476054U), SPLogType.Engagement, null))
			{
				try
				{
					sptrackedItemMessage = this.GetTrackedItemMessage(messageBytes);
					TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(20476058U), "Message Received", sptrackedItemMessage);
					if (!SPKillSwitch.IsActivated(ItemReferenceUtil.WriteToTrackedItemStorageProviderKillSwitch, "9/5/2017", "Switch to tracked item storage provider"))
					{
						if (string.IsNullOrEmpty(sptrackedItemMessage.RecipientValue))
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24663956U), "The recipient value is null or empty.", null);
							TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(22357727U), "The recipient value is null or empty.", sptrackedItemMessage);
							return true;
						}
						bool flag;
						string text = this.EnsureStorageSite(sptrackedItemMessage.RecipientValue, sptrackedItemMessage.RecipientType, out flag);
						if (!string.IsNullOrEmpty(text))
						{
							using (SPSite spsite = new SPSite(text))
							{
								if (!this.ValidateStorageSite(sptrackedItemMessage, spreliabilityMonitor, spsite, out flag))
								{
									return !flag;
								}
								this.UpdateTrackedItem(spsite.RootWeb, sptrackedItemMessage.Action, sptrackedItemMessage.Reference);
								TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(20476061U), "Message processed successfully", sptrackedItemMessage);
								spreliabilityMonitor.Success(null);
							}
							return true;
						}
						if (flag)
						{
							ULS.SendTraceTag(24663954U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Failed to get storage site Url due to temporary failure. Will retry later.");
							return false;
						}
						ULS.SendTraceTag(24663955U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Cannot find the storage site. Will drop the message.");
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21071127U), "Cannot find the storage site.", null);
						TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(22357728U), "Cannot find the storage site.", sptrackedItemMessage);
						return true;
					}
					else
					{
						if (string.IsNullOrEmpty(sptrackedItemMessage.RecipientLoginName))
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24663956U), "The login name for the recipient is null or empty.", null);
							TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(22357727U), "The login name for the recipient is null or empty.", sptrackedItemMessage);
							return true;
						}
						string text2 = sptrackedItemMessage.RecipientValue;
						if (string.IsNullOrEmpty(text2))
						{
							text2 = sptrackedItemMessage.RecipientLoginName;
						}
						string text3 = this.GetODBSiteUrl(text2, sptrackedItemMessage.RecipientType);
						if (string.IsNullOrEmpty(text3) && sptrackedItemMessage.RecipientType == UserObjectTypeEnum.LoginName)
						{
							ULS.SendTraceTag(24175310U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Can not find odbSiteUrl for {0} with type {1}, and switch to email type.", new object[] { text2, sptrackedItemMessage.RecipientType });
							text3 = this.GetODBSiteUrl(sptrackedItemMessage.RecipientValue, UserObjectTypeEnum.Email);
						}
						if (string.IsNullOrEmpty(text3))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21071127U), "Cannot find ODB site.", null);
							TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(22357728U), "Cannot find ODB site.", sptrackedItemMessage);
							return true;
						}
						using (SPSite spsite2 = new SPSite(text3))
						{
							if (spsite2.ReadLocked)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349059U), "The odbSite is ReadLocked.", null);
								TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349060U), "The odbSite is ReadLocked.", sptrackedItemMessage);
								return true;
							}
							if (spsite2.WriteLocked)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349061U), "The odbSite is WriteLocked.", null);
								TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349062U), "The odbSite is WriteLocked.", sptrackedItemMessage);
								return true;
							}
							if (spsite2.ContentDatabase.IsReadOnly)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349063U), "The ContentDatabase of odbSite is ReadOnly.", null);
								TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349064U), "The ContentDatabase of odbSite is ReadOnly.", sptrackedItemMessage);
								return true;
							}
							if (spsite2.IsOverQuota)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349065U), "The IsOverQuota of the odbSite is true.", null);
								TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349066U), "The IsOverQuota of the odbSite is true.", sptrackedItemMessage);
								return true;
							}
							if (spsite2.ResourceQuotaExceeded)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349067U), "The ResourceQuotaExceeded of the odbSite is true.", null);
								TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349068U), "The ResourceQuotaExceeded of the odbSite is true.", sptrackedItemMessage);
								return true;
							}
							if (!this.IsFlightEnabled(spsite2))
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21104464U), "Flight is not enabled for tenant.", null);
								TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(22069526U), "Flight is not enabled for tenant.", sptrackedItemMessage);
								return true;
							}
							this.UpdateTrackedItem(spsite2.RootWeb, sptrackedItemMessage.Action, sptrackedItemMessage.Reference);
							TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(20476061U), "Message processed successfully", sptrackedItemMessage);
							spreliabilityMonitor.Success(null);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21071128U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to process tracked item message. Error: {0}", new object[] { ex });
					SPException ex2 = ex as SPException;
					if (ex2 != null && ex2.ErrorCode == -2130575247)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23700937U), "The odb Site collection is locked.", null);
						TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23700938U), "The odb Site collection is locked.", sptrackedItemMessage);
						return true;
					}
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return true;
		}

		// Token: 0x06011C9B RID: 72859 RVA: 0x006E15D0 File Offset: 0x006DF7D0
		private bool ValidateStorageSite(SPTrackedItemMessage trackedItemMessage, SPReliabilityMonitor monitor, SPSite storageSite, out bool shouldRetryLater)
		{
			shouldRetryLater = false;
			if (storageSite.ReadLocked)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349059U), "The storage site is ReadLocked.", null);
				TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349060U), "The storage site is ReadLocked.", trackedItemMessage);
				return false;
			}
			if (storageSite.WriteLocked)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349061U), "The storage site is WriteLocked.", null);
				TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349062U), "The storage site is WriteLocked.", trackedItemMessage);
				return false;
			}
			if (storageSite.ContentDatabase.IsReadOnly)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349063U), "The ContentDatabase of storage site is ReadOnly.", null);
				TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349064U), "The ContentDatabase of storage site is ReadOnly.", trackedItemMessage);
				shouldRetryLater = true;
				return false;
			}
			if (storageSite.IsOverQuota)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349065U), "The IsOverQuota of the storage site is true.", null);
				TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349066U), "The IsOverQuota of the storage site is true.", trackedItemMessage);
				shouldRetryLater = true;
				return false;
			}
			if (storageSite.ResourceQuotaExceeded)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(23349067U), "The ResourceQuotaExceeded of the storage site is true.", null);
				TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(23349068U), "The ResourceQuotaExceeded of the storage site is true.", trackedItemMessage);
				shouldRetryLater = true;
				return false;
			}
			if (!this.IsFlightEnabled(storageSite))
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(21104464U), "Flight is not enabled for tenant.", null);
				TrackedItemMessageHandler.WriteUsageTag(TaggingUtilities.ReserveTag(22069526U), "Flight is not enabled for tenant.", trackedItemMessage);
				return false;
			}
			return true;
		}

		// Token: 0x06011C9C RID: 72860 RVA: 0x006E1734 File Offset: 0x006DF934
		private static void WriteUsageTag(uint tag, string devComment, SPTrackedItemMessage message)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("MessageId", message.MessageId);
			SPReliabilityMonitorBase.WriteUsageTag(tag, devComment, null, default(Guid), dictionary, null);
		}

		// Token: 0x06011C9D RID: 72861 RVA: 0x006E1770 File Offset: 0x006DF970
		private void UpdateTrackedItem(SPWeb targetWeb, SPTrackedItemMessage.MessageAction type, IRReference reference)
		{
			int num = 0;
			for (;;)
			{
				try
				{
					IRStorageManager storageManager = this.GetStorageManager(targetWeb);
					if (type == SPTrackedItemMessage.MessageAction.Share)
					{
						storageManager.ReferenceUpsert(reference);
						ULS.SendTraceTag(20476065U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The item '{0}' has been added successfully.", new object[] { reference.ReferenceId });
						break;
					}
					ULS.SendTraceTag(20476066U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Got a message with an unexpected Type: {0}. Skip.", new object[] { type });
					break;
				}
				catch (Exception ex)
				{
					if (num >= 5)
					{
						ULS.SendTraceTag(20476096U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to create or update a tracked item. Error: {0}", new object[] { ex });
						throw;
					}
					ULS.SendTraceTag(20476067U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to create or update a tracked item and will retry later. Error: {0}", new object[] { ex });
				}
				num++;
			}
		}

		// Token: 0x06011C9E RID: 72862
		protected abstract IRStorageManager GetStorageManager(SPWeb targetWeb);

		// Token: 0x06011C9F RID: 72863
		protected abstract string GetODBSiteUrl(string userObjectValue);

		// Token: 0x06011CA0 RID: 72864
		protected abstract string EnsureStorageSite(string userObjectValue, UserObjectTypeEnum userObjectType, out bool shouldRetryLater);

		// Token: 0x06011CA1 RID: 72865
		protected abstract string GetODBSiteUrl(string userObjectValue, UserObjectTypeEnum userObjectType);

		// Token: 0x06011CA2 RID: 72866
		protected abstract bool IsFlightEnabled(SPSite targetSite);

		// Token: 0x06011CA3 RID: 72867 RVA: 0x006E1864 File Offset: 0x006DFA64
		private SPTrackedItemMessage GetTrackedItemMessage(byte[] messageData)
		{
			SPTrackedItemMessage sptrackedItemMessage2;
			try
			{
				SPTrackedItemMessage sptrackedItemMessage = SPTrackedItemMessage.FromBytes(messageData);
				ULS.SendTraceTag(20476097U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "TrackedItemMessageHandler.GetTrackedItemMessage: Received message with id '{0}'.", new object[] { sptrackedItemMessage.MessageId });
				sptrackedItemMessage2 = sptrackedItemMessage;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20476098U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SharedWithMe cross farm message deserialization failed with {0}.", new object[] { ex.Message });
				throw;
			}
			return sptrackedItemMessage2;
		}

		// Token: 0x0400BA59 RID: 47705
		private const int MaxRetryCount = 5;

		// Token: 0x0400BA5A RID: 47706
		internal static string MessageType = "TrackedItem";
	}
}
