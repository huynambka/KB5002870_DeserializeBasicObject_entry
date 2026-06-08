using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class ResourcePlan : WcfWorkflowProxyBase<IResourcePlan>
{
	private IPlatformContext _context;

	private IResourcePlan Impl => new ResourcePlanImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public void CheckOutResourcePlans(Guid[] projectUids)
	{
		Impl.CheckOutResourcePlans(projectUids);
	}

	public void QueueCheckInResourcePlans(Guid[] projectUids, bool force, Guid[] jobUids)
	{
		Impl.QueueCheckInResourcePlans(projectUids, force, jobUids);
	}

	public void QueueCreateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid)
	{
		Impl.QueueCreateResourcePlan(projectUid, rpds, timephasedFTE, autoCheckIn, jobUid);
	}

	public ResourcePlanDataSet ReadResourcePlan(string filter, Guid projectUid, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE, bool autoCheckOut)
	{
		return Impl.ReadResourcePlan(filter, projectUid, startDate, endDate, timeScale, timephasedFTE, autoCheckOut);
	}

	public void QueueUpdateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid)
	{
		Impl.QueueUpdateResourcePlan(projectUid, rpds, timephasedFTE, autoCheckIn, jobUid);
	}

	public void QueueDeleteResourcePlan(Guid[] projectUids, Guid[] jobUids)
	{
		Impl.QueueDeleteResourcePlan(projectUids, jobUids);
	}

	public void QueuePublishResourcePlan(Guid projectUid, Guid jobUid)
	{
		Impl.QueuePublishResourcePlan(projectUid, jobUid);
	}

	public Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus ReadResourcePlanStatus(Guid projectUid)
	{
		return Impl.ReadResourcePlanStatus(projectUid);
	}

	internal ResourcePlan(IPlatformContext context)
	{
		_context = context;
	}
}
