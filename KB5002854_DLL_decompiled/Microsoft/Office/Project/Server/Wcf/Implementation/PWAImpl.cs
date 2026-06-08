using System;
using System.Data;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "PWA")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/PWA/", Name = "PWA", Description = "Contains the PWA web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class PWAImpl : BusinessObjectWrapperBase, IPWA
{
	internal PWAImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "PWA", errorConversionDelegate)
	{
	}

	internal PWAImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "PWA", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPIClearBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("ClearBaseline", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.ClearBaseline(sessionIdToken, projectGuid, baselineNum, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public bool ProjectIsPCSSessionValid(string sessionIdToken, Guid projectUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsPCSSessionValid", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.IsPCSSessionValid(sessionIdToken, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectCheckMissingRequiredCustomFields(string sessionIdToken, Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CheckMissingRequiredCustomFields", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.CheckMissingRequiredCustomFields(sessionIdToken, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ProjectIsActiveMonitorProjectWorking()
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsActiveMonitorProjectWorking", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.IsActiveMonitorProjectWorking();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string StatusingGetMyWorkForGridJson(JsGridSerializerArguments gridSerializerArgs, string gridChangesJson, string projectAssignmentsMap, Guid viewUid, string timephasedStart, string timephasedEnd, string currentTime, int durationType, int workType, int dateFormat, bool clearPersistedProperties, int? rowFilterType)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetMyWorkForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.GetMyWorkForGridJson(gridSerializerArgs, gridChangesJson, projectAssignmentsMap, viewUid, timephasedStart, timephasedEnd, currentTime, durationType, workType, dateFormat, clearPersistedProperties, rowFilterType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ResourceGetResourceCenterResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, string webPartId, bool clearPersistedProperties)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceCenterResourcesForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GetResourceCenterResourcesForGridJson(gridSerializerArgs, viewUid, store, webPartId, clearPersistedProperties);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string EngagementGetProjectEngagementsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projectUid, int scaleUnits, int dateRangeUnits, bool clearPersistedProperties)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectEngagementsForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.GetProjectEngagementsForGridJson(gridSerializerArgs, viewUid, projectUid, scaleUnits, dateRangeUnits, clearPersistedProperties);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string EngagementGetResourceRequestsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid[] resourceUids, Guid viewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool timephased, int pageNumber, bool clearPersistedProperties, string gridChangesJson, string clientEngagementPropertiesDictJson)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceRequestsForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.GetResourceRequestsForGridJson(gridSerializerArgs, resourceUids, viewUid, dateRangeFrom, dateRangeTo, scaleUnits, dateRangeUnits, timephased, pageNumber, clearPersistedProperties, gridChangesJson, clientEngagementPropertiesDictJson);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string TimesheetCreatePreviewTimesheetForGridJsonFromViewUid(Guid tsUid, Guid periodUid, byte preloadType, JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string viewOptionsJson, string changesJson, string tsName, string tsComments)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CreatePreviewTimesheetForGridJsonFromViewUid", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.CreatePreviewTimesheetForGridJsonFromViewUid(tsUid, periodUid, preloadType, gridSerializerArgs, viewUid, viewOptionsJson, changesJson, tsName, tsComments);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void EngagementDeleteResourceRequests(Guid[] engagementUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteResourceRequests", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				engagement.DeleteResourceRequests(engagementUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public bool IsEmailNotificationEnabled()
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsEmailNotificationEnabled", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.IsEmailNotificationEnabled();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool IsResourceEngagementsFeatureEnabled()
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsResourceEngagementsFeatureEnabled", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.IsResourceEngagementsFeatureEnabled();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void NotificationsSubscribeToResources(Guid[] resources)
	{
		base.Invoker.InvokeBusinessObjectMethod("SubscribeToResources", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageResourceNotifications);
			},
			delegate
			{
				Notifications notifications = new Notifications(base.Context);
				notifications.SubscribeToResources(resources);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void NotificationsUnsubscribeFromSelectedResources(Guid[] resources)
	{
		base.Invoker.InvokeBusinessObjectMethod("UnsubscribeFromSelectedResources", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageResourceNotifications);
			},
			delegate
			{
				Notifications notifications = new Notifications(base.Context);
				notifications.UnsubscribeFromSelectedResources(resources);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void NotificationsUnsubscribeFromAllResources()
	{
		base.Invoker.InvokeBusinessObjectMethod("UnsubscribeFromAllResources", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageResourceNotifications);
			},
			delegate
			{
				Notifications notifications = new Notifications(base.Context);
				notifications.UnsubscribeFromAllResources();
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DeletedAssignmentsDataSet ReadDeletedAssignments(DateTime deletedDate)
	{
		DeletedAssignmentsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDeletedAssignments", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadDeletedAssignments(deletedDate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectOpenProjectWithViewUid(Guid projectUid, Guid viewUid, Guid? pcsServerId, out OpenProjectState openProjectState)
	{
		string retval = null;
		OpenProjectState openProjectState_ = default(OpenProjectState);
		base.Invoker.InvokeBusinessObjectMethod("OpenProjectWithViewUid", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.OpenProjectWithViewUid(projectUid, viewUid, pcsServerId, out openProjectState_);
			}
		});
		openProjectState = openProjectState_;
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public AssnHistoryDataSet ReadAssignmentHistoryForResource(Guid itemid, AssnHistoryItemType itemtype, Guid resourceId)
	{
		AssnHistoryDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAssignmentHistoryForResource", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.StatusBrokerPermission);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadAssignmentHistoryForResource(itemid, itemtype, resourceId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetProjectInfoForHeatmapCalloutJson(Guid projUid, double capacity, double totalEngagements, int workUnits)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectInfoForHeatmapCalloutJson", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetProjectInfoForHeatmapCalloutJson(projUid, capacity, totalEngagements, workUnits);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool TimesheetExists(Guid tsUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("TimesheetExists", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.TimesheetExists(tsUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectRelationsDataSet ProjectQueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL)
	{
		ProjectRelationsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueuePublish", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.QueuePublish(jobUid, projectUid, fullPublish, WssURL);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectRelationsDataSet ProjectQueuePublishSummary(Guid jobUid, Guid projectUid)
	{
		ProjectRelationsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueuePublishSummary", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.QueuePublishSummary(jobUid, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectCheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInVisibilityMode(projectUid);
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.CheckOutProject(projectUid, sessionUid, sessionDescription);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueCheckInProject(Guid jobUid, Guid projectUid, bool force, Guid sessionUid, string sessionDescription)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCheckInProject", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueCheckInProject(jobUid, projectUid, force, sessionUid, sessionDescription);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetProjectNameFromProjectUid(Guid projectUid, DataStoreEnum dataStore)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectNameFromProjectUid", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetProjectNameFromProjectUid(projectUid, dataStore);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteProjects", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueDeleteProjects(jobUid, deleteWSS, projectUids, deleteBoth);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ImportResult[] QueueImportTaskLists(TaskListImportInfo[] taskListImportInfo)
	{
		ImportResult[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueueImportTaskLists", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.QueueImportTaskLists(taskListImportInfo);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdatePDPProjectVisibilityMode(Guid jobUid, Guid projectUid, ProjectDataSet dataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdatePDPProjectVisibilityMode", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueUpdatePDPProjectVisibilityMode(jobUid, projectUid, dataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadProjectList()
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageQueue, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadProjectSummaries(Microsoft.Office.Project.Server.Library.Project.ProjectType[] projectTypes, DataStoreEnum store)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectSummaries", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectSummaries(projectTypes, store);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectUpdateServerTimelineData(Guid timelineType, string tlData)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateServerTimelineData", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.UpdateServerTimelineData(timelineType, tlData);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadProjectEntities(Guid projectUid, int ProjectEntityType, DataStoreEnum dataStore)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectEntities", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectEntities(projectUid, ProjectEntityType, dataStore);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueUpdateProject2(Guid jobUid, Guid sessionUid, ProjectDataSet dataset, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateProject2", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInVisibilityMode(dataset);
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueUpdateProject2(jobUid, sessionUid, dataset, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int ProjectQueueCreateProjectAndCheckOut2_WithoutRequiredCF(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateProjectAndCheckOut2_WithoutRequiredCF", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.QueueCreateProjectAndCheckOut2_WithoutRequiredCF(jobUid, sessionUid, sessionDescription, dataset, validateOnly, publishProject);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool IsReportingRollupFeatureEnabled()
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsReportingRollupFeatureEnabled", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.IsReportingRollupFeatureEnabled();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int GetReportingTimephasedMode()
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetReportingTimephasedMode", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetReportingTimephasedMode();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetReportingTimephasedMode(int timephasedMode)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetReportingTimephasedMode", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetReportingTimephasedMode(timephasedMode);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectGetProjectCenterProjects_SecuritySprocsWithLogging(Guid viewUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("GetProjectCenterProjects_SecuritySprocsWithLogging", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.GetProjectCenterProjects_SecuritySprocsWithLogging(viewUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetProjectInfoforTextConvertor(string projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectInfoforTextConvertor", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetProjectInfoforTextConvertor(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminDeleteUserPropertiesBasedOnPersistenceKey(string persistkey)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteUserPropertiesBasedOnPersistenceKey", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.DeleteUserPropertiesBasedOnPersistenceKey(persistkey);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string StatusingReadTaskDataForAwiopJSON(Guid assnUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTaskDataForAwiopJSON", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadTaskDataForAwiopJSON(assnUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] AdminGetUsedWorkspacesIds()
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetUsedWorkspacesIds", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetUsedWorkspacesIds();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string AdminReadProjectSiteLocation()
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectSiteLocation", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadProjectSiteLocation();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string WorkflowReadProjectSiteLocation(Guid eptUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectSiteLocation", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadProjectSiteLocation(eptUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectSiteCollectionDefaultSettings WorkflowReadProjectSiteCollectionDefaultSettings(Guid eptUid)
	{
		ProjectSiteCollectionDefaultSettings retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectSiteCollectionDefaultSettings", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadProjectSiteCollectionDefaultSettings(eptUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ActiveDirectoryGroup[] AdminResolveActiveDirectoryGroups(string[] encodedClaims, Guid[] adGroupGuids)
	{
		ActiveDirectoryGroup[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ResolveActiveDirectoryGroups", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageActiveDirectorySettings);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ResolveActiveDirectoryGroups(encodedClaims, adGroupGuids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string LookupTableReadLookupTableByUidJSON(Guid ltUid, int language, string currency, DateFormatType? format, Guid? projUid, int? requestId, string query)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLookupTableByUidJSON", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				retval = lookupTable.ReadLookupTableByUidJSON(ltUid, language, currency, format, projUid, requestId, query);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadProjectsForTimeline(Guid[] projectsUid)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectsForTimeline", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectsForTimeline(projectsUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool WorkflowIsWorkflow4Instance(Guid instanceUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsWorkflow4Instance", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.IsWorkflow4Instance(instanceUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CreateProjectFromListItemResultInfo CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId)
	{
		CreateProjectFromListItemResultInfo retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CreateProjectFromListItem", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				retval = workflowActivities.CreateProjectFromListItem(webId, listId, itemId, eptId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateIdeaListItemStatus(Guid projectId, string status)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateIdeaListItemStatus", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.UpdateIdeaListItemStatus(projectId, status);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int CompareProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("CompareProjectProperty", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				retval = workflowActivities.CompareProjectProperty(projectId, propertyName, mdPropUid, propertyValue);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ProjectPropertyContains(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("ProjectPropertyContains", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				retval = workflowActivities.ProjectPropertyContains(projectId, propertyName, mdPropUid, propertyValue);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public object ReadProjectProperty(Guid projectId, string propertyName, Guid mdPropUid)
	{
		object retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectProperty", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				retval = workflowActivities.ReadProjectProperty(projectId, propertyName, mdPropUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateProjectProperty(Guid projectId, string propertyName, Guid mdPropUid, object propertyValue, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateProjectProperty", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.UpdateProjectProperty(projectId, propertyName, mdPropUid, propertyValue, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, int stageStatusValue, bool append)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateProjectStageStatus", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.UpdateProjectStageStatus(projectId, stageId, statusInformation, stageStatusValue, append);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string[] ReadProjectSecurityGroupMembers(Guid projectId, Guid securityGroupUid, bool filterByDepartment)
	{
		string[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectSecurityGroupMembers", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				retval = workflowActivities.ReadProjectSecurityGroupMembers(projectId, securityGroupUid, filterByDepartment);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void EnterProjectStage(Guid projectId, Guid stageId)
	{
		base.Invoker.InvokeBusinessObjectMethod("EnterProjectStage", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.EnterProjectStage(projectId, stageId);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int ReadyToLeaveProjectStage(Guid projectId)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("ReadyToLeaveProjectStage", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				retval = workflowActivities.ReadyToLeaveProjectStage(projectId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void LeaveProjectStage(Guid projectId, bool bUseWorkflowCompleted)
	{
		base.Invoker.InvokeBusinessObjectMethod("LeaveProjectStage", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				WorkflowActivities workflowActivities = new WorkflowActivities(base.Context);
				workflowActivities.LeaveProjectStage(projectId, bUseWorkflowCompleted);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public TaskDetailsData StatusingReadTaskDataForTaskDetails(Guid taskUid, Guid assnUid)
	{
		TaskDetailsData retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTaskDataForTaskDetails", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadTaskDataForTaskDetails(taskUid, assnUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string[] ProjectMakeProjectNamesUnique(string[] projectNames)
	{
		string[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("MakeProjectNamesUnique", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.MakeProjectNamesUnique(projectNames);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ReadStatusIncrementalResult ReadStatusForResourceIncremental(ReadStatusIncrementalQuery incrementalQuery)
	{
		ReadStatusIncrementalResult retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusForResourceIncremental", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusForResourceIncremental(incrementalQuery);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminSetSiteMap(SiteMapDataSet newSiteMap)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetSiteMap", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetSiteMap(newSiteMap);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet AdminGetUserSyncConfigurations()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetUserSyncConfigurations", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWindowsSharePointServices);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetUserSyncConfigurations();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string RemoteTextConverterValidateAndNormalizeFilter(string filterRow, long utcOffsetTicks)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ValidateAndNormalizeFilter", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				RemoteTextConverter remoteTextConverter = new RemoteTextConverter(base.Context);
				retval = remoteTextConverter.ValidateAndNormalizeFilter(filterRow, utcOffsetTicks);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DatabaseQuotaAndUsage AdminReadDatabaseQuotaAndUsage()
	{
		DatabaseQuotaAndUsage retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDatabaseQuotaAndUsage", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadDatabaseQuotaAndUsage();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetTaskItemLink(Guid projectUid, Guid taskUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetTaskItemLink", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ProjectOlpDataTransform projectOlpDataTransform = new ProjectOlpDataTransform(base.Context);
				retval = projectOlpDataTransform.GetTaskItemLink(projectUid, taskUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SecurityLinkResourceWithUser(Guid resUid, string account)
	{
		base.Invoker.InvokeBusinessObjectMethod("LinkResourceWithUser", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.LinkResourceWithUser(resUid, account);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] SecurityEnsureUsersAreAssignableResources(string[] accounts, Microsoft.Office.Project.Server.Library.Resource.Type workResType)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("EnsureUsersAreAssignableResources", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.EnsureUsersAreAssignableResources(accounts, workResType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SecurityInvokeSharePointPermissionModeSync(SharePointPermissionModeSyncType syncType)
	{
		base.Invoker.InvokeBusinessObjectMethod("InvokeSharePointPermissionModeSync", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.InvokeSharePointPermissionModeSync(syncType);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string WorkflowReadAvailableEnterpriseProjectTypesJsonString()
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAvailableEnterpriseProjectTypesJsonString", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageWorkflow, PSSecurityGlobalPermission.ChangeWorkflow, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadAvailableEnterpriseProjectTypesJsonString();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusingCreateNewAssignmentWithWorkForResource(Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateNewAssignmentWithWork2", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.StatusBrokerPermission);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.CreateNewAssignmentWithWork2(resGuid, sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, actWork, fMilestone, fAddToTimesheet, fSubmit, sComment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet StatusingReadStatusForAssignments(Guid[] assignmentUids)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusForAssignments", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusForAssignments(assignmentUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminEnqueueActiveMonitorCheckJob(Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("EnqueueActiveMonitorCheckJob", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.EnqueueActiveMonitorCheckJob(jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetProjectInfoForCalloutJson(Guid projUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectInfoForCalloutJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetProjectInfoForCalloutJson(projUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string GetLastCreatedProjectNameOwnedByCurrentUser()
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetLastCreatedProjectNameOwnedByCurrentUser", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetLastCreatedProjectNameOwnedByCurrentUser();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CustomFieldDataSet ReadCustomFieldsForPDP(Guid projectUid)
	{
		CustomFieldDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCustomFieldsForPDP", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadCustomFieldsForPDP(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ProjectHasMppInDocLib(Guid projectUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("HasMppInDocLib", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.HasMppInDocLib(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ReadWorkingProjectEntitiesForPDP(Guid projectUid)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWorkingProjectEntitiesForPDP", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadWorkingProjectEntitiesForPDP(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdatePDPInfo(Guid pdpUid, string pdpUrl, string pdpDisplayName)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdatePDPInfo", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				DrilldownRouting drilldownRouting = new DrilldownRouting(base.Context);
				drilldownRouting.UpdatePDPInfo(pdpUid, pdpUrl, pdpDisplayName);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string EngagementRejectResourceRequests(Guid[] engagementUids, string lastChangeNumber, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, string comment)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("RejectResourceRequests", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.RejectResourceRequests(engagementUids, lastChangeNumber, scaleUnits, dateRangeFrom, dateRangeTo, dateRangeUnits, timephased, comment);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string CapacityPlanningDataGetCapacityPlanningForGridJson(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetCapacityPlanningForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				CapacityPlanningData capacityPlanningData = new CapacityPlanningData(base.Context);
				retval = capacityPlanningData.GetCapacityPlanningForGridJson(resUIDs, selectedViewType, startDate, endDate, timeScale, workUnit, includeProposedBookings);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string CapacityPlanningGetCapacityPlanningJsGridGroupNodeValueList(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetCapacityPlanningJsGridGroupNodeValueList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				CapacityPlanningData capacityPlanningData = new CapacityPlanningData(base.Context);
				retval = capacityPlanningData.GetCapacityPlanningJsGridGroupNodeValueList(resUIDs, selectedViewType, startDate, endDate, timeScale, workUnit, includeProposedBookings);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string EngagementReadCommentsForEngagementsJson(Guid[] engagementUids)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCommentsForEngagementsJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.ReadCommentsForEngagementsJson(engagementUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string EngagementGetProjectTeamJson(Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectTeamJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.GetProjectTeamJson(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string EngagementGetResourcesAndProjectsCurrentUserCanManageFromResourceList(Guid[] resourceUids)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourcesAndProjectsCurrentUserCanManageFromResourceList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.GetResourcesAndProjectsCurrentUserCanManageFromResourceList(resourceUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid EngagementCreateApprovedEngagement(string engagementDataJson)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("CreateApprovedEngagement", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.CreateApprovedEngagement(engagementDataJson);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string CapacityPlanningDataGetCapacityPlanningHighChartsSeriesJson(Guid[] resUIDs, int selectedViewType, string startDate, string endDate, int timeScale, int workUnit, bool includeProposedBookings, bool rightToLeftLanguage)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetCapacityPlanningHighChartsSeriesJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				CapacityPlanningData capacityPlanningData = new CapacityPlanningData(base.Context);
				retval = capacityPlanningData.GetCapacityPlanningHighChartsSeriesJson(resUIDs, selectedViewType, startDate, endDate, timeScale, workUnit, includeProposedBookings, rightToLeftLanguage);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ViewGetAllPortfolioFieldsAndTypesTyped2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllPortfolioFieldsAndTypesTyped2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetAllPortfolioFieldsAndTypesTyped2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ViewGetAllProjectFieldsAndTypesTyped2(Guid table_uid)
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllProjectFieldsAndTypesTyped2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetAllProjectFieldsAndTypesTyped2(table_uid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ViewGetAllResRegFieldsAndTypesTyped2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllResRegFieldsAndTypesTyped2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetAllResRegFieldsAndTypesTyped2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldList ViewGetResourceAssignmentFieldsAndTypesTyped2()
	{
		ViewFieldList retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceAssignmentFieldsAndTypesTyped2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetResourceAssignmentFieldsAndTypesTyped2();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string EngagementSendResourceRequestsUpdate(string unvalidatedChangesJson, string validatedChangesJson, string clientEngagementPropertiesDictJson, int scaleUnits, string dateRangeFrom, string dateRangeTo, int dateRangeUnits, bool timephased, bool doAccept, string comment)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("SendResourceRequestsUpdate", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.SendResourceRequestsUpdate(unvalidatedChangesJson, validatedChangesJson, clientEngagementPropertiesDictJson, scaleUnits, dateRangeFrom, dateRangeTo, dateRangeUnits, timephased, doAccept, comment);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string TimeSheetGetTimesheetForGridJsonFromViewUid(JsGridSerializerArguments gridSerializerArgs, Guid tsUid, Guid viewUid, string changesJson, string viewOptionsJson)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetTimesheetForGridJsonFromViewUid", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.GetTimesheetForGridJsonFromViewUid(gridSerializerArgs, tsUid, viewUid, changesJson, viewOptionsJson);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetProjectCenterProjectsForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, int store, bool showInsertedProjects, bool clearPersistedProperties)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectCenterProjectsForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetProjectCenterProjectsForGridJson(gridSerializerArgs, viewUid, store, showInsertedProjects, clearPersistedProperties);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectRecordClientPerformanceMetrics(string userAgent, string hostName, string pathName, long navigationStart, long unloadEventStart, long unloadEventEnd, long redirectStart, long redirectEnd, long fetchStart, long domainLookupStart, long domainLookupEnd, long connectStart, long connectEnd, long requestStart, long responseStart, long responseEnd, long domLoading, long domInteractive, long domContentLoadedEventStart, long domContentLoadedEventEnd, long domComplete, long loadEventStart, long loadEventEnd, int redirectCount, int navigationType, int scriptResourceCount, long scriptResourceDownloadStart, long scriptResourceDownloadEnd, int themeResourceCount, long themeResourceDownloadStart, long themeResourceDownloadEnd, int imageResourceCount, long imageResourceDownloadStart, long imageResourceDownloadEnd, int estimatedNetworkLatency)
	{
		base.Invoker.InvokeBusinessObjectMethod("RecordClientPerformanceMetrics", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Telemetry telemetry = new Telemetry(base.Context);
				telemetry.RecordClientPerformanceMetrics(userAgent, hostName, pathName, navigationStart, unloadEventStart, unloadEventEnd, redirectStart, redirectEnd, fetchStart, domainLookupStart, domainLookupEnd, connectStart, connectEnd, requestStart, responseStart, responseEnd, domLoading, domInteractive, domContentLoadedEventStart, domContentLoadedEventEnd, domComplete, loadEventStart, loadEventEnd, redirectCount, navigationType, scriptResourceCount, scriptResourceDownloadStart, scriptResourceDownloadEnd, themeResourceCount, themeResourceDownloadStart, themeResourceDownloadEnd, imageResourceCount, imageResourceDownloadStart, imageResourceDownloadEnd, estimatedNetworkLatency);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectForceCloseProjectActiveSession(Guid projectUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("ForceCloseProjectActiveSession", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.ForceCloseProjectActiveSession(projectUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetProjectDetailsForGridJson(string sessionIdToken, JsGridSerializerArguments gridSerializerArgs, Guid projUid, Guid[] subProjUids, int storeId, string changesJson, bool firstTaskViewLoad, bool showProjectSummaryTask, Guid viewUid, bool? expandSubprojects, bool clearPersistedProperties)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectDetailsForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetProjectDetailsForGridJson(sessionIdToken, gridSerializerArgs, projUid, subProjUids, storeId, changesJson, firstTaskViewLoad, showProjectSummaryTask, viewUid, expandSubprojects, clearPersistedProperties);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string StatusingReadStatusApprovalPreviewForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string acceptedAssignmentUidsText, bool includeSummaryTasks)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusApprovalPreviewForGridJson", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewApprovals);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusApprovalPreviewForGridJson(gridSerializerArgs, viewUid, acceptedAssignmentUidsText, includeSummaryTasks);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectOpenProject(Guid projectUid, Guid? pcsServerId, out OpenProjectState openProjectState)
	{
		string retval = null;
		OpenProjectState openProjectState_ = default(OpenProjectState);
		base.Invoker.InvokeBusinessObjectMethod("OpenProject", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.OpenProject(projectUid, pcsServerId, out openProjectState_);
			}
		});
		openProjectState = openProjectState_;
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetBaselineDataFromPcsWorker(string sessionIdToken, bool showTimeWithDates)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetBaselineDataFromPcsWorker", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetBaselineDataFromPcsWorker(sessionIdToken, showTimeWithDates);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetProjectActiveSession(Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectActiveSession", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetProjectActiveSession(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectCloseProject(string sessionIdToken, Guid projectUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("CloseProject", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.CloseProject(sessionIdToken, projectUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectModifyProject(string sessionIdToken, Guid projectUid, string changesJson, string keyTableTypeMapJson, string updatedAssnInfoMapJson, bool compressGuids, string serializedTextConverterConfiguration)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ModifyProject", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ModifyProject(sessionIdToken, projectUid, changesJson, keyTableTypeMapJson, updatedAssnInfoMapJson, compressGuids, serializedTextConverterConfiguration);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectSaveProject(string sessionIdToken, Guid projectUid, Guid jobGuid, Guid sessionUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("SaveProject", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.SaveProject(sessionIdToken, projectUid, jobGuid, sessionUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectUndo(string sessionIdToken, Guid projectUid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("Undo", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.Undo(sessionIdToken, projectUid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectRedo(string sessionIdToken, Guid projectUid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("Redo", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.Redo(sessionIdToken, projectUid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string EngineAPIOpenProject(string sessionIdToken, Guid projectGuid, bool inVisibilitySyncMode)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("OpenProject", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				retval = engineAPI.OpenProject(sessionIdToken, projectGuid, inVisibilitySyncMode);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPISaveProject(string sessionIdToken, Guid projectGuid, Guid jobGuid, Guid sessionGuid)
	{
		base.Invoker.InvokeBusinessObjectMethod("SaveProject", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.SaveProject(sessionIdToken, projectGuid, jobGuid, sessionGuid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPICloseProject(string sessionIdToken, Guid projectGuid)
	{
		base.Invoker.InvokeBusinessObjectMethod("CloseProject", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.CloseProject(sessionIdToken, projectGuid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPICreateTask(string sessionIdToken, Guid projectGuid, Guid newTaskGuid, Guid taskAfterGuid, int outlineLevel, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateTask", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.CreateTask(sessionIdToken, projectGuid, newTaskGuid, taskAfterGuid, outlineLevel, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPICreateAssignment(string sessionIdToken, Guid projectGuid, Guid assignmentGuid, Guid taskGuid, Guid resourceGuid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateAssignment", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.CreateAssignment(sessionIdToken, projectGuid, assignmentGuid, taskGuid, resourceGuid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPICreateResource(string sessionIdToken, Guid projectGuid, Guid resourceGuid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateResource", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.CreateResource(sessionIdToken, projectGuid, resourceGuid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPICreateLink(string sessionIdToken, Guid projectGuid, Guid linkGuid, Guid predecessorTaskGuid, Guid successorTaskGuid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateLink", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.CreateLink(sessionIdToken, projectGuid, linkGuid, predecessorTaskGuid, successorTaskGuid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPIDeleteData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteData", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.DeleteData(sessionIdToken, projectGuid, entityType, entityGuid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPIUndo(string sessionIdToken, Guid projectGuid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("Undo", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.Undo(sessionIdToken, projectGuid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPIRedo(string sessionIdToken, Guid projectGuid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("Redo", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.Redo(sessionIdToken, projectGuid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPIIndentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("IndentTask", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.IndentTask(sessionIdToken, projectGuid, taskGuid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPIOutdentTask(string sessionIdToken, Guid projectGuid, Guid taskGuid, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("OutdentTask", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.OutdentTask(sessionIdToken, projectGuid, taskGuid, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPIUpdateData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid, object workerData, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateData", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.UpdateData(sessionIdToken, projectGuid, entityType, entityGuid, propertyId, winProjPid, workerData, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public object EngineAPIReadData(string sessionIdToken, Guid projectGuid, EntityType entityType, Guid entityGuid, string propertyId, int winProjPid)
	{
		object retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadData", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				retval = engineAPI.ReadData(sessionIdToken, projectGuid, entityType, entityGuid, propertyId, winProjPid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectSetOrClearBaseline(string sessionIdToken, Guid projectUid, string serializedTextConverterConfiguration, int changeNumber, int baselineNum, bool clear)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("SetOrClearBaseline", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.SetOrClearBaseline(sessionIdToken, projectUid, serializedTextConverterConfiguration, changeNumber, baselineNum, clear);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void EngineAPISetBaseline(string sessionIdToken, Guid projectGuid, int baselineNum, int changeNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetBaseline", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				EngineAPI engineAPI = new EngineAPI(base.Context);
				engineAPI.SetBaseline(sessionIdToken, projectGuid, baselineNum, changeNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ViewGetAllProjectFieldsAndTypesTyped(Guid table_uid)
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllProjectFieldsAndTypesTyped", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetAllProjectFieldsAndTypesTyped(table_uid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ViewGetAllResRegFieldsAndTypesTyped()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllResRegFieldsAndTypesTyped", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetAllResRegFieldsAndTypesTyped();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ViewGetViewReportsByType(ViewConstants.ViewType viewType, Guid tsUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetViewReportsByType", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetViewReportsByType(viewType, tsUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid WinProjGetEGlobalProjectGuid()
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("GetEGlobalProjectGuid", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetEGlobalProjectGuid();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string PlannerQueueCreateBaselineOrTemporarySolution(Guid analysisUid, Guid optimizerSolutionUid, Guid oldSolutionUid, string[] solutionOptions, string solutionGridChangesJson, string[] costPerRoleValues)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("PlannerQueueCreateBaselineOrTemporarySolution", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.PlannerQueueCreateBaselineOrTemporarySolution(analysisUid, optimizerSolutionUid, oldSolutionUid, solutionOptions, solutionGridChangesJson, costPerRoleValues);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerGetPlannerSolutionReportJSON(int reportType, Guid analysisUid, Guid solutionUid, string[] sortColNames, bool[] sortColOrders, Guid[] projUids, Guid[] roleUids, string fromDate, string toDate)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetPlannerSolutionReportJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.GetPlannerSolutionReportJSON(reportType, analysisUid, solutionUid, sortColNames, sortColOrders, projUids, roleUids, fromDate, toDate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerGetPlannerRequestAvailabilityReportJSON(Guid analysisUid, Guid solutionUid, Guid[] projUids, Guid[] roleUids, string fromDate, string toDate, Guid viewUid, string[] sortColNames, bool[] sortColOrders, int sortGridType, long utcOffsetTicks)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetPlannerRequestAvailabilityReportJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.GetPlannerRequestAvailabilityReportJSON(analysisUid, solutionUid, projUids, roleUids, fromDate, toDate, viewUid, sortColNames, sortColOrders, sortGridType, utcOffsetTicks);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void PlannerUpdateSolutionProperties(Guid solutionUid, string solutionName, bool temporary)
	{
		base.Invoker.InvokeBusinessObjectMethod("PlannerUpdateSolutionProperties", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				optimizer.PlannerUpdateSolutionProperties(solutionUid, solutionName, temporary);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Guid PlannerGetTemporarySolutionUid(Guid optimizerSolutionUid)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("PlannerGetTemporarySolutionUid", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.PlannerGetTemporarySolutionUid(optimizerSolutionUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerSolutionDataSet OptimizerReadOptimizerSolutions(Guid analysisUid, Guid[] solutionUids)
	{
		OptimizerSolutionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadOptimizerSolutions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadOptimizerSolutions(analysisUid, solutionUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid OptimizerGetTemporaryOptimizerSolutionUid(Guid analysisUid)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("GetTemporaryOptimizerSolutionUid", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.GetTemporaryOptimizerSolutionUid(analysisUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PlannerSolutionDataSet PlannerReadSolutions(Guid optimizerSolutionUid, Guid[] solutionUids)
	{
		PlannerSolutionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("PlannerReadSolutions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.PlannerReadSolutions(optimizerSolutionUid, solutionUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerMetricValue[] OptimizerReadMetricsValuesForOptimizerSolutions(Guid analysisUid, Guid[] solutionUIDs)
	{
		OptimizerMetricValue[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadMetricsValuesForOptimizerSolutions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadMetricsValuesForOptimizerSolutions(analysisUid, solutionUIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerMetricValue[] OptimizerReadMetricsValuesForPlannerSolutions(Guid analysisUid, Guid[] solutionUIDs)
	{
		OptimizerMetricValue[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadMetricsValuesForPlannerSolutions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadMetricsValuesForPlannerSolutions(analysisUid, solutionUIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PDPItem[] WorkflowReadPDPsForProject(Guid proj_uid)
	{
		PDPItem[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPDPsForProject", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadPDPsForProject(proj_uid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataTable ProjectReadIssueAndRiskDataFromReportingStore(PWSListTemplateType templateType)
	{
		DataTable retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadIssueAndRiskDataFromReportingStore", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadIssueAndRiskDataFromReportingStore(templateType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueSynchronizeSPList(Guid jobUid, Guid projectUid, PWSListTemplateType templateType)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueSynchronizeSPList", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueSynchronizeSPList(jobUid, projectUid, templateType);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerQueueCreateOptimizerSolutionJSON(Guid analysisUid, Guid oldSolutionUid, string solutionName, Guid[] constraintUids, string[] constraintLimits, OptimizerSolutionUpdate[] solutionUpdates, bool useDependencies, bool reloadConstraints, bool isTemporary, bool isBaseline)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateOptimizerSolutionJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.QueueCreateOptimizerSolutionJSON(analysisUid, oldSolutionUid, solutionName, constraintUids, constraintLimits, solutionUpdates, useDependencies, reloadConstraints, isTemporary, isBaseline);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerGetOptimizerSolutionDashboardJSON(Guid solutionUid, Guid[] constraintUids, bool refreshConstraints, string[] sortColNames, bool[] sortColOrders, Guid[] compareToProjUids, int[] compareToProjStatuses, Guid viewUid, long utcOffsetTicks)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetOptimizerSolutionDashboardJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.GetOptimizerSolutionDashboardJSON(solutionUid, constraintUids, refreshConstraints, sortColNames, sortColOrders, compareToProjUids, compareToProjStatuses, viewUid, utcOffsetTicks);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerGetPlannerSolutionDashboardJSON(Guid solutionUid, Guid viewUid, string[] sortColNames, bool[] sortColOrders, string compareToProjectStatusesJson, string unchangedStartDatesJson, long utcOffsetTicks)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetPlannerSolutionDashboardJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.GetPlannerSolutionDashboardJSON(solutionUid, viewUid, sortColNames, sortColOrders, compareToProjectStatusesJson, unchangedStartDatesJson, utcOffsetTicks);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectImpactDataSet ProjectReadProjectImpactsForPWA(Guid projectUid, Guid pdpUid, Guid webPartUid)
	{
		ProjectImpactDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectImpactsForPWA", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectImpactsForPWA(projectUid, pdpUid, webPartUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueUpdateProjectImpactsForPWA(Guid jobUid, Guid sessionUid, ProjectImpactDataSet projectImpactDataSet, Guid pdpUid, Guid webPartUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateProjectImpactsForPWA", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueUpdateProjectImpactsForPWA(jobUid, sessionUid, projectImpactDataSet, pdpUid, webPartUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public bool OptimizerUpdateOptimizerAnalysisMetrics(Guid analysisUid, Guid[] metricUIDs, int metricType, int metricUsage)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("UpdateOptimizerAnalysisMetrics", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.UpdateOptimizerAnalysisMetrics(analysisUid, metricUIDs, metricType, metricUsage);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerGetOptimizerSolutionTotalsMetricJSON(Guid analysisUid, Guid solutionUid, bool forOptimizer)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetOptimizerSolutionTotalsMetricJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.GetOptimizerSolutionTotalsMetricJSON(analysisUid, solutionUid, forOptimizer);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataTable OptimizerReadOptimizerAnalysisMetrics(Guid analysisUid, int metricType, int metricUsage)
	{
		DataTable retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadOptimizerAnalysisMetrics", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadOptimizerAnalysisMetrics(analysisUid, metricType, metricUsage);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectValidateRequiredProjectSummaryData(Guid projectUid, int validationLevel)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ValidateRequiredProjectSummaryData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ValidateRequiredProjectSummaryData(projectUid, validationLevel);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void WorkflowUpdateWorkflowStatus(WorkflowDataSet workflowDS)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateWorkflowStatus", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.UpdateWorkflowStatus(workflowDS);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void WorkflowRegisterForEvent(Guid instanceUid, string eventName, Guid correlationId, Guid subscriptionUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("RegisterForEvent", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.RegisterForEvent(instanceUid, eventName, correlationId, subscriptionUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void WorkflowUnregisterForEvent(Guid subscriptionUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("UnregisterForEvent", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.UnregisterForEvent(subscriptionUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int WorkflowGetEventSubscriptionCount(Guid instanceUid, string eventName, Guid correlationId)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetEventSubscriptionCount", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.GetEventSubscriptionCount(instanceUid, eventName, correlationId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string WorkflowReadCurrentWorkflowStage(Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCurrentWorkflowStage", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadCurrentWorkflowStage(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UserDelegationActivateDelegation(Guid delegationUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("ActivateDelegation", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				UserDelegation userDelegation = new UserDelegation(base.Context);
				userDelegation.ActivateDelegation(delegationUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UserDelegationDeactivateDelegation(Guid resUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeactivateDelegation", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				UserDelegation userDelegation = new UserDelegation(base.Context);
				userDelegation.DeactivateDelegation(resUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet UserDelegationReadDelegableResources()
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDelegableResources", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageMyDelegations, PSSecurityGlobalPermission.ManageMyResourceDelegations);
			},
			delegate
			{
				UserDelegation userDelegation = new UserDelegation(base.Context);
				retval = userDelegation.ReadDelegableResources();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UserDelegationDeleteDelegationsBefore(DateTime endDate)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteDelegationsBefore", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				UserDelegation userDelegation = new UserDelegation(base.Context);
				userDelegation.DeleteDelegationsBefore(endDate);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet UserDelegationReadManageableResources()
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadManageableResources", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageMyResourceDelegations);
			},
			delegate
			{
				UserDelegation userDelegation = new UserDelegation(base.Context);
				retval = userDelegation.ReadManageableResources();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerGetOptimizerAnalysisSelectedProjectsJSON(Guid[] projectUids, Guid viewUid, string[] sortColumnNames, bool[] sortColumnOrders, long utcOffsetTicks)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetOptimizerAnalysisSelectedProjectsJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.GetOptimizerAnalysisSelectedProjectsJSON(projectUids, viewUid, sortColumnNames, sortColumnOrders, utcOffsetTicks);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PlannerSolutionDataSet OptimizerReadPlannerEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid)
	{
		PlannerSolutionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPlannerEfficientFrontier", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadPlannerEfficientFrontier(analysisUid, selectedSolutionUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet QueueSystemReadAllJobStatusForCorrelation(Guid correlationUid)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAllJobStatusForCorrelation", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadAllJobStatusForCorrelation(correlationUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] DriverGetDriverUidsWithProjectImpactValues()
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetDriverUidsWithProjectImpactValues", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManagePrioritizations, PSSecurityGlobalPermission.ManageDrivers);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				retval = driver.GetDriverUidsWithProjectImpactValues();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string WorkflowReadProjectListByEnterpriseProjectTypeJSON(Guid enterpriseProjectTypeUid, string[] sortColumnNames, bool[] sortColumnOrders)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectListByEnterpriseProjectTypeJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadProjectListByEnterpriseProjectTypeJSON(enterpriseProjectTypeUid, sortColumnNames, sortColumnOrders);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public OptimizerSolutionDataSet OptimizerReadEfficientFrontier(Guid analysisUid, Guid selectedSolutionUid)
	{
		OptimizerSolutionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEfficientFrontier", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.ReadEfficientFrontier(analysisUid, selectedSolutionUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string DriverNormalizePriorityValuesJSON(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("NormalizePriorityValuesJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePrioritizations);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				retval = driver.NormalizePriorityValuesJSON(prioritizationUid, keyUids, percentValues, percentValuesLocalized);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerQueueRefreshPlannerData(Guid analysisUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueueRefreshPlannerData", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.QueueRefreshPlannerData(analysisUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet WorkflowReadDependenciesOnPDP(Guid pdpUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDependenciesOnPDP", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadDependenciesOnPDP(pdpUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string StatusingReadStatusApprovalHistoryForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter, string fromDate, string toDate)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusApprovalHistoryForGridJson", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewApprovals);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusApprovalHistoryForGridJson(gridSerializerArgs, filter, fromDate, toDate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusingDeleteStatusApprovalHistories(Guid[] historyUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteStatusApprovalHistories", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.DeleteStatusApprovalHistories(historyUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public LookupTableDataSet LookupTableReadLocalLookupTablesByUids(Guid projUid, Guid[] ltUidList)
	{
		LookupTableDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLocalLookupTablesByUids", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				retval = lookupTable.ReadLocalLookupTablesByUids(projUid, ltUidList);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string[] ProjectProcessProjectsToOpenFromProjectCenter(Guid[] projectUids, bool openReadOnly)
	{
		string[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ProcessProjectsToOpenFromProjectCenter", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ProcessProjectsToOpenFromProjectCenter(projectUids, openReadOnly);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet StatusReportsReadUsersForStatusReports()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUsersForStatusReports", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadUsersForStatusReports();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void WorkflowCleanUpDeletedPDPUsage(Guid pdpUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("CleanUpDeletedPDPUsage", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				workflow.CleanUpDeletedPDPUsage(pdpUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DriverDataSet DriverReadDriverImpactStatements(Guid[] driverUidList)
	{
		DriverDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDriverImpactStatements", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageDrivers, PSSecurityGlobalPermission.ManagePrioritizations, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				retval = driver.ReadDriverImpactStatements(driverUidList);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ResourceGetTeamBuilderTeamForGridJson(string queryInfoClassName, Guid projectUid, int store)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetTeamBuilderTeamForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GetTeamBuilderTeamForGridJson(queryInfoClassName, projectUid, store);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet AdminReadSubwebNames(Guid[] webAppUids)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadSubwebNames", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(true, true);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadSubwebNames(webAppUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string StatusingReadTeamTasksForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTeamTasksForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadTeamTasksForGridJson(gridSerializerArgs, viewUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusingUpdateTeamTasks(string updateXml)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateTeamTasks", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.UpdateTeamTasks(updateXml);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int PlannerGetAnalysisResourceCount(Guid roleCustomFieldGuid, string projUids, Guid deptGuid, Guid rbsGuid)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetAnalysisResourceCount", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.GetAnalysisResourceCount(roleCustomFieldGuid, projUids, deptGuid, rbsGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ViewGetResourceAssignmentFieldsAndTypesTyped()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceAssignmentFieldsAndTypesTyped", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetResourceAssignmentFieldsAndTypesTyped();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid ProjectGetEnterpriseStandardCalendarUid()
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("GetEnterpriseStandardCalendarUid", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetEnterpriseStandardCalendarUid();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ResourceGetResourceCenterResourceSelectionDataJson(string resUids)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceCenterResourceSelectionDataJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GetResourceCenterResourceSelectionDataJson(resUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ProjectIsMasterProject(Guid projectUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsMasterProject", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.IsMasterProject(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string WorkflowReadEptForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEptForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadEptForGridJson(gridSerializerArgs, filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerGetPrioritiesUsingCustomFieldsGridJson(JsGridSerializerArguments gridSerializerArgs, Guid analysisUid, Guid[] addedCustomFieldUids, Guid[] removedCustomFieldUids, string changesJson)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetPrioritiesUsingCustomFieldsGridJson", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.GetPrioritiesUsingCustomFieldsGridJson(gridSerializerArgs, analysisUid, addedCustomFieldUids, removedCustomFieldUids, changesJson);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string OptimizerQueueUpdateAnalysisPriorityDataJson(Guid analysisUid, AnalysisPriorityData[] priorityData)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateAnalysisPriorityDataJson", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.QueueUpdateAnalysisPriorityDataJson(analysisUid, priorityData);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimeSheetSettingsAndPeriodDataSet TimeSheetReadTimeSheetSettingsAndPeriod(Guid? requestedTimeSheetUid, Guid? requestedTimePeriodUid, DateTime? requestedDate)
	{
		TimeSheetSettingsAndPeriodDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimeSheetSettingsAndPeriod", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadTimeSheetSettingsAndPeriod(requestedTimeSheetUid, requestedTimePeriodUid, requestedDate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDrillDownInfo GetProjectDrilldownInformation(Guid projectUid, string userPropToClear, int returnLocationId, bool useProjectVisibilityMode)
	{
		ProjectDrillDownInfo retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectDrilldownInformation", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				DrilldownRouting drilldownRouting = new DrilldownRouting(base.Context);
				retval = drilldownRouting.GetProjectDrilldownInformation(projectUid, userPropToClear, returnLocationId, useProjectVisibilityMode);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectFieldInfo WorkflowGetProjectFieldPartInformation(Guid projectUid, Guid[] fieldUids, Guid pdpUid, Guid storageKey, int pageLCID)
	{
		ProjectFieldInfo retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectFieldPartInformation", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.GetProjectFieldPartInformation(projectUid, fieldUids, pdpUid, storageKey, pageLCID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PDPFeatureInfo WorkflowGetPDPFeatureInformation(Guid projectUid)
	{
		PDPFeatureInfo retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetPDPFeatureInformation", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.GetPDPFeatureInformation(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] SecurityFilterUserObjectListPermission(Guid categoryPermissionUid, Guid objectTypeUid, Guid[] objectUids)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("FilterUserObjectListPermission", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.FilterUserObjectListPermission(categoryPermissionUid, objectTypeUid, objectUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet WorkflowReadProjectEntitiesForEPT(Guid entepriseProjectTypeUid)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectEntitiesForEPT", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.NewProject);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Workflow workflow = new Microsoft.Office.Project.Server.BusinessLayer.Workflow(base.Context);
				retval = workflow.ReadProjectEntitiesForEPT(entepriseProjectTypeUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string SecurityReadUserEffectiveRightsJson(int permissionType, Guid resUid, Guid securityObjectUid, int viewType)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUserEffectiveRightsJson", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadUserEffectiveRightsJson(permissionType, resUid, securityObjectUid, viewType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ResourcePlanUIGetResourcePlansForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourcePlansForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ResourcePlanUI resourcePlanUI = new ResourcePlanUI(base.Context);
				retval = resourcePlanUI.GetResourcePlansForGridJson(gridSerializerArgs, viewUid, projUid, dateRangeFrom, dateRangeTo, scaleUnits, dateRangeUnits);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ResourcePlanUISaveResourcePlans(string ChangesJson, Guid ProjUid, Guid ViewUid, int Utilization, string UtilizationDate, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool publish)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("SaveResourcePlans", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				ResourcePlanUI resourcePlanUI = new ResourcePlanUI(base.Context);
				retval = resourcePlanUI.SaveResourcePlans(ChangesJson, ProjUid, ViewUid, Utilization, UtilizationDate, dateRangeFrom, dateRangeTo, scaleUnits, dateRangeUnits, publish);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ResourcePlanUIWaitForAndCheckOutResourcePlan(Guid ProjUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("WaitForAndCheckOutResourcePlan", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				ResourcePlanUI resourcePlanUI = new ResourcePlanUI(base.Context);
				retval = resourcePlanUI.WaitForAndCheckOutResourcePlan(ProjUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DriverUpdatePriorityValuesManual(Guid prioritizationUid, Guid[] keyUids, double[] percentValues, string[] percentValuesLocalized)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdatePriorityValuesManual", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePrioritizations);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				driver.UpdatePriorityValuesManual(prioritizationUid, keyUids, percentValues, percentValuesLocalized);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string ResourcePlanUIReadResourcePlansCalcData(Guid ProjUid, Guid ViewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourcePlansCalcData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				ResourcePlanUI resourcePlanUI = new ResourcePlanUI(base.Context);
				retval = resourcePlanUI.ReadResourcePlansCalcData(ProjUid, ViewUid, dateRangeFrom, dateRangeTo, scaleUnits, dateRangeUnits);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void TimeSheetProcessGridUpdates(Guid prdUid, Guid tsUid, string changesJson, string viewOptionsJson, bool submit, Guid nextApproverUid, string comment, Guid[] submitLines, string tsName, string tsComment)
	{
		base.Invoker.InvokeBusinessObjectMethod("ProcessGridUpdates", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.ProcessGridUpdates(prdUid, tsUid, changesJson, viewOptionsJson, submit, nextApproverUid, comment, submitLines, tsName, tsComment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet SecurityReadEffectiveCategoryPermissionsOnObjects(Guid objTypeUid, Guid[] objUids)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEffectiveCategoryPermissionsOnObjects", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadEffectiveCategoryPermissionsOnObjects(objTypeUid, objUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetLineClassDataSet AdminReadLineClassesForUser(Guid resourceUid, TimesheetEnum.LineClassType type, TimesheetEnum.LineClassState classState)
	{
		TimesheetLineClassDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLineClassesForUser", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadLineClassesForUser(resourceUid, type, classState);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool AdminGetDatabaseReadOnlyState()
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("GetDatabaseReadOnlyState", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetDatabaseReadOnlyState();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectReadServerTimelineDataForJSON(Guid projUid, DataStoreEnum storeId)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadServerTimelineDataForJSON", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadServerTimelineDataForJSON(projUid, storeId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadProjectListForTimeline()
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectListForTimeline", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectListForTimeline();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectReadTasksForTimeline(Guid projectUid, string viewName, int storeId)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTasksForTimeline", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadTasksForTimeline(projectUid, viewName, storeId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectSaveTasksForTimeline(Guid projectUid, string viewName, string tlViewData)
	{
		base.Invoker.InvokeBusinessObjectMethod("SaveTasksForTimeline", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.SaveTasksForTimeline(projectUid, viewName, tlViewData);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet SecurityReadSPGroupLinkInfo()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadSPGroupLinkInfo", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadSPGroupLinkInfo();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet QueueSystemReadAllJobStatusUI(QueueConstants.JobState[] jobStates, QueueConstants.QueueMsgType[] messageTypes, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAllJobStatusUI", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadAllJobStatusUI(jobStates, messageTypes, fromDate, toDate, maxRows, includeWaitTime, defaultProjName, defaultOwnerName, sortColumn, sortOrder);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet QueueSystemReadProjectJobStatusUI(Guid[] projectGUIDs, QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionStates, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectJobStatusUI", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadProjectJobStatusUI(projectGUIDs, messageTypes, JobCompletionStates, fromDate, toDate, maxRows, includeWaitTime, defaultProjName, defaultOwnerName, sortColumn, sortOrder);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet QueueSystemReadMyJobStatusUI(QueueConstants.QueueMsgType[] messageTypes, QueueConstants.JobState[] JobCompletionState, DateTime fromDate, DateTime toDate, int maxRows, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadMyJobStatusUI", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadMyJobStatusUI(messageTypes, JobCompletionState, fromDate, toDate, maxRows, includeWaitTime, defaultProjName, defaultOwnerName, sortColumn, sortOrder);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ResourceGetTeamBuilderResourcesForGridJson(JsGridSerializerArguments gridSerializerArgs, string queryInfoClassName, Guid matchFilterResourceUid, Guid viewUid, int store, bool clearPersistedProperties)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetTeamBuilderResourcesForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GetTeamBuilderResourcesForGridJson(gridSerializerArgs, queryInfoClassName, matchFilterResourceUid, viewUid, store, clearPersistedProperties);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ResourceCheckResourceHasAssignResourcesPermission()
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("CheckResourceHasAssignResourcesPermission", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.CheckResourceHasAssignResourcesPermission();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ResourceFindValidDefaultAssignmentOwnerResources(string query)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("FindValidDefaultAssignmentOwnerResources", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.FindValidDefaultAssignmentOwnerResources(query);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ResourceFindValidTimesheetManagerResources(string query, Guid timesheetSubject)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("FindValidTimesheetManagerResources", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.FindValidTimesheetManagerResources(query, timesheetSubject);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ResourceGetResourceAssignmentsForGridJson(JsGridSerializerArguments gridSerializerArgs, bool includeSummaryTasks, bool timephased, Guid[] resourceUids, Guid viewUid, int store, string serializedDateEarliest, string serializedDateLatest, bool clearPersistedProperties, bool isOvertimeWorkEnabled, bool isScheduledWorkEnabled)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceAssignmentsForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GetResourceAssignmentsForGridJson(gridSerializerArgs, includeSummaryTasks, timephased, resourceUids, viewUid, store, serializedDateEarliest, serializedDateLatest, clearPersistedProperties, isOvertimeWorkEnabled, isScheduledWorkEnabled);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int ResourceReadResourceCount(int resourceFilter)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceCount", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.CleanupProjectServerDatabase, PSSecurityGlobalPermission.ViewProjectCenter, PSSecurityGlobalPermission.ViewProjectView);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResourceCount(resourceFilter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ResourceReadResourceListAll()
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceListAll", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResourceListAll();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ResourceReadUserListAll()
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUserListAll", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageUsersAndGroups, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadUserListAll();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ResourceReadUserSummary(Guid resourceUid)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUserSummary", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadUserSummary(resourceUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ResourceReadCurrentUserSummary()
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCurrentUserSummary", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadCurrentUserSummary();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ResourceReadUserSummariesFilterByNameOrEmail(string filter)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUserSummariesFilterByNameOrEmail", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadUserSummariesFilterByNameOrEmail(filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ResourceReadUserSummariesAll()
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUserSummariesAll", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadUserSummariesAll();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ResourceUserGuidsToNames(Guid[] resGuids)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserGuidsToNames", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.UserGuidsToNames(resGuids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ResourceGuidsToNames(Guid[] resGuids)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GuidsToNames", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GuidsToNames(resGuids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ResourceUserNamesToGuids(string[] resNames)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserNamesToGuids", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.UserNamesToGuids(resNames);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int ResourceReadResourceCountUsingCategoryPermissionCheck(bool usersOnly, Guid[] projUids)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceCountUsingCategoryPermissionCheck", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResourceCountUsingCategoryPermissionCheck(usersOnly, projUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ResourceReadUserListUsingCategoryPermissionCheck(ResourceActiveFilter filter, Guid[] projUids)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUserListUsingCategoryPermissionCheck", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadUserListUsingCategoryPermissionCheck(filter, projUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ResourceGuidsToNamesUsingCategoryPermissionCheck(Guid[] resGuids, Guid[] projUids)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GuidsToNamesUsingCategoryPermissionCheck", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GuidsToNamesUsingCategoryPermissionCheck(resGuids, projUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ResourceUserNamesToGuidsForTimesheet(string[] resNames, Guid tsUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserNamesToGuidsForTimesheet", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.UserNamesToGuidsForTimesheet(resNames, tsUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ResourceUpdateResourceAndAuthorization(ResourceDataSet resources, ResourceAuthorizationDataSet users, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateResourceAndAuthorization", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.UpdateResourceAndAuthorization(resources, users, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ResourceDeleteResourcesCleanup(Guid[] rscsList)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteResourcesCleanup", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.DeleteResourcesCleanup(rscsList);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string ResourcePlanUpdateResourcePlan(string newResourcesJson, string removedResourcesJson, Guid projUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateResourcePlan", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				retval = resourcePlan.UpdateResourcePlan(newResourcesJson, removedResourcesJson, projUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourcePlanDataSet ResourcePlanGetResourcesInPlan(Guid projectUid)
	{
		ResourcePlanDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourcesInPlan", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				retval = resourcePlan.GetResourcesInPlan(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet RulesGetProjectsForOwner()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectsForOwner", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.GetProjectsForOwner();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet RulesGetMgrResourcesOrderByName()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetMgrResourcesOrderByName", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.GetMgrResourcesOrderByName();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet RulesReadRulesSummaryForMgr()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadRulesSummaryForMgr", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.ReadRulesSummaryForMgr();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet RulesReadProjectsForRule(Guid ruleUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectsForRule", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.ReadProjectsForRule(ruleUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet RulesReadRevertedProjectsForRule(Guid ruleUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadRevertedProjectsForRule", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.ReadRevertedProjectsForRule(ruleUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet RulesReadResourcesForRule(Guid ruleUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourcesForRule", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.ReadResourcesForRule(ruleUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet RulesReadRevertedResourcesForRule(Guid ruleUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadRevertedResourcesForRule", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.ReadRevertedResourcesForRule(ruleUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet RulesReadDelegToResourcesForRule(Guid ruleUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDelegToResourcesForRule", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.ReadDelegToResourcesForRule(ruleUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet RulesReadRevertedDelegToResourcesForRule(Guid ruleUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadRevertedDelegToResourcesForRule", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.ReadRevertedDelegToResourcesForRule(ruleUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void RulesReplaceRule(Guid ruleUID, RulesDataSet ds)
	{
		base.Invoker.InvokeBusinessObjectMethod("ReplaceRule", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				rules.ReplaceRule(ruleUID, ds);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void RulesCopyRule(Guid ruleUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("CopyRule", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				rules.CopyRule(ruleUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public RulesDataSet RulesReadRule(Guid ruleUID)
	{
		RulesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadRule", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.ReadRule(ruleUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public RulesFieldListDataSet RulesReadRulesFieldList(int lcid)
	{
		RulesFieldListDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadRulesFieldList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				retval = rules.ReadRulesFieldList(lcid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void RulesCreateRules(RulesDataSet ds)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateRules", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				rules.CreateRules(ds);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void RulesDeleteRules(Guid[] ruleUIDs)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteRules", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				rules.DeleteRules(ruleUIDs);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void RulesQueueProcessRule(Guid jobUID, Guid ruleUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueProcessRule", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				rules.QueueProcessRule(jobUID, ruleUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void RulesQueueProcessAllRules(Guid jobUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueProcessAllRules", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageRules);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Rules rules = new Microsoft.Office.Project.Server.BusinessLayer.Rules(base.Context);
				rules.QueueProcessAllRules(jobUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet SecurityReadUserGrantedGlobalPermissions()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUserGrantedGlobalPermissions", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadUserGrantedGlobalPermissions();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityGroupsDataSet SecurityReadGroupSummariesAll()
	{
		SecurityGroupsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadGroupSummariesAll", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadGroupSummariesAll();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityCategoriesDataSet SecurityReadCategorySummariesAll()
	{
		SecurityCategoriesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCategorySummariesAll", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadCategorySummariesAll();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityGroupsDataSet SecurityReadGroupListUsingCategoryPermissionCheck(Guid[] projUids)
	{
		SecurityGroupsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadGroupListUsingCategoryPermissionCheck", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadGroupListUsingCategoryPermissionCheck(projUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityTemplatesDataSet SecurityReadTemplateGlobalPermissions(Guid templateUid)
	{
		SecurityTemplatesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTemplateGlobalPermissions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadTemplateGlobalPermissions(templateUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityTemplatesDataSet SecurityReadTemplateCategoryPermissions(Guid templateUid)
	{
		SecurityTemplatesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTemplateCategoryPermissions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageSecurity, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadTemplateCategoryPermissions(templateUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SecurityTemplatesDataSet SecurityReadTemplateSummariesAll()
	{
		SecurityTemplatesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTemplateSummariesAll", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.ReadTemplateSummariesAll();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SecuritySetPermissionMode(Microsoft.Office.Project.Server.Library.Security.PermissionMode newMode)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetPermissionMode", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				security.SetPermissionMode(newMode);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string StatusingReadStatusApprovalsForProjectForGridJson(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusApprovalsForProjectForGridJson", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusApprovalsForProjectForGridJson(gridSerializerArgs, fromDate, toDate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string StatusingReadStatusApprovalsForProjectForGridJson2(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate, int durationFormat, int workFormat, int filter)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusApprovalsForProjectForGridJson2", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusApprovalsForProjectForGridJson2(gridSerializerArgs, fromDate, toDate, durationFormat, workFormat, filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusingUpdateApprovalCenterItems(string approvals, bool accept, Guid nextApprover, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateApprovalCenterItems", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewApprovals);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.UpdateApprovalCenterItems(approvals, accept, nextApprover, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingTaskContactDataSet StatusingReadTaskContacts(Guid taskGuid, Guid assnGuid)
	{
		StatusingTaskContactDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTaskContacts", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadTaskContacts(taskGuid, assnGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingDataSet StatusingReadStatusForStatusingViews(Guid assnid, DateTime mindate, DateTime maxdate)
	{
		StatusingDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusForStatusingViews", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusForStatusingViews(assnid, mindate, maxdate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingDataSet StatusingReadTeamStatusForStatusingViews(DateTime mindate, DateTime maxdate)
	{
		StatusingDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTeamStatusForStatusingViews", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadTeamStatusForStatusingViews(mindate, maxdate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingTaskLinksDataSet StatusingReadWssLinksForTask(Guid projectUid, Guid taskUid)
	{
		StatusingTaskLinksDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWssLinksForTask", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadWssLinksForTask(projectUid, taskUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet StatusingReadTaskDataForAddTask(Guid projguid, Guid taskguid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTaskDataForAddTask", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadTaskDataForAddTask(projguid, taskguid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public LookupTableDataSet StatusingReadLookupTableForProjectCustomField(Guid projGuid, Guid cfGuid)
	{
		LookupTableDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLookupTableForProjectCustomField", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadLookupTableForProjectCustomField(projGuid, cfGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public LookupTableDataSet StatusingReadLookupTableForEnterpriseCustomField(Guid projGuid, Guid cfGuid, int lcid)
	{
		LookupTableDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLookupTableForEnterpriseCustomField", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadLookupTableForEnterpriseCustomField(projGuid, cfGuid, lcid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string StatusingSendGridUpdatesForNodeConsistency(string unvalidatedChangesJson, string validatedChangesJson, string projectAssignmentsMap, bool compressGuids, string timephasedStart, string timephasedEnd, int durationType, int workType, int dateFormat, bool doSave)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("SendGridUpdatesForNodeConsistency", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.SendGridUpdatesForNodeConsistency(unvalidatedChangesJson, validatedChangesJson, projectAssignmentsMap, compressGuids, timephasedStart, timephasedEnd, durationType, workType, dateFormat, doSave);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string StatusingSubmitStatusJson(Guid[] updateGuids, string comment)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("SubmitStatusJson", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.SubmitStatusJson(updateGuids, comment);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool StatusingCheckSubmittedStatusApprovals(Guid projUid, out int submittedTransactions, out int processingTransactions)
	{
		bool retval = false;
		int submittedTransactions_ = 0;
		int processingTransactions_ = 0;
		base.Invoker.InvokeBusinessObjectMethod("CheckSubmittedStatusApprovals", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.CheckSubmittedStatusApprovals(projUid, out submittedTransactions_, out processingTransactions_);
			}
		});
		submittedTransactions = submittedTransactions_;
		processingTransactions = processingTransactions_;
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusReportsCreateRequest(StatusReportsDataSet ds)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateRequest", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.EditStatusReportRequest);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				statusReports.CreateRequest(ds);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusReportsDataSet StatusReportsReadRequests(Guid[] srUid, SRConstants.ReadMode readMode, bool ReadInactive)
	{
		StatusReportsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadRequests", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadRequests(srUid, readMode, ReadInactive);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusReportsDataSet StatusReportsReadRequestSummaries(SRConstants.ReadMode readMode)
	{
		StatusReportsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadRequestSummaries", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadRequestSummaries(readMode);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusReportsUpdateRequest(StatusReportsDataSet dsNew)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateRequest", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.EditStatusReportRequest);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				statusReports.UpdateRequest(dsNew);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusReportsCreateResponse(StatusReportsDataSet ds)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateResponse", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				statusReports.CreateResponse(ds);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusReportsDataSet StatusReportsReadResponses(Guid[] srRespUid)
	{
		StatusReportsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResponses", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadResponses(srRespUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusReportsUpdateResponse(StatusReportsDataSet ds)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateResponse", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				statusReports.UpdateResponse(ds);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusReportsDataSet StatusReportsReadAvailablePeriods(Guid srUid, Guid resUid)
	{
		StatusReportsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAvailablePeriods", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.EditStatusReportRequest, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadAvailablePeriods(srUid, resUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet StatusReportsReadMergedResponses(string csvRespUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadMergedResponses", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.EditStatusReportRequest);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadMergedResponses(csvRespUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet StatusReportsReadMatchingResponses(Guid srUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadMatchingResponses", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.EditStatusReportRequest);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadMatchingResponses(srUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet StatusReportsReadUnmatchedResponses(Guid srUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUnmatchedResponses", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.EditStatusReportRequest);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadUnmatchedResponses(srUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusReportsMatchResponses(StatusReportsDataSet dsMatched)
	{
		base.Invoker.InvokeBusinessObjectMethod("MatchResponses", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				statusReports.MatchResponses(dsMatched);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusReportsDataSet StatusReportsReadArchivePageData()
	{
		StatusReportsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadArchivePageData", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadArchivePageData();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet StatusReportsReadDefaultSections()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDefaultSections", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.EditStatusReportRequest);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadDefaultSections();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet StatusReportsReadMiscResponses()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadMiscResponses", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				retval = statusReports.ReadMiscResponses();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void StatusReportsDeleteStatusReportsOlderThan(DateTime olderThanDate)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteStatusReportsOlderThan", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				StatusReports statusReports = new StatusReports(base.Context);
				statusReports.DeleteStatusReportsOlderThan(olderThanDate);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet TimeSheetReadCurrentAssignments(Guid tsUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCurrentAssignments", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadCurrentAssignments(tsUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet TimeSheetGetResourceTimesheetMgr(Guid resUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceTimesheetMgr", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.GetResourceTimesheetMgr(resUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PWAViewReportsDataSet ViewManagerReadView(Guid view_uid)
	{
		PWAViewReportsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ManagerReadView", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.ManagerReadView(view_uid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ViewCheckDuplicateViewName(int viewType, string viewName)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("CheckDuplicateViewName", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.CheckDuplicateViewName(viewType, viewName);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ViewFieldsDataSet ViewGetAllPortfolioFieldsAndTypesTyped()
	{
		ViewFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllPortfolioFieldsAndTypesTyped", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				View view = new View(base.Context);
				retval = view.GetAllPortfolioFieldsAndTypesTyped();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminQueueDeleteArchivedProjects(Guid[] projectUIDs, Guid[] archiveUIDs)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteArchivedProjects", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.QueueDeleteArchivedProjects(projectUIDs, archiveUIDs);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public AdminCheckedOutCalendarsDataSet AdminReadCheckedOutCalendars()
	{
		AdminCheckedOutCalendarsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCheckedOutCalendars", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCheckIns);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadCheckedOutCalendars();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public AdminCheckedOutCustomFieldsDataSet AdminReadCheckedOutCustomFields()
	{
		AdminCheckedOutCustomFieldsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCheckedOutCustomFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCheckIns);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadCheckedOutCustomFields();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public AdminCheckedOutLookupTablesDataSet AdminReadCheckedOutLookupTables()
	{
		AdminCheckedOutLookupTablesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCheckedOutLookupTables", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCheckIns);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadCheckedOutLookupTables();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public AdminCheckedOutProjectsDataSet AdminReadCheckedOutEnterpriseProjects()
	{
		AdminCheckedOutProjectsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCheckedOutEnterpriseProjects", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadCheckedOutEnterpriseProjects();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public AdminCheckedOutResourcesDataSet AdminReadCheckedOutEnterpriseResources()
	{
		AdminCheckedOutResourcesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCheckedOutEnterpriseResources", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCheckIns);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadCheckedOutEnterpriseResources();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public AdminCheckedOutResourcePlansDataSet AdminReadCheckedOutEnterpriseResourcePlans()
	{
		AdminCheckedOutResourcePlansDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCheckedOutEnterpriseResourcePlans", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCheckIns);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadCheckedOutEnterpriseResourcePlans();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string AdminReadFilteredProjects(Guid[] previouslyEnteredItems, string filter)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadFilteredProjects", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadFilteredProjects(previouslyEnteredItems, filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string AdminReadFilteredResources(Guid[] previouslyEnteredItems, string filter)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadFilteredResources", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadFilteredResources(previouslyEnteredItems, filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string AdminReadFilteredUsersAndGroups(Guid[] previouslyEnteredItems, string filter)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadFilteredUsersAndGroups", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadFilteredUsersAndGroups(previouslyEnteredItems, filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string AdminReadFilteredUsers(Guid[] previouslyEnteredItems, string filter)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadFilteredUsers", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadFilteredUsers(previouslyEnteredItems, filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminDeleteFiscalYears(int[] fiscalYears)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteFiscalYears", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.DeleteFiscalYears(fiscalYears);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public GanttSettingsDataSet AdminGetGanttSettingsForGridTyped()
	{
		GanttSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetGanttSettingsForGridTyped", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetGanttSettingsForGridTyped();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public GanttSchemesDataSet AdminReadGanttSchemes()
	{
		GanttSchemesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadGanttSchemes", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadGanttSchemes();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminRenameGanttScheme(Guid GanttSchemeUID, string NewName)
	{
		base.Invoker.InvokeBusinessObjectMethod("RenameGanttScheme", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.RenameGanttScheme(GanttSchemeUID, NewName);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int AdminUpdateGanttSettings(GanttSettingsDataSet dsDelta)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("UpdateGanttSettings", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.UpdateGanttSettings(dsDelta);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public GroupSettingsDataSet AdminGetGroupSettingsForGridTyped()
	{
		GroupSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetGroupSettingsForGridTyped", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetGroupSettingsForGridTyped();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public GroupSchemesDataSet AdminReadGroupSchemes()
	{
		GroupSchemesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadGroupSchemes", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats, PSSecurityGlobalPermission.ManageViews);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadGroupSchemes();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminRenameGroupScheme(Guid GroupSchemeUID, string NewName)
	{
		base.Invoker.InvokeBusinessObjectMethod("RenameGroupScheme", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.RenameGroupScheme(GroupSchemeUID, NewName);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int AdminUpdateGroupSettings(GroupSettingsDataSet dsDelta)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("UpdateGroupSettings", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageGanttChartAndGroupingFormats);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.UpdateGroupSettings(dsDelta);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet AdminGetAllProjectsAndWorkspaces()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllProjectsAndWorkspaces", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWindowsSharePointServices);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetAllProjectsAndWorkspaces();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet AdminGetAllProjectsAndWorkspacesExtended()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllProjectsAndWorkspacesExtended", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWindowsSharePointServices);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetAllProjectsAndWorkspacesExtended();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet AdminReadWssInstalledLanguagesAndWebTempalates()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWssInstalledLanguagesAndWebTempalates", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageWindowsSharePointServices, PSSecurityGlobalPermission.ManageWorkflow);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadWssInstalledLanguagesAndWebTempalates();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminSynchronizeMembershipForWssSites(Guid[] projectUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("SynchronizeMembershipForWssSites", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageWindowsSharePointServices);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SynchronizeMembershipForWssSites(projectUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminUpdateFiscalPeriods(FiscalPeriodDataSet dsDelta)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateFiscalPeriods", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageTimesheetAndFinancialPeriods);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateFiscalPeriods(dsDelta);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet AdminReadDBCleanableProjects(bool fFromWorking)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDBCleanableProjects", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadDBCleanableProjects(fFromWorking);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet AdminGetDBCleanableResources(string filter)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetDBCleanableResources", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetDBCleanableResources(filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WebAdminDataSet AdminReadServerConfigSettings()
	{
		WebAdminDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadServerConfigSettings", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadServerConfigSettings();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminUpdateServerConfigSettings(WebAdminDataSet settings)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateServerConfigSettings", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.UpdateServerConfigSettings(settings);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataTable AdminReadConflictingProjects(string sCurrency)
	{
		DataTable retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadConflictingProjects", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadConflictingProjects(sCurrency);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminSetServerCurrency(string sCurrency)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetServerCurrency", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageServerConfiguration);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetServerCurrency(sCurrency);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public bool AdminReadActualsProtected()
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("ReadActualsProtected", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadActualsProtected();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminSetResourceEmailLanguage(int emailLcid)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetResourceEmailLanguage", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetResourceEmailLanguage(emailLcid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int AdminGetResourceEmailLanguage()
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceEmailLanguage", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetResourceEmailLanguage();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public object AdminGetUserProperty(string propname)
	{
		object retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetUserProperty", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetUserProperty(propname);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminSetUserProperty(string propname, string propstring, object propdata)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetUserProperty", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.SetUserProperty(propname, propstring, propdata);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void AdminPersistUserWebpartProperties(string webpartId, string[] propnames, string[] propstrings, object[] propobjects)
	{
		base.Invoker.InvokeBusinessObjectMethod("PersistUserWebpartProperties", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				admin.PersistUserWebpartProperties(webpartId, propnames, propstrings, propobjects);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet AdminGetUserWebpartProperties(string webpartId)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetUserWebpartProperties", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetUserWebpartProperties(webpartId);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SiteMapDataSet AdminReadSiteMapTyped()
	{
		SiteMapDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadSiteMapTyped", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadSiteMapTyped();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int[] AdminGetAllRemindersCount(bool getCountOfTasks, bool getCountOfResourceLateTimesheets, bool getCountOfLateTimesheets, bool getCountOfAdminTaskUpdatesToApprove, bool getCountOfAdminTimesheetsPendingApproval, bool getCountOfAdminTimeOffRequestsToApprove, bool getCountOfStatusReports, bool getCountOfIssues, bool getCountOfRisks, bool getCountOfProjectTimesheetLinesPendingApproval)
	{
		int[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllRemindersCount", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetAllRemindersCount(getCountOfTasks, getCountOfResourceLateTimesheets, getCountOfLateTimesheets, getCountOfAdminTaskUpdatesToApprove, getCountOfAdminTimesheetsPendingApproval, getCountOfAdminTimeOffRequestsToApprove, getCountOfStatusReports, getCountOfIssues, getCountOfRisks, getCountOfProjectTimesheetLinesPendingApproval);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool AdminSystemValidate(string validationContext, ValidationStore store, ValidationItemType item)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("SystemValidate", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.SystemValidate(validationContext, store, item);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet AdminGetSpecifiedGanttSettingsForGridDS(Guid GanttSchemeUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetSpecifiedGanttSettingsForGridDS", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetSpecifiedGanttSettingsForGridDS(GanttSchemeUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool AdminSpecificItemValidate(string validationContext, ValidationStore store, ValidationItemType item, Guid itemUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("SpecificItemValidate", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.SpecificItemValidate(validationContext, store, item, itemUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet CubeAdminGetASCubeSetting()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetASCubeSetting", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.GetASCubeSetting();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet CubeAdminGetCubeBuildStatus(Guid cubeGuid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetCubeBuildStatus", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.GetCubeBuildStatus(cubeGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet CubeAdminGetLastStatus(Guid cubeGuid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetLastStatus", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.GetLastStatus(cubeGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet CubeAdminGetTimeRange(Guid cubeGuid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetTimeRange", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.GetTimeRange(cubeGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateOlapDatabaseAssocFields(Guid olapDatabaseGuid, FieldsAssocSettingsDataSet fieldsAssocSettingsDataSet)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateOlapDatabaseAssocFields", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				cubeAdmin.UpdateOlapDatabaseAssocFields(olapDatabaseGuid, fieldsAssocSettingsDataSet);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public FieldsAssocSettingsDataSet ReadOlapDatabaseAssocFields(Guid olapDatabaseGuid)
	{
		FieldsAssocSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadOlapDatabaseAssocFields", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.ReadOlapDatabaseAssocFields(olapDatabaseGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CubeSettingsDataSet SetCubeFieldsSettingsFromListForGroupMeasure(Guid olapDatabaseGuid, BuiltInFieldsGroup[] fieldsGrouping, CubeSettingsDataSet cubesettingsCurrent)
	{
		CubeSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("SetCubeFieldsSettingsFromListForGroupMeasure", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.SetCubeFieldsSettingsFromListForGroupMeasure(olapDatabaseGuid, fieldsGrouping, cubesettingsCurrent);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CubeSettingsDataSet SetCubeFieldsSettingsFromListForDimension(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del)
	{
		CubeSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("SetCubeFieldsSettingsFromListForDimension", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.SetCubeFieldsSettingsFromListForDimension(olapDatabaseGuid, cubeSettingsDataSet, Dim_Project_PropUID_Add, Dim_Project_PropUID_Del, Dim_Resource_PropUID_Add, Dim_Resource_PropUID_Del, Dim_Task_PropUID_Add, Dim_Task_PropUID_Del, Dim_Assignment_PropUID_Add, Dim_Assignment_PropUID_Del);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public CubeSettingsDataSet SetCubeFieldsSettingsFromListForMeasure(Guid olapDatabaseGuid, CubeSettingsDataSet cubeSettingsDataSet, Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del)
	{
		CubeSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("SetCubeFieldsSettingsFromListForMeasure", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCubeBuildingService);
			},
			delegate
			{
				CubeAdmin cubeAdmin = new CubeAdmin(base.Context);
				retval = cubeAdmin.SetCubeFieldsSettingsFromListForMeasure(olapDatabaseGuid, cubeSettingsDataSet, Measure_Project_PropUID_Add, Measure_Project_PropUID_Del, Measure_Resource_PropUID_Add, Measure_Resource_PropUID_Del, Measure_Task_PropUID_Add, Measure_Task_PropUID_Del, Measure_Assignment_PropUID_Add, Measure_Assignment_PropUID_Del);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ObjectLinkProviderUpdateItemLinks(ObjectLinkProviderDataSet dsOlp, PWSLinkDataSet dsPws)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateItemLinks", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				objectLinkProvider.UpdateItemLinks(dsOlp, dsPws);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public bool OptimizerUpdateOptimizerSolutionProperties(Guid analysisUid, Guid solutionUid, string solutionName, bool isTemporary)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("UpdateOptimizerSolutionProperties", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Optimizer optimizer = new Microsoft.Office.Project.Server.BusinessLayer.Optimizer(base.Context);
				retval = optimizer.UpdateOptimizerSolutionProperties(analysisUid, solutionUid, solutionName, isTemporary);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadProjectOnlyInfo(Guid projectUid)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectOnlyInfo", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectOnlyInfo(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectTeamDataSet ProjectReadSyncProjectTeam(Guid projectUid)
	{
		ProjectTeamDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadSyncProjectTeam", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadSyncProjectTeam(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ProjectCheckProjectExistsInWorkingStore(Guid projectUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("CheckProjectExistsInWorkingStore", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.CheckProjectExistsInWorkingStore(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGetProjectCurrency(Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectCurrency", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetProjectCurrency(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadProjectSet(DataStoreEnum dataStore)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectSet", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewProjectCenter);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectSet(dataStore);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectReadProjectsForAddTask()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectsForAddTask", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.NewTaskAssignment);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectsForAddTask();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectReadTopLevelSummaryTasksForProject(Guid projectUid, DataStoreEnum dataStore)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTopLevelSummaryTasksForProject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadTopLevelSummaryTasksForProject(projectUid, dataStore);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectReadMyAvailableTasksByProject(Guid projectUid, Guid taskID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadMyAvailableTasksByProject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadMyAvailableTasksByProject(projectUid, taskID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectGenerateGuids(uint count)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GenerateGuids", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GenerateGuids(count);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string RemoteTextConverterConvertGroup(int[] conversionTypes, string[] newValues, bool[] newValuesLocalized, int[] formatTypes, string[] serializedTextConverterConfigurations)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ConvertGroup", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				RemoteTextConverter remoteTextConverter = new RemoteTextConverter(base.Context);
				retval = remoteTextConverter.ConvertGroup(conversionTypes, newValues, newValuesLocalized, formatTypes, serializedTextConverterConfigurations);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string RemoteTextConverterConvert(int conversionType, string newValue, bool newValueLocalized, int formatType, string serializedTextConverterConfiguration)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("Convert", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				RemoteTextConverter remoteTextConverter = new RemoteTextConverter(base.Context);
				retval = remoteTextConverter.Convert(conversionType, newValue, newValueLocalized, formatType, serializedTextConverterConfiguration);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool ProjectCheckOutProjectWithResult(Guid projectUid, Guid sessionUid, string sessionDescription)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("CheckOutProjectWithResult", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.CheckOutProjectWithResult(projectUid, sessionUid, sessionDescription);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectUpdateTeam(string updatesJson, Guid projUid, Guid sessionUid, bool checkInProject)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateTeam", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.UpdateTeam(updatesJson, projUid, sessionUid, checkInProject);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectSyncTeamWithResourcePlan(Guid projUid, Guid sessionUid, bool checkInProject)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("SyncTeamWithResourcePlan", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.SyncTeamWithResourcePlan(projUid, sessionUid, checkInProject);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int ProjectGetProjectIsPublished(Guid projectUid)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectIsPublished", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetProjectIsPublished(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectForceCheckInEnterpriseGlobalProject()
	{
		base.Invoker.InvokeBusinessObjectMethod("ForceCheckInEnterpriseGlobalProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageCheckIns);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.ForceCheckInEnterpriseGlobalProject();
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectGetDataForPWSWebPart(PWSWebPartViewType viewType)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetDataForPWSWebPart", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetDataForPWSWebPart(viewType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectPWSGetAllTasks(Guid projectUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("PWSGetAllTasks", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.PWSGetAllTasks(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectPWSGetMyTasks(Guid projectUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("PWSGetMyTasks", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.PWSGetMyTasks(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectPWSGetTaskDetails(Guid projectUid, Guid taskUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("PWSGetTaskDetails", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.PWSGetTaskDetails(projectUid, taskUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string ProjectPWSReadTaskName(Guid projectUid, Guid taskUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("PWSReadTaskName", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.PWSReadTaskName(projectUid, taskUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ProjectReadPublishableProjectList()
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPublishableProjectList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadPublishableProjectList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectCenterDataSet ProjectReadPDPIntrinsicAndCustomFieldsForProject(Guid projectUid, Guid[] propUids, Guid pdpUid, Guid webPartUid)
	{
		ProjectCenterDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPDPIntrinsicAndCustomFieldsForProject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadPDPIntrinsicAndCustomFieldsForProject(projectUid, propUids, pdpUid, webPartUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectQueueUpdatePDPProjectCF(ProjectDataSet inDataSet, Guid pdpUid, Guid webPartUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdatePDPProjectCF", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.QueueUpdatePDPProjectCF(inDataSet, pdpUid, webPartUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ProjectUpdateLastPDPSaved(Guid projectUid, Guid pdpUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateLastPDPSaved", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				project.UpdateLastPDPSaved(projectUid, pdpUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectReadLastPdpSavedAndCheckinStatus(Guid projectUid, bool includePDPStatus)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLastPdpSavedAndCheckinStatus", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadLastPdpSavedAndCheckinStatus(projectUid, includePDPStatus);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int ProjectReadProjectCount()
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectCount", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectCount();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectReadProjectsFiltered(string filter)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectsFiltered", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectsFiltered(filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ProjectGuidsToNames(Guid[] resGuids)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GuidsToNames", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageSecurity);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GuidsToNames(resGuids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int QueueCreateProjectAndCheckOut2(Guid jobUid, Guid sessionUid, string sessionDescription, ProjectDataSet dataset, bool validateOnly, bool publishProject)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateProjectAndCheckOut2", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.QueueCreateProjectAndCheckOut2(jobUid, sessionUid, sessionDescription, dataset, validateOnly, publishProject);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet QueueSystemReadJobStatusUI(QueueStatusRequestDataSet qsrDS, bool includeWaitTime, string defaultProjName, string defaultOwnerName, QueueConstants.SortColumn sortColumn, QueueConstants.SortOrder sortOrder)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadJobStatusUI", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageQueue);
			},
			delegate
			{
				QueueSystem queueSystem = new QueueSystem(base.Context);
				retval = queueSystem.ReadJobStatusUI(qsrDS, includeWaitTime, defaultProjName, defaultOwnerName, sortColumn, sortOrder);
			}
		});
		return retval;
	}
}
