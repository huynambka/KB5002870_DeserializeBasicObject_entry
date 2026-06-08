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

namespace Microsoft.SharePoint.Activities;

internal static class ClientActivityStreamHelper
{
	internal const int NoPurgeDays = 30;

	internal static readonly Guid EnableClientActivitiesDurablePartitionKillSwitch = new Guid("78036B37-0E76-4E28-9425-57E639513B94");

	internal static bool EnableClientActivitiesDurablePartition
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableClientActivitiesDurablePartition))
			{
				return !SPKillSwitch.IsActivated(EnableClientActivitiesDurablePartitionKillSwitch, "04/18/2018", "ClientActivityStreamHelper.EnableClientActivitiesDurablePartitionKillSwitch");
			}
			return false;
		}
	}

	internal static void Set(SPFile spFile, IList<ClientActivityForStore> activitiesForStore)
	{
		BinaryId dictionaryBinaryId = GetDictionaryBinaryId();
		using (new SPMonitoredScope("ClientActivityStreamHelper: Set", TraceSeverity.Medium))
		{
			try
			{
				CobaltStorage cobaltStorage = spFile.GetCobaltStorage();
				IObjectStorage objectStorage = null;
				objectStorage = ((!EnableClientActivitiesDurablePartition) ? cobaltStorage.GetObjectStorage(ScopePath.Preview) : cobaltStorage.GetObjectStorage(ScopePath.DurableMetadata));
				IExpiryDictionaryStorageObject expiryDictionaryStorageObject = null;
				using IObjectStorageUpdateTransaction objectStorageUpdateTransaction = objectStorage.CreateUpdateTransaction();
				expiryDictionaryStorageObject = objectStorage.GetStorageObjectEnsure<IExpiryDictionaryStorageObject>(dictionaryBinaryId);
				if (expiryDictionaryStorageObject == null)
				{
					throw new SPException("ClientActivityStreamHelper.Set: Invalid dictionary.");
				}
				DateTime dateTime = DateTime.MaxValue;
				foreach (ClientActivityForStore item in activitiesForStore)
				{
					DateTime internalTime = item.InternalTime;
					IStreamStorageObject streamStorageObject = objectStorage.CreateStorageObject<IStreamStorageObject>();
					streamStorageObject.Set(item.SerializedProperties);
					expiryDictionaryStorageObject.Add(GetObjectBinaryId(item.DeliveryId.ToString()), new ExpiryDictionaryValue(streamStorageObject, internalTime));
					dateTime = ((dateTime > internalTime) ? internalTime : dateTime);
				}
				DateTime removeIfOlder = dateTime.AddDays(-30.0);
				expiryDictionaryStorageObject.Purge(removeIfOlder);
				objectStorageUpdateTransaction.Commit();
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(35726987u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ClientActivityStreamHelper.Set: Duplicate activity on insertion. Skipped. Exception:{0}", ex);
				throw new SPDuplicateActivityException();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(35726988u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Set: Exception while adding activities to storage : {0}", ex2);
				throw ex2;
			}
		}
	}

	internal static JArray Get(SPFile spFile, string activityIdStart, DateTime activityTimeStart, bool direction, DateTime activityTimeEnd, int fetchLimit)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		BinaryId dictionaryBinaryId = GetDictionaryBinaryId();
		JArray result = new JArray();
		new List<ExpiryDictionaryValue>();
		using (new SPMonitoredScope("ClientActivityStreamHelper: Get", TraceSeverity.Medium))
		{
			try
			{
				CobaltStorage cobaltStorage = spFile.GetCobaltStorage();
				IObjectStorage objectStorage = null;
				objectStorage = ((!EnableClientActivitiesDurablePartition) ? cobaltStorage.GetObjectStorage(ScopePath.Preview) : cobaltStorage.GetObjectStorage(ScopePath.DurableMetadata));
				IExpiryDictionaryStorageObject storageObject = objectStorage.GetStorageObject<IExpiryDictionaryStorageObject>(dictionaryBinaryId);
				if (storageObject == null)
				{
					throw new SPException("ClientActivityStreamHelper.Get: Invalid dictionary.");
				}
				if (activityIdStart == ClientActivityAccessor.InvalidActivityId && activityTimeStart == ClientActivityAccessor.InvalidActivityTime)
				{
					ULS.SendTraceTag(35726989u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Initial values not set");
					throw new SPException("Could not obtain start token while retrieving activities.");
				}
				if (activityIdStart == ClientActivityAccessor.InvalidActivityId)
				{
					result = GetActivitiesFromDictionary(storageObject, activityTimeStart, direction, activityTimeEnd, fetchLimit);
				}
				else
				{
					BinaryId objectBinaryId = GetObjectBinaryId(activityIdStart);
					if (!storageObject.ContainsKey(objectBinaryId) || storageObject[objectBinaryId].Object == null || storageObject[objectBinaryId].Time != activityTimeStart)
					{
						ULS.SendTraceTag(35726990u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: incorrect start values");
						throw new SPException("Could not obtain start token while retrieving activities.");
					}
					result = GetActivitiesFromDictionary(storageObject, activityTimeStart, direction, activityTimeEnd, fetchLimit);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35726991u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Exception while retrieving activities from storage : {0}", ex);
				throw ex;
			}
		}
		return result;
	}

	private static JArray GetActivitiesFromDictionary(IExpiryDictionaryStorageObject dictionary, DateTime activityTimeStart, bool direction, DateTime activityTimeEnd, int fetchLimit)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00ee: Expected O, but got Unknown
		JArray val = new JArray();
		activityTimeStart = (direction ? activityTimeStart.AddMilliseconds(1.0) : activityTimeStart.AddMilliseconds(-1.0));
		IEnumerable<ExpiryDictionaryValue> enumerable = (direction ? dictionary.GetValuesAfter(activityTimeStart) : dictionary.GetValuesBefore(activityTimeStart));
		foreach (ExpiryDictionaryValue item in enumerable)
		{
			if ((direction && activityTimeEnd != ClientActivityAccessor.InvalidActivityTime && item.Time > activityTimeEnd) || (!direction && activityTimeEnd != ClientActivityAccessor.InvalidActivityTime && item.Time < activityTimeEnd) || ((JContainer)val).Count >= fetchLimit)
			{
				break;
			}
			string asString = ((IStreamStorageObject)item.Object).GetAsString();
			if (string.IsNullOrEmpty(asString))
			{
				ULS.SendTraceTag(35726992u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Invalid activity content");
				continue;
			}
			try
			{
				JObject val2 = JObject.Parse(asString);
				val.Add((JToken)(object)val2);
			}
			catch (JsonReaderException ex)
			{
				JsonReaderException ex2 = ex;
				ULS.SendTraceTag(35726993u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Error while parsing activity from storage content: {0}", ex2);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(35726994u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "ClientActivityStreamHelper.Get: Error when adding activity obtained from storage to result array: {0}", ex3);
			}
		}
		return val;
	}

	private static BinaryId GetObjectBinaryId(string id)
	{
		return new BinaryId(new ExtendedGuid($"{{{{{id}}},{3}}}"));
	}

	private static BinaryId GetDictionaryBinaryId()
	{
		return new BinaryId(new ExtendedGuid(string.Format("{{{{{0}}},{1}}}", "F29529FA-6D2F-477E-BCA9-FE84E251297D", 3)));
	}
}
