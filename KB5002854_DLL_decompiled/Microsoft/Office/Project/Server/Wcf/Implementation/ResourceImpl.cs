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

[ServiceBehavior(Name = "Resource")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Resource/", Name = "Resource", Description = "Contains the Resource web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class ResourceImpl : BusinessObjectWrapperBase, IResource
{
	internal ResourceImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Resource", errorConversionDelegate)
	{
	}

	internal ResourceImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Resource", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ReadResources(string xmlFilter, bool autoCheckOut)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResources", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResources(xmlFilter, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ReadResourceAvailabilityForGrid(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceAvailabilityForGrid", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewResourceAvailability);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResourceAvailabilityForGrid(resUIDs, startDate, endDate, timeScale, includeProposedBookings);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceAssignmentDataSet ReadResourceAssignments(string filter)
	{
		ResourceAssignmentDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceAssignments", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResourceAssignments(filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] GetResourceUids(int[] resIDs)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourceUids", new Action[3]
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
				retval = resource.GetResourceUids(resIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet CreateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CreateResources", new Action[5]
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
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.NewResource, PSSecurityGlobalPermission.ManageUsersAndGroups);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.CreateResources(rds, validateOnly, autoCheckIn);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateResources", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.UpdateResources(rds, validateOnly, autoCheckIn);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteResources(Guid[] arrayRes, string deletionComment)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteResources", new Action[5]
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
				resource.DeleteResources(arrayRes, deletionComment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutResources(Guid[] array)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutResources", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.CheckOutResources(array);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckInResources(Guid[] array, bool force)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckInResources", new Action[4]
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
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				resource.CheckInResources(array, force);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ReadUserList(ResourceActiveFilter filter)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadUserList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadUserList(filter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ReadResourceListByDepartment(Guid? departmentUid)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceListByDepartment", new Action[3]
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
				retval = resource.ReadResourceListByDepartment(departmentUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid GetCurrentUserUid()
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("GetCurrentUserUid", new Action[3]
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
				retval = resource.GetCurrentUserUid();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceAuthorizationDataSet ReadResourceAuthorization(Guid resourceUid)
	{
		ResourceAuthorizationDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceAuthorization", new Action[3]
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
				retval = resource.ReadResourceAuthorization(resourceUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ReadResource(Guid resourceUid)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResource", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResource(resourceUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SetResourceAuthorization(ResourceAuthorizationDataSet users)
	{
		base.Invoker.InvokeBusinessObjectMethod("SetResourceAuthorization", new Action[5]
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
				resource.SetResourceAuthorization(users);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ActivateResources(Guid[] resourceGuids, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("ActivateResources", new Action[5]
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
				resource.ActivateResources(resourceGuids, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void DeactivateResources(Guid[] resourceGuids, bool validateOnly)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeactivateResources", new Action[5]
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
				resource.DeactivateResources(resourceGuids, validateOnly);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet ReadResourceAvailability(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceAvailability", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewResourceAvailability);
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.Resource resource = new Microsoft.Office.Project.Server.BusinessLayer.Resource(base.Context);
				retval = resource.ReadResourceAvailability(resUIDs, startDate, endDate, timeScale, includeProposedBookings);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public UserDelegationDataSet ReadDelegation(Guid delegationUid)
	{
		UserDelegationDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDelegation", new Action[3]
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
				retval = userDelegation.ReadDelegation(delegationUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public UserDelegationDataSet ReadDelegations(UserDelegationConsts.DelegationFilter filter, Guid resUid)
	{
		UserDelegationDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDelegations", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserDelegation userDelegation = new UserDelegation(base.Context);
				retval = userDelegation.ReadDelegations(filter, resUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteDelegations(Guid[] delegationsUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteDelegations", new Action[5]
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
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageMyDelegations, PSSecurityGlobalPermission.ManageMyResourceDelegations);
			},
			delegate
			{
				UserDelegation userDelegation = new UserDelegation(base.Context);
				userDelegation.DeleteDelegations(delegationsUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateDelegations(UserDelegationDataSet ds)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateDelegations", new Action[5]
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
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageMyDelegations, PSSecurityGlobalPermission.ManageMyResourceDelegations);
			},
			delegate
			{
				UserDelegation userDelegation = new UserDelegation(base.Context);
				userDelegation.UpdateDelegations(ds);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateDelegations(UserDelegationDataSet ds)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateDelegations", new Action[5]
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
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageMyDelegations, PSSecurityGlobalPermission.ManageMyResourceDelegations);
			},
			delegate
			{
				UserDelegation userDelegation = new UserDelegation(base.Context);
				userDelegation.CreateDelegations(ds);
			}
		});
	}
}
