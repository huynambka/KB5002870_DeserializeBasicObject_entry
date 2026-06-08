using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities;

internal static class SPActivityController
{
	internal delegate ActivityCreationAttributes StoragePersist(ActivityResource resource, SPActivityClient activity);

	internal delegate ActivityCreationAttributes StorageBatchPersist(ActivityResource resource, List<ActivityForStore> activitiesForStore);

	internal class SPActivityControllerSettings
	{
		public IActivityStorage Storage;

		public bool PipelineEnabled;

		public bool NotificationEnabled;

		public StoragePersist PersistActivity;

		public StorageBatchPersist PersistActivities;
	}

	private static Dictionary<SPActivityType, SPActivityProcessorBase> activityProcessors = new Dictionary<SPActivityType, SPActivityProcessorBase>
	{
		{
			SPActivityType.AddComment,
			new CommentActivityProcessor()
		},
		{
			SPActivityType.AddAtMention,
			new MentionActivityProcessor()
		},
		{
			SPActivityType.Share,
			new SharingActivityProcessor()
		},
		{
			SPActivityType.AddCommentOnItem,
			new CommentOnItemActivityProcessor()
		},
		{
			SPActivityType.AddRevisionSet,
			new RevisionSetActivityProcessor()
		}
	};

	internal static readonly Guid EnableClientActivitiesStorageKillSwitch = new Guid("F6B7012A-815E-478C-A2AE-518C84F63402");

	internal static bool EnableClientActivitiesStorage => !SPKillSwitch.IsActivated(EnableClientActivitiesStorageKillSwitch, "01/27/2018", "SPActivityAccessor.EnableClientActivitiesStorageKillSwitch");

