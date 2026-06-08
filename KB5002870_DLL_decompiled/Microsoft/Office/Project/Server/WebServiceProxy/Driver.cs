using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Driver : WcfWorkflowProxyBase<IDriver>
{
	private IPlatformContext _context;

	private IDriver Impl => new DriverImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public void CreateDriver(DriverDataSet dsDriver)
	{
		Impl.CreateDriver(dsDriver);
	}

	public DriverDataSet ReadDriverList()
	{
		return Impl.ReadDriverList();
	}

	public DriverDataSet ReadDriver(Guid driverUid)
	{
		return Impl.ReadDriver(driverUid);
	}

	public void DeleteDrivers(Guid[] driverUids)
	{
		Impl.DeleteDrivers(driverUids);
	}

	public DriverDataSet UpdateDriver(DriverDataSet dsDriver)
	{
		return Impl.UpdateDriver(dsDriver);
	}

	public DriverPrioritizationDataSet ReadPrioritization(Guid prioritizationUid)
	{
		return Impl.ReadPrioritization(prioritizationUid);
	}

	public DriverPrioritizationDataSet CreatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet)
	{
		return Impl.CreatePrioritization(driverPrioritizationDataSet);
	}

	public void DeletePrioritizations(Guid[] prioritizationUids)
	{
		Impl.DeletePrioritizations(prioritizationUids);
	}

	public DriverPrioritizationDataSet UpdatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet)
	{
		return Impl.UpdatePrioritization(driverPrioritizationDataSet);
	}

	public DriverPrioritizationDataSet ReadPrioritizationList()
	{
		return Impl.ReadPrioritizationList();
	}

	internal Driver(IPlatformContext context)
	{
		_context = context;
	}
}
