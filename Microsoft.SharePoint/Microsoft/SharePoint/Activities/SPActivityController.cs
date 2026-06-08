using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200024C RID: 588
	internal static class SPActivityController
	{
		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06001E92 RID: 7826 RVA: 0x001D06F8 File Offset: 0x001CE8F8
		internal static bool EnableClientActivitiesStorage
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPActivityController.EnableClientActivitiesStorageKillSwitch, "01/27/2018", "SPActivityAccessor.EnableClientActivitiesStorageKillSwitch");
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06001E93 RID: 7827 RVA: 0x001D0711 File Offset: 0x001CE911
		private static bool EnableAddClientActivities
		{
			get
			{
				return SPActivityController.EnableClientActivitiesStorage && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableFileAddClientActivities) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableClientActivitiesStorage);
			}
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x001D0744 File Offset: 0x001CE944
		private static SPActivityController.SPActivityControllerSettings GetSettings()
		{
			return new SPActivityController.SPActivityControllerSettings
			{
				Storage = new AttributesActivityStorage(),
				PipelineEnabled = (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ControllerAddActivitiesToPipeline)),
				NotificationEnabled = true,
				PersistActivity = new SPActivityController.StoragePersist(AttributesActivityStorage.PersistActivityResource),
				PersistActivities = new SPActivityController.StorageBatchPersist(AttributesActivityStorage.PersistActivitiesResource)
			};
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x001D07AD File Offset: 0x001CE9AD
		internal static SPActivityProcessorBase GetProcessorForType(SPActivityType activityType)
		{
			if (SPActivityController.activityProcessors.ContainsKey(activityType))
			{
				return SPActivityController.activityProcessors[activityType];
			}
			return null;
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x001D07CC File Offset: 0x001CE9CC
		internal static IEnumerable<SPActivityResponse> ProcessActivities(IEnumerable<SPActivityRequest> requests, SPListItem spListItem)
		{
			List<SPActivityObject> list = new List<SPActivityObject>();
			foreach (SPActivityRequest spactivityRequest in requests)
			{
				list.Add(SPActivityObjectFactory.CreateSPActivityObject(spactivityRequest, spListItem));
			}
			return SPActivityController.ProcessActivities(list);
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x001D0828 File Offset: 0x001CEA28
		internal static IEnumerable<SPActivityResponse> ProcessActivities(IEnumerable<SPActivityRequest> requests, ActivityResource resource, ISPActivityUser user)
		{
			List<SPActivityObject> list = new List<SPActivityObject>();
			foreach (SPActivityRequest spactivityRequest in requests)
			{
				list.Add(SPActivityObjectFactory.CreateSPActivityObject(spactivityRequest, resource, user));
			}
			return SPActivityController.ProcessActivities(list);
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x001D0884 File Offset: 0x001CEA84
		internal static IEnumerable<SPActivityResponse> ProcessActivities(JToken jsonActivities, SPListItem spListItem)
		{
			List<SPActivityObject> list = new List<SPActivityObject>();
			foreach (JToken jtoken in ((IEnumerable<JToken>)jsonActivities))
			{
				list.Add(SPActivityObjectFactory.CreateSPActivityObject(jtoken, spListItem));
			}
			return SPActivityController.ProcessActivities(list);
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x001D08E0 File Offset: 0x001CEAE0
		internal static void ProcessActivity(SPActivityObject activityObj)
		{
			SPActivityController.ProcessActivities(new List<SPActivityObject> { activityObj });
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x001D0904 File Offset: 0x001CEB04
		internal static IEnumerable<SPActivityResponse> ProcessActivities(IEnumerable<SPActivityObject> activityObjs)
		{
			List<SPActivityResponse> list = new List<SPActivityResponse>();
			List<string> list2 = new List<string>();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			SPActivityController.SPActivityControllerSettings spactivityControllerSettings = null;
			spactivityControllerSettings = SPActivityController.GetSettings();
			IActivityStorage storage = spactivityControllerSettings.Storage;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPActivityController.ProcessActivities", TaggingUtilities.ReserveTag(22411407U), TaggingUtilities.ReserveTag(22411408U), TaggingUtilities.ReserveTag(22411409U), SPLogType.Engagement, null))
			{
				foreach (SPActivityObject spactivityObject in activityObjs)
				{
					string text = null;
					SPActivityResponse.SPActivityResponseStatus spactivityResponseStatus = SPActivityResponse.SPActivityResponseStatus.BadRequest;
					new SPActivityResponse();
					using (SPReliabilityMonitor spreliabilityMonitor2 = new SPReliabilityMonitor("SPActivityController.ProcessActivities.Persist", TaggingUtilities.ReserveTag(22411410U), TaggingUtilities.ReserveTag(22411411U), TaggingUtilities.ReserveTag(22411412U), SPLogType.Engagement, null))
					{
						List<IncomingRequestQosEvent> list3 = SPActivityController.CreateMonitorsForActivityType(spactivityObject);
						num++;
						bool flag = false;
						if (spactivityObject.UnkownType)
						{
							if (!spactivityObject.IsClientActivityWithOldSchema && SPActivityController.EnableAddClientActivities)
							{
								spreliabilityMonitor2.Success(null);
								continue;
							}
							spactivityResponseStatus = SPActivityResponse.SPActivityResponseStatus.ActivityNotFound;
							list.Add(SPActivityController.SetSPActivityResponse(spactivityResponseStatus, spactivityObject.RequestId, text));
							spreliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(22688646U), "Attempted to insert activity with unknown activity type.", null);
							Guid guid = Guid.Empty;
							if (SPContext.Current != null && SPContext.Current.SiteSubscription != null && SPContext.Current.SiteSubscription.Id != null)
							{
								guid = SPContext.Current.SiteSubscription.Id;
							}
							IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(SPOperationId.SPActivities_Persist, SPScenarioId.SharePoint, SPComponentId.SPActivities, SPActivityType.Unknown, SPPropertyId.SharePoint, null, true, SPUserEngagement.GetUserKey(), guid, ULS.CorrelationGet());
							incomingRequestQosEvent.SetResult(QosErrorType.ExpectedFailure, "unknownActivityType", 0, "Attempted to insert activity with unknown activity type.");
							SPLogger.LogEvent(incomingRequestQosEvent, SPLogLevel.Information, "ProcessActivities", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Activities\\SPActivityController.cs", 207);
							num2++;
							continue;
						}
						else
						{
							try
							{
								SPActivityClient spactivityClient = new SPActivityClient(true);
								SPActivityProcessorBase.SetCommonActivityClientProps(spactivityObject, spactivityClient);
								spactivityResponseStatus = SPActivityResponse.SPActivityResponseStatus.InternalError;
								foreach (SPActivityType spactivityType in spactivityObject.ActivityTypes)
								{
									SPActivityProcessorBase spactivityProcessorBase = SPActivityController.activityProcessors[spactivityType];
									spactivityProcessorBase.Validate(spactivityObject);
									flag = true;
									spactivityProcessorBase.SetActivityClientProps(spactivityObject, spactivityClient);
								}
								if (SPActivityController.EnableAddClientActivities && spactivityObject.IsClientActivity && !spactivityObject.IsSPActivity && !spactivityObject.ShouldNotRecord)
								{
									spreliabilityMonitor2.Success(null);
									continue;
								}
								if (!spactivityObject.ShouldNotRecord)
								{
									if (spactivityControllerSettings != null && spactivityControllerSettings.PersistActivity != null)
									{
										spactivityObject.ActivityCreationAttributes = spactivityControllerSettings.PersistActivity(spactivityObject.Resource, spactivityClient);
									}
									else
									{
										spactivityObject.ActivityCreationAttributes = storage.PersistActivity(spactivityObject.File, spactivityClient);
									}
									text = spactivityObject.ActivityCreationAttributes.ActivityId;
									ULS.SendTraceTag(22950916U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPActivityController.ProcessActivities: Persisted activityId: {0}", new object[] { text });
									if (spactivityControllerSettings == null || !spactivityControllerSettings.PipelineEnabled || spactivityObject.ActivityCreationAttributes.CreationResult != ActivityCreationResult.Created)
									{
										goto IL_03A3;
									}
									using (SPReliabilityMonitor spreliabilityMonitor3 = new SPReliabilityMonitor("SPActivityController Send To Pipeline", TaggingUtilities.ReserveTag(23627673U), TaggingUtilities.ReserveTag(23627674U), TaggingUtilities.ReserveTag(23627675U), SPComponentId.SPActivities, SPScenarioId.SharePoint, SPOperationId.SPActivities_PipelineWriteActivity, SPLogType.Engagement, null))
									{
										if (SPActivityPipeline.WriteActivity(spactivityObject, spactivityObject.Resource))
										{
											spreliabilityMonitor3.Success(null);
										}
										goto IL_03A3;
									}
								}
								if (spactivityObject.ActivityCreationAttributes == null)
								{
									spactivityObject.ActivityCreationAttributes = new ActivityCreationAttributes
									{
										CreationResult = ActivityCreationResult.Skipped
									};
								}
								IL_03A3:
								spactivityResponseStatus = SPActivityResponse.SPActivityResponseStatus.Success;
								spreliabilityMonitor2.Success(null);
								foreach (IncomingRequestQosEvent incomingRequestQosEvent2 in list3)
								{
									incomingRequestQosEvent2.SetResult(QosErrorType.Success, "success", 0, null);
									SPLogger.LogEvent(incomingRequestQosEvent2, SPLogLevel.Information, "ProcessActivities", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Activities\\SPActivityController.cs", 290);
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
									spreliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(22411413U), text2, null);
									foreach (IncomingRequestQosEvent incomingRequestQosEvent3 in list3)
									{
										incomingRequestQosEvent3.SetResult(QosErrorType.ExpectedFailure, "activityValidationFail", 0, text2);
										SPLogger.LogEvent(incomingRequestQosEvent3, SPLogLevel.Information, "ProcessActivities", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Activities\\SPActivityController.cs", 307);
									}
									if (!list2.Contains(spactivityObject.RequestId))
									{
										list2.Add(spactivityObject.RequestId);
									}
								}
								ULS.SendTraceTag(22411414U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to persist activity. Exception {0}", new object[] { ex });
								num2++;
							}
						}
					}
					list.Add(SPActivityController.SetSPActivityResponse(spactivityResponseStatus, spactivityObject.RequestId, text));
				}
				if (SPActivityController.EnableAddClientActivities)
				{
					List<ActivityForStore> list4 = SPActivityController.BuildActivitiesForStoreSet(activityObjs, list2);
					if (list4.Count == 0)
					{
						ULS.SendTraceTag(35726998U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPActivityController.ProcessActivities: Empty set to store in client activities storage");
					}
					else
					{
						SPActivityController.PersistClientActivities(activityObjs.ElementAt<SPActivityObject>(0).Resource, spactivityControllerSettings, list2, list4, list);
					}
				}
				foreach (SPActivityObject spactivityObject2 in activityObjs)
				{
					if (spactivityObject2.ActivityCreationAttributes != null && spactivityObject2.ActivityCreationAttributes.CreationResult == ActivityCreationResult.Created)
					{
						foreach (SPActivityType spactivityType2 in spactivityObject2.ActivityTypes)
						{
							try
							{
								SPActivityProcessorBase spactivityProcessorBase2 = SPActivityController.activityProcessors[spactivityType2];
								if (spactivityProcessorBase2 != null && !spactivityObject2.IsNotified && !spactivityProcessorBase2.SkipNotification(spactivityObject2))
								{
									new ActivityNotificationService().Notify(spactivityObject2, spactivityObject2.Resource);
									spactivityObject2.IsNotified = true;
								}
								else
								{
									num3++;
								}
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(22411415U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Send notification failed due to exception {0}", new object[] { ex2 });
							}
						}
					}
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("count", num);
				dictionary.Add("failures count", num2);
				dictionary.Add("skipped notification", num3);
				spreliabilityMonitor.Success(null);
			}
			return list;
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x001D10DC File Offset: 0x001CF2DC
		private static SPActivityResponse SetSPActivityResponse(SPActivityResponse.SPActivityResponseStatus status, string id, string serverId)
		{
			SPActivityResponse spactivityResponse = new SPActivityResponse();
			spactivityResponse.Status = status;
			Guid guid;
			Guid.TryParse(id, out guid);
			spactivityResponse.Id = guid;
			spactivityResponse.ServerId = serverId;
			return spactivityResponse;
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x001D1110 File Offset: 0x001CF310
		private static List<IncomingRequestQosEvent> CreateMonitorsForActivityType(SPActivityObject activityObj)
		{
			List<IncomingRequestQosEvent> list = new List<IncomingRequestQosEvent>();
			List<SPActivityType> activityTypes = activityObj.ActivityTypes;
			foreach (SPActivityType spactivityType in activityTypes)
			{
				Guid guid = Guid.Empty;
				if (SPContext.Current != null && SPContext.Current.SiteSubscription != null && SPContext.Current.SiteSubscription.Id != null)
				{
					guid = SPContext.Current.SiteSubscription.Id;
				}
				IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(SPOperationId.SPActivities_Persist, SPScenarioId.SharePoint, SPComponentId.SPActivities, spactivityType, SPPropertyId.SharePoint, null, true, SPUserEngagement.GetUserKey(), guid, ULS.CorrelationGet());
				list.Add(incomingRequestQosEvent);
			}
			return list;
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x001D1210 File Offset: 0x001CF410
		private static List<ActivityForStore> BuildActivitiesForStoreSet(IEnumerable<SPActivityObject> activityObjs, IList<string> failedValidationActivityIds)
		{
			DateTime dateTime = DateTime.MinValue;
			List<ActivityForStore> list = new List<ActivityForStore>();
			foreach (SPActivityObject spactivityObject in activityObjs)
			{
				if (!failedValidationActivityIds.Contains(spactivityObject.RequestId))
				{
					DateTime dateTime2 = DateTime.UtcNow;
					if (spactivityObject.IsClientActivity && spactivityObject.IsSPActivity)
					{
						if (spactivityObject.ActivityCreationAttributes != null && spactivityObject.ActivityCreationAttributes.CreationResult == ActivityCreationResult.Created)
						{
							dateTime2 = spactivityObject.ActivityCreationAttributes.ActivityTime;
						}
					}
					else if (!spactivityObject.IsSPActivity)
					{
						if (DateTime.Compare(dateTime2, dateTime) == 0)
						{
							dateTime2 = dateTime2.AddMilliseconds(1.0);
						}
						dateTime = dateTime2;
					}
					ClientActivityForStore clientActivityForStore = SPActivityController.BuildClientActivityStoreObject(spactivityObject, dateTime2);
					if (clientActivityForStore != null)
					{
						clientActivityForStore.UpdateProperties(dateTime2);
						list.Add(clientActivityForStore);
					}
				}
			}
			return list;
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x001D12F4 File Offset: 0x001CF4F4
		private static void PersistClientActivities(ActivityResource resource, SPActivityController.SPActivityControllerSettings settings, IList<string> failedValidationActivityIds, List<ActivityForStore> clientActivitiesForStore, List<SPActivityResponse> lstResponse)
		{
			ActivityCreationAttributes activityCreationAttributes = new ActivityCreationAttributes();
			if (settings != null && settings.PersistActivities != null)
			{
				activityCreationAttributes = settings.PersistActivities(resource, clientActivitiesForStore);
			}
			SPActivityResponse.SPActivityResponseStatus spactivityResponseStatus = SPActivityResponse.SPActivityResponseStatus.InternalError;
			if (activityCreationAttributes == null || activityCreationAttributes.CreationResult == ActivityCreationResult.Skipped || activityCreationAttributes.CreationResult == ActivityCreationResult.Duplicate || activityCreationAttributes.CreationResult == ActivityCreationResult.Created)
			{
				spactivityResponseStatus = SPActivityResponse.SPActivityResponseStatus.Success;
			}
			lstResponse.Clear();
			foreach (string text in failedValidationActivityIds)
			{
				lstResponse.Add(SPActivityController.SetSPActivityResponse(SPActivityResponse.SPActivityResponseStatus.InternalError, text, text));
			}
			foreach (ActivityForStore activityForStore in clientActivitiesForStore)
			{
				lstResponse.Add(SPActivityController.SetSPActivityResponse(spactivityResponseStatus, activityForStore.DeliveryId.ToString(), activityForStore.DeliveryId.ToString()));
			}
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x001D1400 File Offset: 0x001CF600
		private static ClientActivityForStore BuildClientActivityStoreObject(SPActivityObject activityObj, DateTime activityTime)
		{
			Guid empty = Guid.Empty;
			if (activityObj.IsClientActivityWithOldSchema || !Guid.TryParse(activityObj.RequestId, out empty))
			{
				return null;
			}
			return new ClientActivityForStore(new Guid?(empty), activityObj.Properties["OriginalJson"] as string, activityTime);
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x001D1450 File Offset: 0x001CF650
		internal static JObject GetClientActivities(SPFile file, DateTime startTime, DateTime endTime, int fetchLimit, bool isAscending, ActivityToken token)
		{
			SPActivityQuery spactivityQuery = new SPActivityQuery
			{
				DocVersions = new Dictionary<Guid, int> { { file.UniqueId, 0 } },
				FetchLimit = fetchLimit,
				ActivityTimeStart = startTime,
				IsAscending = isAscending,
				Token = token
			};
			DateTime utcNow = DateTime.UtcNow;
			if (spactivityQuery.ActivityTimeStart == ClientActivityAccessor.InvalidActivityTime)
			{
				spactivityQuery.IsAscending = false;
				if (token == null || (token != null && token.ActivityTimeStart == ClientActivityAccessor.InvalidActivityTime))
				{
					spactivityQuery.Token = new ClientActivityToken(utcNow, ClientActivityAccessor.InvalidActivityId);
				}
			}
			else
			{
				if (spactivityQuery.ActivityTimeStart < utcNow.AddDays(-30.0))
				{
					throw new Exception(string.Format(CultureInfo.InvariantCulture, "Invalid start time for activities retrieval", new object[0]));
				}
				if (token != null && token.ActivityTimeStart != ClientActivityAccessor.InvalidActivityTime)
				{
					throw new Exception(string.Format(CultureInfo.InvariantCulture, "Cannot specify both starttime and skiptoken!", new object[0]));
				}
				spactivityQuery.IsAscending = false;
				spactivityQuery.Token = new ClientActivityToken(spactivityQuery.ActivityTimeStart, ClientActivityAccessor.InvalidActivityId);
			}
			ClientActivityAccessor clientActivityAccessor = new ClientActivityAccessor(file, spactivityQuery, endTime);
			return clientActivityAccessor.GetActivitiesResponseAsJObject();
		}

		// Token: 0x04001523 RID: 5411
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

		// Token: 0x04001524 RID: 5412
		internal static readonly Guid EnableClientActivitiesStorageKillSwitch = new Guid("F6B7012A-815E-478C-A2AE-518C84F63402");

		// Token: 0x0200024D RID: 589
		// (Invoke) Token: 0x06001EA3 RID: 7843
		internal delegate ActivityCreationAttributes StoragePersist(ActivityResource resource, SPActivityClient activity);

		// Token: 0x0200024E RID: 590
		// (Invoke) Token: 0x06001EA7 RID: 7847
		internal delegate ActivityCreationAttributes StorageBatchPersist(ActivityResource resource, List<ActivityForStore> activitiesForStore);

		// Token: 0x0200024F RID: 591
		internal class SPActivityControllerSettings
		{
			// Token: 0x04001525 RID: 5413
			public IActivityStorage Storage;

			// Token: 0x04001526 RID: 5414
			public bool PipelineEnabled;

			// Token: 0x04001527 RID: 5415
			public bool NotificationEnabled;

			// Token: 0x04001528 RID: 5416
			public SPActivityController.StoragePersist PersistActivity;

			// Token: 0x04001529 RID: 5417
			public SPActivityController.StorageBatchPersist PersistActivities;
		}
	}
}
