using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Resource : WcfWorkflowProxyBase<IResource>
{
	private IPlatformContext _context;

	private IResource Impl => new ResourceImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public ResourceDataSet ReadResources(string xmlFilter, bool autoCheckOut)
	{
		return Impl.ReadResources(xmlFilter, autoCheckOut);
	}

	public DataSet ReadResourceAvailabilityForGrid(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings)
	{
		return Impl.ReadResourceAvailabilityForGrid(resUIDs, startDate, endDate, timeScale, includeProposedBookings);
	}

	public ResourceAssignmentDataSet ReadResourceAssignments(string filter)
	{
		return Impl.ReadResourceAssignments(filter);
	}

	public Guid[] GetResourceUids(int[] resIDs)
	{
		return Impl.GetResourceUids(resIDs);
	}

	public ResourceDataSet CreateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn)
	{
		return Impl.CreateResources(rds, validateOnly, autoCheckIn);
	}

	public ResourceDataSet UpdateResources(ResourceDataSet rds, bool validateOnly, bool autoCheckIn)
	{
		return Impl.UpdateResources(rds, validateOnly, autoCheckIn);
	}

	public void DeleteResources(Guid[] arrayRes, string deletionComment)
	{
		Impl.DeleteResources(arrayRes, deletionComment);
	}

	public void CheckOutResources(Guid[] array)
	{
		Impl.CheckOutResources(array);
	}

	public void CheckInResources(Guid[] array, bool force)
	{
		Impl.CheckInResources(array, force);
	}

	public ResourceDataSet ReadUserList(ResourceActiveFilter filter)
	{
		return Impl.ReadUserList(filter);
	}

	public ResourceDataSet ReadResourceListByDepartment(Guid? departmentUid)
	{
		return Impl.ReadResourceListByDepartment(departmentUid);
	}

	public Guid GetCurrentUserUid()
	{
		return Impl.GetCurrentUserUid();
	}

	public ResourceAuthorizationDataSet ReadResourceAuthorization(Guid resourceUid)
	{
		return Impl.ReadResourceAuthorization(resourceUid);
	}

	public ResourceDataSet ReadResource(Guid resourceUid)
	{
		return Impl.ReadResource(resourceUid);
	}

	public void SetResourceAuthorization(ResourceAuthorizationDataSet users)
	{
		Impl.SetResourceAuthorization(users);
	}

	public void ActivateResources(Guid[] resourceGuids, bool validateOnly)
	{
		Impl.ActivateResources(resourceGuids, validateOnly);
	}

	public void DeactivateResources(Guid[] resourceGuids, bool validateOnly)
	{
		Impl.DeactivateResources(resourceGuids, validateOnly);
	}

	public DataSet ReadResourceAvailability(Guid[] resUIDs, DateTime startDate, DateTime endDate, short timeScale, bool includeProposedBookings)
	{
		return Impl.ReadResourceAvailability(resUIDs, startDate, endDate, timeScale, includeProposedBookings);
	}

	public UserDelegationDataSet ReadDelegation(Guid delegationUid)
	{
		return Impl.ReadDelegation(delegationUid);
	}

	public UserDelegationDataSet ReadDelegations(UserDelegationConsts.DelegationFilter filter, Guid resUid)
	{
		return Impl.ReadDelegations(filter, resUid);
	}

	public void DeleteDelegations(Guid[] delegationsUids)
	{
		Impl.DeleteDelegations(delegationsUids);
	}

	public void UpdateDelegations(UserDelegationDataSet ds)
	{
		Impl.UpdateDelegations(ds);
	}

	public void CreateDelegations(UserDelegationDataSet ds)
	{
		Impl.CreateDelegations(ds);
	}

	internal Resource(IPlatformContext context)
	{
		_context = context;
	}
}