	private static bool EnableAddClientActivities
	{
		get
		{
			if (EnableClientActivitiesStorage && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileAddClientActivities))
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableClientActivitiesStorage);
			}
			return false;
		}
	}

	private static SPActivityControllerSettings GetSettings()
	{
		SPActivityControllerSettings sPActivityControllerSettings = new SPActivityControllerSettings();
		sPActivityControllerSettings.Storage = new AttributesActivityStorage();
		sPActivityControllerSettings.PipelineEnabled = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ControllerAddActivitiesToPipeline);
		sPActivityControllerSettings.NotificationEnabled = true;
		sPActivityControllerSettings.PersistActivity = AttributesActivityStorage.PersistActivityResource;
		sPActivityControllerSettings.PersistActivities = AttributesActivityStorage.PersistActivitiesResource;
		return sPActivityControllerSettings;
	}

	internal static SPActivityProcessorBase GetProcessorForType(SPActivityType activityType)
	{
		if (activityProcessors.ContainsKey(activityType))
		{
			return activityProcessors[activityType];
		}
		return null;
	}

	internal static IEnumerable<SPActivityResponse> ProcessActivities(IEnumerable<SPActivityRequest> requests, SPListItem spListItem)
	{
		List<SPActivityObject> list = new List<SPActivityObject>();
		foreach (SPActivityRequest request in requests)
		{
			list.Add(SPActivityObjectFactory.CreateSPActivityObject(request, spListItem));
		}
		return ProcessActivities(list);
	}

	internal static IEnumerable<SPActivityResponse> ProcessActivities(IEnumerable<SPActivityRequest> requests, ActivityResource resource, ISPActivityUser user)
	{
		List<SPActivityObject> list = new List<SPActivityObject>();
		foreach (SPActivityRequest request in requests)
		{
			list.Add(SPActivityObjectFactory.CreateSPActivityObject(request, resource, user));
		}
		return ProcessActivities(list);
	}

	internal static IEnumerable<SPActivityResponse> ProcessActivities(JToken jsonActivities, SPListItem spListItem)
	{
		List<SPActivityObject> list = new List<SPActivityObject>();
		foreach (JToken item in (IEnumerable<JToken>)jsonActivities)
		{
			list.Add(SPActivityObjectFactory.CreateSPActivityObject(item, spListItem));
		}
		return ProcessActivities(list);
	}

	internal static void ProcessActivity(SPActivityObject activityObj)
	{
		List<SPActivityObject> list = new List<SPActivityObject>();
		list.Add(activityObj);
		ProcessActivities(list);
	}

	internal static IEnumerable<SPActivityResponse> ProcessActivities(IEnumerable<SPActivityObject> activityObjs)
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		List<SPActivityResponse> list = new List<SPActivityResponse>();
		List<string> list2 = new List<string>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		SPActivityControllerSettings sPActivityControllerSettings = null;
		sPActivityControllerSettings = GetSettings();
		IActivityStorage storage = sPActivityControllerSettings.Storage;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPActivityController.ProcessActivities", TaggingUtilities.ReserveTag(22411407u), TaggingUtilities.ReserveTag(22411408u), TaggingUtilities.ReserveTag(22411409u));
		foreach (SPActivityObject activityObj in activityObjs)
		{
			string text = null;
			SPActivityResponse.SPActivityResponseStatus status = SPActivityResponse.SPActivityResponseStatus.BadRequest;
			new SPActivityResponse();
			using (SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("SPActivityController.ProcessActivities.Persist", TaggingUtilities.ReserveTag(22411410u), TaggingUtilities.ReserveTag(22411411u), TaggingUtilities.ReserveTag(22411412u)))
			{
				List<IncomingRequestQosEvent> list3 = CreateMonitorsForActivityType(activityObj);
				num++;
				bool flag = false;
				if (activityObj.UnkownType)
				{
					if (!activityObj.IsClientActivityWithOldSchema && EnableAddClientActivities)
					{
						sPReliabilityMonitor2.Success();
						continue;
					}
					status = SPActivityResponse.SPActivityResponseStatus.ActivityNotFound;
					list.Add(SetSPActivityResponse(status, activityObj.RequestId, text));
					sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(22688646u), "Attempted to insert activity with unknown activity type.");
					Guid guid = Guid.Empty;
					if (SPContext.Current != null && SPContext.Current.SiteSubscription != null && SPContext.Current.SiteSubscription.Id != null)
					{
						guid = SPContext.Current.SiteSubscription.Id;
					}
					IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.SPActivities_Persist), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.SPActivities), NullableEnum.op_Implicit((Enum)SPActivityType.Unknown), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)null), true, SPUserEngagement.GetUserKey(), guid, ULS.CorrelationGet());
					((QosEventBase)val).SetResult((QosErrorType)1, "unknownActivityType", 0, "Attempted to insert activity with unknown activity type.");
					SPLogger.LogEvent(val, SPLogLevel.Information, "ProcessActivities", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Activities\\SPActivityController.cs", 207);
					num2++;
					continue;
				}
				try
				{
					SPActivityClient sPActivityClient = new SPActivityClient(storeFlag: true);
					SPActivityProcessorBase.SetCommonActivityClientProps(activityObj, sPActivityClient);
					status = SPActivityResponse.SPActivityResponseStatus.InternalError;
					foreach (SPActivityType activityType in activityObj.ActivityTypes)
					{
						SPActivityProcessorBase sPActivityProcessorBase = activityProcessors[activityType];
						sPActivityProcessorBase.Validate(activityObj);
						flag = true;
						sPActivityProcessorBase.SetActivityClientProps(activityObj, sPActivityClient);
					}
					if (EnableAddClientActivities && activityObj.IsClientActivity && !activityObj.IsSPActivity && !activityObj.ShouldNotRecord)
					{
						sPReliabilityMonitor2.Success();
						continue;
					}
					if (!activityObj.ShouldNotRecord)
					{
						if (sPActivityControllerSettings != null && sPActivityControllerSettings.PersistActivity != null)
						{
							activityObj.ActivityCreationAttributes = sPActivityControllerSettings.PersistActivity(activityObj.Resource, sPActivityClient);
						}
						else
						{
							activityObj.ActivityCreationAttributes = storage.PersistActivity(activityObj.File, sPActivityClient);
						}
						text = activityObj.ActivityCreationAttributes.ActivityId;
						ULS.SendTraceTag(22950916u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPActivityController.ProcessActivities: Persisted activityId: {0}", text);
						if (sPActivityControllerSettings != null && sPActivityControllerSettings.PipelineEnabled && activityObj.ActivityCreationAttributes.CreationResult == ActivityCreationResult.Created)
						{
							using SPReliabilityMonitor sPReliabilityMonitor3 = new SPReliabilityMonitor("SPActivityController Send To Pipeline", TaggingUtilities.ReserveTag(23627673u), TaggingUtilities.ReserveTag(23627674u), TaggingUtilities.ReserveTag(23627675u), SPComponentId.SPActivities, SPScenarioId.SharePoint, SPOperationId.SPActivities_PipelineWriteActivity);
							if (SPActivityPipeline.WriteActivity(activityObj, activityObj.Resource))
							{
								sPReliabilityMonitor3.Success();
							}
						}
					}
					else if (activityObj.ActivityCreationAttributes == null)
					{
						activityObj.ActivityCreationAttributes = new ActivityCreationAttributes
						{
							CreationResult = ActivityCreationResult.Skipped
						};
					}
					status = SPActivityResponse.SPActivityResponseStatus.Success;
					sPReliabilityMonitor2.Success();
					foreach (IncomingRequestQosEvent item in list3)
					{
						((QosEventBase)item).SetResult((QosErrorType)0, "success", 0, (string)null);
						SPLogger.LogEvent(item, SPLogLevel.Information, "ProcessActivities", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Activities\\SPActivityController.cs", 290);
					}
				}
				catch (Exception ex)
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (!flag)
					{
						stringBuilder.Append("Activity validation failed due to ");
						stringBuilder.Append(ex.Message);
						string text2 = stringBuilder.ToString();
						sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(22411413u), text2);
						foreach (IncomingRequestQosEvent item2 in list3)
						{
							((QosEventBase)item2).SetResult((QosErrorType)1, "activityValidationFail", 0, text2);
							SPLogger.LogEvent(item2, SPLogLevel.Information, "ProcessActivities", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Activities\\SPActivityController.cs", 307);
						}
						if (!list2.Contains(activityObj.RequestId))
						{
							list2.Add(activityObj.RequestId);
						}
					}
					ULS.SendTraceTag(22411414u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to persist activity. Exception {0}", ex);
					num2++;
				}
			}
			list.Add(SetSPActivityResponse(status, activityObj.RequestId, text));
		}
		if (EnableAddClientActivities)
		{
			List<ActivityForStore> list4 = BuildActivitiesForStoreSet(activityObjs, list2);
			if (list4.Count == 0)
			{
				ULS.SendTraceTag(35726998u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPActivityController.ProcessActivities: Empty set to store in client activities storage");
			}
			else
			{
				PersistClientActivities(activityObjs.ElementAt(0).Resource, sPActivityControllerSettings, list2, list4, list);
			}
		}
		foreach (SPActivityObject activityObj2 in activityObjs)
		{
			if (activityObj2.ActivityCreationAttributes == null || activityObj2.ActivityCreationAttributes.CreationResult != ActivityCreationResult.Created)
			{
				continue;
			}
			foreach (SPActivityType activityType2 in activityObj2.ActivityTypes)
			{
				try
				{
					SPActivityProcessorBase sPActivityProcessorBase2 = activityProcessors[activityType2];
					if (sPActivityProcessorBase2 != null && !activityObj2.IsNotified && !sPActivityProcessorBase2.SkipNotification(activityObj2))
					{
						new ActivityNotificationService().Notify(activityObj2, activityObj2.Resource);
						activityObj2.IsNotified = true;
					}
					else
					{
						num3++;
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(22411415u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Send notification failed due to exception {0}", ex2);
				}
			}
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("count", num);
		dictionary.Add("failures count", num2);
		dictionary.Add("skipped notification", num3);
		sPReliabilityMonitor.Success();
		return list;
	}

	private static SPActivityResponse SetSPActivityResponse(SPActivityResponse.SPActivityResponseStatus status, string id, string serverId)
	{
		SPActivityResponse sPActivityResponse = new SPActivityResponse();
		sPActivityResponse.Status = status;
		Guid.TryParse(id, out var result);
		sPActivityResponse.Id = result;
		sPActivityResponse.ServerId = serverId;
		return sPActivityResponse;
	}

	private static List<IncomingRequestQosEvent> CreateMonitorsForActivityType(SPActivityObject activityObj)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		List<IncomingRequestQosEvent> list = new List<IncomingRequestQosEvent>();
		List<SPActivityType> activityTypes = activityObj.ActivityTypes;
		foreach (SPActivityType item2 in activityTypes)
		{
			Guid guid = Guid.Empty;
			if (SPContext.Current != null && SPContext.Current.SiteSubscription != null && SPContext.Current.SiteSubscription.Id != null)
			{
				guid = SPContext.Current.SiteSubscription.Id;
			}
			IncomingRequestQosEvent item = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.SPActivities_Persist), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.SPActivities), NullableEnum.op_Implicit((Enum)item2), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)null), true, SPUserEngagement.GetUserKey(), guid, ULS.CorrelationGet());
			list.Add(item);
		}
		return list;
	}

	private static List<ActivityForStore> BuildActivitiesForStoreSet(IEnumerable<SPActivityObject> activityObjs, IList<string> failedValidationActivityIds)
	{
		DateTime t = DateTime.MinValue;
		List<ActivityForStore> list = new List<ActivityForStore>();
		foreach (SPActivityObject activityObj in activityObjs)
		{
			if (failedValidationActivityIds.Contains(activityObj.RequestId))
			{
				continue;
			}
			DateTime dateTime = DateTime.UtcNow;
			if (activityObj.IsClientActivity && activityObj.IsSPActivity)
			{
				if (activityObj.ActivityCreationAttributes != null && activityObj.ActivityCreationAttributes.CreationResult == ActivityCreationResult.Created)
				{
					dateTime = activityObj.ActivityCreationAttributes.ActivityTime;
				}
			}
			else if (!activityObj.IsSPActivity)
			{
				if (DateTime.Compare(dateTime, t) == 0)
				{
					dateTime = dateTime.AddMilliseconds(1.0);
				}
				t = dateTime;
			}
			ClientActivityForStore clientActivityForStore = BuildClientActivityStoreObject(activityObj, dateTime);
			if (clientActivityForStore != null)
			{
				clientActivityForStore.UpdateProperties(dateTime);
				list.Add(clientActivityForStore);
			}
		}
		return list;
	}

	private static void PersistClientActivities(ActivityResource resource, SPActivityControllerSettings settings, IList<string> failedValidationActivityIds, List<ActivityForStore> clientActivitiesForStore, List<SPActivityResponse> lstResponse)
	{
		ActivityCreationAttributes activityCreationAttributes = new ActivityCreationAttributes();
		if (settings != null && settings.PersistActivities != null)
		{
			activityCreationAttributes = settings.PersistActivities(resource, clientActivitiesForStore);
		}
		SPActivityResponse.SPActivityResponseStatus status = SPActivityResponse.SPActivityResponseStatus.InternalError;
		if (activityCreationAttributes == null || activityCreationAttributes.CreationResult == ActivityCreationResult.Skipped || activityCreationAttributes.CreationResult == ActivityCreationResult.Duplicate || activityCreationAttributes.CreationResult == ActivityCreationResult.Created)
		{
			status = SPActivityResponse.SPActivityResponseStatus.Success;
		}
		lstResponse.Clear();
		foreach (string failedValidationActivityId in failedValidationActivityIds)
		{
			lstResponse.Add(SetSPActivityResponse(SPActivityResponse.SPActivityResponseStatus.InternalError, failedValidationActivityId, failedValidationActivityId));
		}
		foreach (ActivityForStore item in clientActivitiesForStore)
		{
			lstResponse.Add(SetSPActivityResponse(status, item.DeliveryId.ToString(), item.DeliveryId.ToString()));
		}
	}

	private static ClientActivityForStore BuildClientActivityStoreObject(SPActivityObject activityObj, DateTime activityTime)
	{
		Guid result = Guid.Empty;
		if (activityObj.IsClientActivityWithOldSchema || !Guid.TryParse(activityObj.RequestId, out result))
		{
			return null;
		}
		return new ClientActivityForStore(result, activityObj.Properties["OriginalJson"] as string, activityTime);
	}

	internal static JObject GetClientActivities(SPFile file, DateTime startTime, DateTime endTime, int fetchLimit, bool isAscending, ActivityToken token)
	{
		SPActivityQuery sPActivityQuery = new SPActivityQuery();
		sPActivityQuery.DocVersions = new Dictionary<Guid, int> { { file.UniqueId, 0 } };
		sPActivityQuery.FetchLimit = fetchLimit;
		sPActivityQuery.ActivityTimeStart = startTime;
		sPActivityQuery.IsAscending = isAscending;
		sPActivityQuery.Token = token;
		SPActivityQuery sPActivityQuery2 = sPActivityQuery;
		DateTime utcNow = DateTime.UtcNow;
		if (sPActivityQuery2.ActivityTimeStart == ClientActivityAccessor.InvalidActivityTime)
		{
			sPActivityQuery2.IsAscending = false;
			if (token == null || (token != null && token.ActivityTimeStart == ClientActivityAccessor.InvalidActivityTime))
			{
				sPActivityQuery2.Token = new ClientActivityToken(utcNow, ClientActivityAccessor.InvalidActivityId);
			}
		}
		else
		{
			if (sPActivityQuery2.ActivityTimeStart < utcNow.AddDays(-30.0))
			{
				throw new Exception(string.Format(CultureInfo.InvariantCulture, "Invalid start time for activities retrieval"));
			}
			if (token != null && token.ActivityTimeStart != ClientActivityAccessor.InvalidActivityTime)
			{
				throw new Exception(string.Format(CultureInfo.InvariantCulture, "Cannot specify both starttime and skiptoken!"));
			}
			sPActivityQuery2.IsAscending = false;
			sPActivityQuery2.Token = new ClientActivityToken(sPActivityQuery2.ActivityTimeStart, ClientActivityAccessor.InvalidActivityId);
		}
		ClientActivityAccessor clientActivityAccessor = new ClientActivityAccessor(file, sPActivityQuery2, endTime);
		return clientActivityAccessor.GetActivitiesResponseAsJObject();
	}
}
