using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "Driver")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Driver/", Name = "Driver", Description = "Contains the Driver web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class DriverImpl : BusinessObjectWrapperBase, IDriver
{
	internal DriverImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Driver", errorConversionDelegate)
	{
	}

	internal DriverImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Driver", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateDriver(DriverDataSet dsDriver)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateDriver", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageDrivers);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				driver.CreateDriver(dsDriver);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DriverDataSet ReadDriverList()
	{
		DriverDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDriverList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageDrivers, PSSecurityGlobalPermission.ManagePrioritizations);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				retval = driver.ReadDriverList();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DriverDataSet ReadDriver(Guid driverUid)
	{
		DriverDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadDriver", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManageDrivers, PSSecurityGlobalPermission.ManagePrioritizations);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				retval = driver.ReadDriver(driverUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteDrivers(Guid[] driverUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteDrivers", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageDrivers);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				driver.DeleteDrivers(driverUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DriverDataSet UpdateDriver(DriverDataSet dsDriver)
	{
		DriverDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateDriver", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ManageDrivers);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				retval = driver.UpdateDriver(dsDriver);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DriverPrioritizationDataSet ReadPrioritization(Guid prioritizationUid)
	{
		DriverPrioritizationDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPrioritization", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManagePrioritizations, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				retval = driver.ReadPrioritization(prioritizationUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DriverPrioritizationDataSet CreatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet)
	{
		DriverPrioritizationDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("CreatePrioritization", new Action[5]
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
				retval = driver.CreatePrioritization(driverPrioritizationDataSet);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeletePrioritizations(Guid[] prioritizationUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeletePrioritizations", new Action[5]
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
				driver.DeletePrioritizations(prioritizationUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public DriverPrioritizationDataSet UpdatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet)
	{
		DriverPrioritizationDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdatePrioritization", new Action[5]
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
				retval = driver.UpdatePrioritization(driverPrioritizationDataSet);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DriverPrioritizationDataSet ReadPrioritizationList()
	{
		DriverPrioritizationDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPrioritizationList", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManagePrioritizations, PSSecurityGlobalPermission.ManagePortfolioAnalyses);
			},
			delegate
			{
				Driver driver = new Driver(base.Context);
				retval = driver.ReadPrioritizationList();
			}
		});
		return retval;
	}
}
