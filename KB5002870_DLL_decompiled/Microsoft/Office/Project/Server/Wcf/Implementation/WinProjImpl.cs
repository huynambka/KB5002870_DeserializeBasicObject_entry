using System;
using System.Data;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "WinProj")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/WinProj/", Name = "WinProj", Description = "Contains the WinProj web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class WinProjImpl : BusinessObjectWrapperBase, IWinProj
{
	internal WinProjImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "WinProj", errorConversionDelegate)
	{
	}

	internal WinProjImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "WinProj", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public int ValidateProjectWorkspacePath(string wssWebUrl)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("ValidateProjectWorkspacePath", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ValidateProjectWorkspacePath(wssWebUrl);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInCalendars(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInCalendars", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				Calendar calendar = new Calendar(base.Context);
				calendar.CheckInCalendars(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ReadCalendar(string calendarUniqueId, bool autoCheckOut)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadCalendar", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				retval = calendar.ReadCalendar(calendarUniqueId, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void WriteCalendar(DataSet calendarTableDataSet, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("WriteCalendar", new Action[6]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCalendars);
			},
			delegate
			{
				Calendar calendar = new Calendar(base.Context);
				calendar.WriteCalendar(calendarTableDataSet, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateCustomFields", new Action[6]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				CustomFields customFields = new CustomFields(base.Context);
				customFields.UpdateCustomFields(cfds, validateOnly, autoCheckIn);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutLookupTables(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutLookupTables", new Action[6]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.CheckOutLookupTables(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInLookupTables(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInLookupTables", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.CheckInLookupTables(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteLookupTables(Guid[] ltGuids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteLookupTables", new Action[6]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.DeleteLookupTables(ltGuids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateLookupTables", new Action[6]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields);
			},
			delegate
			{
				LookupTable lookupTable = new LookupTable(base.Context);
				lookupTable.UpdateLookupTables(ltds, validateOnly, autoCheckIn, language);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string GetCommitmentProjects(Guid projectGuid, bool includeAllVisibleProjects)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetCommitmentProjects", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.GetCommitmentProjects(projectGuid, includeAllVisibleProjects);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ReadDeliverable(Guid projectUid, Guid deliverableUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDeliverable", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadDeliverable(projectUid, deliverableUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ReadProjectDeliverableSettings(Guid projectUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectDeliverableSettings", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadProjectDeliverableSettings(projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ReadAllDeliverables(Guid projectUid, long afterTimeStamp)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAllDeliverables", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				ObjectLinkProvider objectLinkProvider = new ObjectLinkProvider(base.Context);
				retval = objectLinkProvider.ReadAllDeliverables(projectUid, afterTimeStamp);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int DeleteWebObjectLink(Guid webObjectUid1, Guid webObjectUid2)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("DeleteWebObjectLink", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				retval = objectLinkProvider.DeleteWebObjectLink(webObjectUid1, webObjectUid2);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteWebObject(Guid webObjectUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteWebObject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				objectLinkProvider.DeleteWebObject(webObjectUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Guid UnlinkCommitmentFromProject(Guid projectUid, Guid commitmentGuid)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("UnlinkCommitmentFromProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				retval = objectLinkProvider.UnlinkCommitmentFromProject(projectUid, commitmentGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid LinkWebObjectToProjectOrTask(Guid webObjectUid, Guid projectUid, Guid taskUid)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("LinkWebObjectToProjectOrTask", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				retval = objectLinkProvider.LinkWebObjectToProjectOrTask(webObjectUid, projectUid, taskUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid LinkCommitmentToProjectOrTask(Guid commitmentProjectUid, int commitmentTpId, Guid commitmentListName, Guid projectUid, Guid taskUid)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("LinkCommitmentToProjectOrTask", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				retval = objectLinkProvider.LinkCommitmentToProjectOrTask(commitmentProjectUid, commitmentTpId, commitmentListName, projectUid, taskUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int GetServerTrackingMethodInfo()
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetServerTrackingMethodInfo", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.GetServerTrackingMethodInfo();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ReadProjectsWSSData()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectsWSSData", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadProjectsWSSData();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectRelationsDataSet CheckMaster(Guid masterprojectUid, Guid childprojectUid)
	{
		ProjectRelationsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CheckMaster", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.CheckMaster(masterprojectUid, childprojectUid);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectRelationsDataSet QueuePublish(Guid jobUid, Guid projectUid, bool fullPublish, string WssURL)
	{
		ProjectRelationsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueuePublishWinProj", new Action[6]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				retval = project.QueuePublishWinProj(jobUid, projectUid, fullPublish, WssURL);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ListUserAssignableResources()
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ListUserAssignableResources", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ListUserAssignableResources();
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet GetMatchingResources(string[] resNames, Guid[] resGuids)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetMatchingResources", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GetMatchingResources(resNames, resGuids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet GetTeamBuilderEntResourcesAndAvailability(bool includeProposedBookings, bool getAvailability, string resName, int resTest, Guid[] customFieldGuids, int[] cfTests, string[] customFieldValues, int[] cfOps, int numResources, Guid projectUid, string filter, string projTeam, uint startDate, uint endDate)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetTeamBuilderEntResourcesAndAvailability", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GetTeamBuilderEntResourcesAndAvailability(includeProposedBookings, getAvailability, resName, resTest, customFieldGuids, cfTests, customFieldValues, cfOps, numResources, projectUid, filter, projTeam, startDate, endDate);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] GetResourceUids(int[] resIDs)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceUids", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.GetResourceUids(resIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool IsMemberOfGroup(Guid groupGuid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsMemberOfGroup", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.IsMemberOfGroup(groupGuid);
			}
		});
		return retval;
	}

	[Obsolete("No longer used")]
	[OperationBehavior]
	[WebMethod]
	public void SetUserNTAccount(Guid resGuid, string ntAccount)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetUserNTAccount", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.SetUserNTAccount(resGuid, ntAccount);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutResources(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutResources", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.CheckOutResources(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInResources(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInResources", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.CheckInResources(array, force);
			}
		});
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool CheckUserGlobalPermission(Guid globalPermissionUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserGlobalPermission", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserGlobalPermission(globalPermissionUid);
			}
		});
		return retval;
	}

	[Obsolete("The IsGlobalPermissionDeniedOnUser method has been deprecated.")]
	[OperationBehavior]
	[WebMethod]
	public bool IsGlobalPermissionDeniedOnUser(Guid globalPermissionUid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsGlobalPermissionDeniedOnUser", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.IsGlobalPermissionDeniedOnUser(globalPermissionUid);
			}
		});
		return retval;
	}

	[Obsolete("Remote calls to security bypass the caching mechanism.  Use the Security property on the context object instead.")]
	[OperationBehavior]
	[WebMethod]
	public bool[] CheckUserProjectPermissions(Guid projectUid, Guid[] categoryPermissionUids)
	{
		bool[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CheckUserProjectPermissions", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Security security = new Microsoft.Office.Project.Server.BusinessLayer.Security(base.Context);
				retval = security.CheckUserProjectPermissions(projectUid, categoryPermissionUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool CheckSubmittedStatusApprovals(Guid projectUid, out int submittedCount, out int processingCount)
	{
		bool retval = false;
		int submittedCount_ = 0;
		int processingCount_ = 0;
		base.Invoker.InvokeBusinessObjectMethod("CheckSubmittedStatusApprovals", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewApprovals);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.CheckSubmittedStatusApprovals(projectUid, out submittedCount_, out processingCount_);
			}
		});
		submittedCount = submittedCount_;
		processingCount = processingCount_;
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool RequestProgressInformation(Guid[] assignmentID, string message)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("RequestProgressInformation", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewApprovals);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.RequestProgressInformation(assignmentID, message);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueApplyStatusApprovalsForProject(Guid jobID, Guid projectID, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueApplyStatusApprovalsForProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				statusing.QueueApplyStatusApprovalsForProject(jobID, projectID, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void Ping()
	{
		base.Invoker.InvokeBusinessObjectMethod("Ping", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				winProj.Ping();
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public short[] GetSupportedDataFormatVersions()
	{
		short[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetSupportedDataFormatVersions", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetSupportedDataFormatVersions();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool IsMyFailedSaveJobBlockingCorrelation(Guid projectGuid)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("IsMyFailedSaveJobBlockingCorrelation", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.IsMyFailedSaveJobBlockingCorrelation(projectGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public QueueStatusDataSet GetQueuedJobStatus(Guid[] jobGuids, Guid[] correlationGuids, bool includeWaitTime)
	{
		QueueStatusDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetQueuedJobStatus", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetQueuedJobStatus(jobGuids, correlationGuids, includeWaitTime);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid GetEGlobalProjectGuid()
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("GetEGlobalProjectGuid", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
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
	public DataSet GetWinProjInitializationData()
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetWinProjInitializationData", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetWinProjInitializationData();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WinProjProjectLookupTableValuesDataSet GetProjectLookupTableValues(int customFieldPropId, int lcid, DataStoreEnum dataStore, Guid sessionGuid, string sessionDescr)
	{
		WinProjProjectLookupTableValuesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectLookupTableValues", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetProjectLookupTableValues(customFieldPropId, lcid, dataStore, sessionGuid, sessionDescr);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int GetProposedJobWaitTime(QueueConstants.QueueMsgType messageType)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetProposedJobWaitTime", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetProposedJobWaitTime(messageType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet GetAllProjects(DataStoreEnum dataStore)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetAllProjects", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewProjectCenter);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetAllProjects(dataStore);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet GetProjectServerSettings(Guid projGuid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetProjectServerSettings", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetProjectServerSettings(projGuid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string PreReadProject(Guid projGuid, int projType, int datastore, bool checkout, bool isCheckedOutEglobal, Guid sessionGuid, string sessionDescr, uint flags, int lcid, short dataFormatVersion, string winprojBuildNumber, out bool isCheckedOut)
	{
		string retval = null;
		bool isCheckedOut_ = false;
		base.Invoker.InvokeBusinessObjectMethod("PreReadProject", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.PreReadProject(projGuid, projType, datastore, checkout, isCheckedOutEglobal, sessionGuid, sessionDescr, flags, lcid, dataFormatVersion, winprojBuildNumber, out isCheckedOut_);
			}
		});
		isCheckedOut = isCheckedOut_;
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public byte[][] ReadProjectCoreData(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll)
	{
		byte[][] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectCoreData", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.ReadProjectCoreData(projGuid, projType, datastore, oldVersionStampStr, dataFormatVersion, containerIds, lcid, sessionGuid, sessionDescr, isDataCompressed, winprojBuildNumber, forceSendAll);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public byte[][] ReadProjectNonCoreData(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll)
	{
		byte[][] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectNonCoreData", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.ReadProjectNonCoreData(projGuid, projType, datastore, oldVersionStampStr, dataFormatVersion, containerIds, lcid, sessionGuid, sessionDescr, isDataCompressed, winprojBuildNumber, forceSendAll);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInProject(Guid projGuid, Guid sessionGuid, string sessionDescr, Guid jobGuid, int projType)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				WinProj winProj = new WinProj(base.Context);
				winProj.CheckInProject(projGuid, sessionGuid, sessionDescr, jobGuid, projType);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn, bool isMigration)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateResources", new Action[6]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.UpdateResources(rds, validateOnly, autoCheckIn, isMigration);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SyncReportingDBWithGlobalData(ReportingDBSynchronizationPhase syncPhase)
	{
		base.Invoker.InvokeBusinessObjectMethod("SyncReportingDBWithGlobalData", new Action[6]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageEnterpriseCustomFields, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				winProj.SyncReportingDBWithGlobalData(syncPhase);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WinprojURLsDataSet GetWinprojURLs()
	{
		WinprojURLsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetWinprojURLs", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetWinprojURLs();
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void PreSaveProject2(ref Guid projGuid, string projName, int projType, bool isNewProj, Guid sessionGuid, string sessionDescr, string oldVersionStampStr, bool overwriteProject, bool isResubmit, Guid winprojJobGuid, short dataFormatVersion, string winprojBuildNumber, out Guid jobGuid, out string newVersionStampStr, out int chunkSize)
	{
		Guid projGuid_ = projGuid;
		Guid jobGuid_ = default(Guid);
		string newVersionStampStr_ = null;
		int chunkSize_ = 0;
		base.Invoker.InvokeBusinessObjectMethod("PreSaveProject2", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				WinProj winProj = new WinProj(base.Context);
				winProj.PreSaveProject2(ref projGuid_, projName, projType, isNewProj, sessionGuid, sessionDescr, oldVersionStampStr, overwriteProject, isResubmit, winprojJobGuid, dataFormatVersion, winprojBuildNumber, out jobGuid_, out newVersionStampStr_, out chunkSize_);
			}
		});
		projGuid = projGuid_;
		jobGuid = jobGuid_;
		newVersionStampStr = newVersionStampStr_;
		chunkSize = chunkSize_;
	}

	[OperationBehavior]
	[WebMethod]
	public void PostSaveProject2(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, string sessionDescr, string newVersionStamp, int projFlags, Guid[] insertedProjects, bool overwriteProject, short dataFormatVersion, string winprojBuildNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("PostSaveProject2", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				WinProj winProj = new WinProj(base.Context);
				winProj.PostSaveProject2(projGuid, projName, projType, isNewProj, jobGuid, sessionGuid, sessionDescr, newVersionStamp, projFlags, insertedProjects, overwriteProject, dataFormatVersion, winprojBuildNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SaveProject2(Guid projGuid, string projName, int projType, bool isNewProj, Guid jobGuid, Guid sessionGuid, string sessionDescr, bool isFirstPacket, bool isLastPacket, string newVersionStamp, short dataFormatVersion, bool isDataCompressed, byte[] projectData, string winprojBuildNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("SaveProject2", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				WinProj winProj = new WinProj(base.Context);
				winProj.SaveProject2(projGuid, projName, projType, isNewProj, jobGuid, sessionGuid, sessionDescr, isFirstPacket, isLastPacket, newVersionStamp, dataFormatVersion, isDataCompressed, projectData, winprojBuildNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public byte[] ReadEnterpriseResourceAndSRAData2(Guid projGuid, short dataFormatVersion, Guid sessionGuid, string sessionDescr, bool isDataCompressed, int flags, string winprojBuildNumber, ref ResourceRevCountersDataSet resCounters, out Guid[] projGuidsNoPermission, out Guid[] resGuidsRolledOver)
	{
		byte[] retval = null;
		ResourceRevCountersDataSet resCounters_ = resCounters;
		Guid[] projGuidsNoPermission_ = null;
		Guid[] resGuidsRolledOver_ = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEnterpriseResourceAndSRAData2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.ReadEnterpriseResourceAndSRAData2(projGuid, dataFormatVersion, sessionGuid, sessionDescr, isDataCompressed, flags, winprojBuildNumber, ref resCounters_, out projGuidsNoPermission_, out resGuidsRolledOver_);
			}
		});
		resCounters = resCounters_;
		projGuidsNoPermission = projGuidsNoPermission_;
		resGuidsRolledOver = resGuidsRolledOver_;
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public PreReadProjectDataSet PreReadProject2(Guid projGuid, int projType, int datastore, bool checkout, bool isCheckedOutEglobal, Guid sessionGuid, string sessionDescr, uint flags, int lcid, short dataFormatVersion, string winprojBuildNumber)
	{
		PreReadProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("PreReadProject2", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.PreReadProject2(projGuid, projType, datastore, checkout, isCheckedOutEglobal, sessionGuid, sessionDescr, flags, lcid, dataFormatVersion, winprojBuildNumber);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void PostReadProject2(Guid projGuid, int projType, int datastore, Guid sessionGuid, string sessionDescr, short dataFormatVersion, string winprojBuildNumber)
	{
		base.Invoker.InvokeBusinessObjectMethod("PostReadProject2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				winProj.PostReadProject2(projGuid, projType, datastore, sessionGuid, sessionDescr, dataFormatVersion, winprojBuildNumber);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public byte[] ReadProjectCoreData2(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll)
	{
		byte[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectCoreData2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.ReadProjectCoreData2(projGuid, projType, datastore, oldVersionStampStr, dataFormatVersion, containerIds, lcid, sessionGuid, sessionDescr, isDataCompressed, winprojBuildNumber, forceSendAll);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public byte[] ReadProjectNonCoreData2(Guid projGuid, int projType, int datastore, string oldVersionStampStr, short dataFormatVersion, ushort[] containerIds, int lcid, Guid sessionGuid, string sessionDescr, bool isDataCompressed, string winprojBuildNumber, bool forceSendAll)
	{
		byte[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectNonCoreData2", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.ReadProjectNonCoreData2(projGuid, projType, datastore, oldVersionStampStr, dataFormatVersion, containerIds, lcid, sessionGuid, sessionDescr, isDataCompressed, winprojBuildNumber, forceSendAll);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WinprojURLsDataSet GetWinprojURLs2(bool SimpleUI)
	{
		WinprojURLsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetWinprojURLs2", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetWinprojURLs2(SimpleUI);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectDataSet ReadProjectStatus(Guid projGuid, DataStoreEnum dataStore, string projName, int projType)
	{
		ProjectDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectStatus", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.ReadProjectStatus(projGuid, dataStore, projName, projType);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutProject(Guid projectUid, Guid sessionUid, string sessionDescription)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
	public ProjectContextDataSet ReadSchedulingContext(Guid[] projectUids, Guid[] resourceUids)
	{
		ProjectContextDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadSchedulingContext", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(base.Context);
				retval = project.ReadSchedulingContext(projectUids, resourceUids);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeleteProjects(Guid jobUid, bool deleteWSS, Guid[] projectUids, bool deleteBoth)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteProjects", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
	public void QueueRenameProject(Guid jobUid, Guid sessionUid, Guid projectUid, string name)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRenameProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				project.QueueRenameProject(jobUid, sessionUid, projectUid, name);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectWSSInfoDataSet ReadWssData(Guid projectUID)
	{
		ProjectWSSInfoDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWssData", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadWssData(projectUID);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string[] GetWSSVServerURLs()
	{
		string[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetWSSVServerURLs", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetWSSVServerURLs();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string GetWSSVServerURL(Guid wssServerUID)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetWSSVServerURL", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.GetWSSVServerURL(wssServerUID);
			}
		});
		return retval;
	}

	[Obsolete("The ReadWssSettings method has been deprecated. Use ReadWssSettingsForProject instead.")]
	[OperationBehavior]
	[WebMethod]
	public WssSettingsDataSet ReadWssSettings()
	{
		WssSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWssSettingsWinProj", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadWssSettingsWinProj();
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public WssSettingsDataSet ReadWssSettingsForProject(Guid projUid)
	{
		WssSettingsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadWssSettingsWinProj", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Admin admin = new Microsoft.Office.Project.Server.BusinessLayer.Admin(base.Context);
				retval = admin.ReadWssSettingsWinProj(projUid);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CancelCorrelation(Guid correlationUID, bool cancelSendIncompleteJobs)
	{
		base.Invoker.InvokeBusinessObjectMethod("CancelCorrelation", new Action[6]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				QueueSystem queueSystem = new QueueSystem(base.Context);
				queueSystem.CancelCorrelation(correlationUID, cancelSendIncompleteJobs);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutProject2(Guid projectUid, Guid sessionUid, string sessionDescription, bool ignoreDocLibMpps)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutProject2", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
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
				project.CheckOutProject2(projectUid, sessionUid, sessionDescription, ignoreDocLibMpps);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public WinprojURLsDataSet GetWinprojURLs3(bool simpleUI, Guid projdUid)
	{
		WinprojURLsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetWinprojURLs3", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotDelegating();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOnToProjectServerFromProjectProfessional);
			},
			delegate
			{
				WinProj winProj = new WinProj(base.Context);
				retval = winProj.GetWinprojURLs3(simpleUI, projdUid);
			},
			delegate
			{
				if (retval != null && base.Context.ContextInfo.OmitDatasetSchema)
				{
					retval.SchemaSerializationMode = SchemaSerializationMode.ExcludeSchema;
				}
			}
		});
		return retval;
	}
}
