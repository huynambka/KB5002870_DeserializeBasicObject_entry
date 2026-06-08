using System;
using System.Collections.Generic;
using Cobalt;
using Cobalt.Base;
using Cobalt.StreamStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001FE RID: 510
	internal static class ClientActivityStreamHelper
	{
		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x001C4EB9 File Offset: 0x001C30B9
		internal static bool EnableClientActivitiesDurablePartition
		{
			get
			{
				return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableClientActivitiesDurablePartition) && !SPKillSwitch.IsActivated(ClientActivityStreamHelper.EnableClientActivitiesDurablePartitionKillSwitch, "04/18/2018", "ClientActivityStreamHelper.EnableClientActivitiesDurablePartitionKillSwitch");
			}
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x001C4EEC File Offset: 0x001C30EC
		internal static void Set(SPFile spFile, IList<ClientActivityForStore> activitiesForStore)
		{
			BinaryId dictionaryBinaryId = ClientActivityStreamHelper.GetDictionaryBinaryId();
			using (new SPMonitoredScope("ClientActivityStreamHelper: Set", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					CobaltStorage cobaltStorage = spFile.GetCobaltStorage();
					IObjectStorage objectStorage;
					if (ClientActivityStreamHelper.EnableClientActivitiesDurablePartition)
					{
						objectStorage = cobaltStorage.GetObjectStorage(ScopePath.DurableMetadata);
					}
					else
					{
						objectStorage = cobaltStorage.GetObjectStorage(ScopePath.Preview);
					}
					IExpiryDictionaryStorageObject expiryDictionaryStorageObject = null;
					using (IObjectStorageUpdateTransaction objectStorageUpdateTransaction = objectStorage.CreateUpdateTransaction())
					{
						expiryDictionaryStorageObject = objectStorage.GetStorageObjectEnsure<IExpiryDictionaryStorageObject>(dictionaryBinaryId);
						if (expiryDictionaryStorageObject == null)
						{
							throw new SPException("ClientActivityStreamHelper.Set: Invalid dictionary.");
						}
						DateTime dateTime = DateTime.MaxValue;
						foreach (ClientActivityForStore clientActivityForStore in activitiesForStore)
						{
							DateTime internalTime = clientActivityForStore.InternalTime;
							IStreamStorageObject streamStorageObject = objectStorage.CreateStorageObject<IStreamStorageObject>();
							streamStorageObject.Set(clientActivityForStore.SerializedProperties, null);
							expiryDictionaryStorageObject.Add(ClientActivityStreamHelper.GetObjectBinaryId(clientActivityForStore.DeliveryId.ToString()), new ExpiryDictionaryValue(streamStorageObject, internalTime));
							dateTime = ((dateTime > internalTime) ? internalTime : dateTime);
						}
						DateTime dateTime2 = dateTime.AddDays(-30.0);
						expiryDictionaryStorageObject.Purge(dateTime2);
						objectStorageUpdateTransaction.Commit();
					}
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(35726987U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ClientActivityStreamHelper.Set: Duplicate activity on insertion. Skipped. Exception:{0}", new object[] { ex });
					throw new SPDuplicateActivityException();
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(35726988U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Set: Exception while adding activities to storage : {0}", new object[] { ex2 });
					throw ex2;
				}
			}
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x001C5100 File Offset: 0x001C3300
		internal static JArray Get(SPFile spFile, string activityIdStart, DateTime activityTimeStart, bool direction, DateTime activityTimeEnd, int fetchLimit)
		{
			BinaryId dictionaryBinaryId = ClientActivityStreamHelper.GetDictionaryBinaryId();
			JArray jarray = new JArray();
			new List<ExpiryDictionaryValue>();
			using (new SPMonitoredScope("ClientActivityStreamHelper: Get", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					CobaltStorage cobaltStorage = spFile.GetCobaltStorage();
					IObjectStorage objectStorage;
					if (ClientActivityStreamHelper.EnableClientActivitiesDurablePartition)
					{
						objectStorage = cobaltStorage.GetObjectStorage(ScopePath.DurableMetadata);
					}
					else
					{
						objectStorage = cobaltStorage.GetObjectStorage(ScopePath.Preview);
					}
					IExpiryDictionaryStorageObject storageObject = objectStorage.GetStorageObject<IExpiryDictionaryStorageObject>(dictionaryBinaryId, false);
					if (storageObject == null)
					{
						throw new SPException("ClientActivityStreamHelper.Get: Invalid dictionary.");
					}
					if (activityIdStart == ClientActivityAccessor.InvalidActivityId && activityTimeStart == ClientActivityAccessor.InvalidActivityTime)
					{
						ULS.SendTraceTag(35726989U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Initial values not set");
						throw new SPException("Could not obtain start token while retrieving activities.");
					}
					if (activityIdStart == ClientActivityAccessor.InvalidActivityId)
					{
						jarray = ClientActivityStreamHelper.GetActivitiesFromDictionary(storageObject, activityTimeStart, direction, activityTimeEnd, fetchLimit);
					}
					else
					{
						BinaryId objectBinaryId = ClientActivityStreamHelper.GetObjectBinaryId(activityIdStart);
						if (!storageObject.ContainsKey(objectBinaryId) || storageObject[objectBinaryId].Object == null || storageObject[objectBinaryId].Time != activityTimeStart)
						{
							ULS.SendTraceTag(35726990U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: incorrect start values");
							throw new SPException("Could not obtain start token while retrieving activities.");
						}
						jarray = ClientActivityStreamHelper.GetActivitiesFromDictionary(storageObject, activityTimeStart, direction, activityTimeEnd, fetchLimit);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35726991U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Exception while retrieving activities from storage : {0}", new object[] { ex });
					throw ex;
				}
			}
			return jarray;
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x001C52A8 File Offset: 0x001C34A8
		private static JArray GetActivitiesFromDictionary(IExpiryDictionaryStorageObject dictionary, DateTime activityTimeStart, bool direction, DateTime activityTimeEnd, int fetchLimit)
		{
			JArray jarray = new JArray();
			activityTimeStart = (direction ? activityTimeStart.AddMilliseconds(1.0) : activityTimeStart.AddMilliseconds(-1.0));
			IEnumerable<ExpiryDictionaryValue> enumerable = (direction ? dictionary.GetValuesAfter(activityTimeStart) : dictionary.GetValuesBefore(activityTimeStart));
			foreach (ExpiryDictionaryValue expiryDictionaryValue in enumerable)
			{
				if ((direction && activityTimeEnd != ClientActivityAccessor.InvalidActivityTime && expiryDictionaryValue.Time > activityTimeEnd) || (!direction && activityTimeEnd != ClientActivityAccessor.InvalidActivityTime && expiryDictionaryValue.Time < activityTimeEnd) || jarray.Count >= fetchLimit)
				{
					break;
				}
				string asString = ((IStreamStorageObject)expiryDictionaryValue.Object).GetAsString(null);
				if (string.IsNullOrEmpty(asString))
				{
					ULS.SendTraceTag(35726992U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Invalid activity content");
				}
				else
				{
					try
					{
						JObject jobject = JObject.Parse(asString);
						jarray.Add(jobject);
					}
					catch (JsonReaderException ex)
					{
						ULS.SendTraceTag(35726993U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Error while parsing activity from storage content: {0}", new object[] { ex });
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(35726994U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Error when adding activity obtained from storage to result array: {0}", new object[] { ex2 });
					}
				}
			}
			return jarray;
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x001C545C File Offset: 0x001C365C
		private static BinaryId GetObjectBinaryId(string id)
		{
			return new BinaryId(new ExtendedGuid(string.Format("{{{{{0}}},{1}}}", id, 3)));
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x001C5479 File Offset: 0x001C3679
		private static BinaryId GetDictionaryBinaryId()
		{
			return new BinaryId(new ExtendedGuid(string.Format("{{{{{0}}},{1}}}", "F29529FA-6D2F-477E-BCA9-FE84E251297D", 3)));
		}

		// Token: 0x04001373 RID: 4979
		internal const int NoPurgeDays = 30;

		// Token: 0x04001374 RID: 4980
		internal static readonly Guid EnableClientActivitiesDurablePartitionKillSwitch = new Guid("78036B37-0E76-4E28-9425-57E639513B94");
	}
}
