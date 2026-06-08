using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "ResourcePlan")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/", Name = "ResourcePlan", Description = "Contains the ResourcePlan web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class ResourcePlanImpl : BusinessObjectWrapperBase, IResourcePlan
{
	internal ResourcePlanImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "ResourcePlan", errorConversionDelegate)
	{
	}

	internal ResourcePlanImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "ResourcePlan", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public void CheckOutResourcePlans(Guid[] projectUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("CheckOutResourcePlans", new Action[4]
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
				resourcePlan.CheckOutResourcePlans(projectUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCheckInResourcePlans(Guid[] projectUids, bool force, Guid[] jobUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCheckInResourcePlans", new Action[4]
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
				resourcePlan.QueueCheckInResourcePlans(projectUids, force, jobUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCreateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCreateResourcePlan", new Action[4]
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
				resourcePlan.QueueCreateResourcePlan(projectUid, rpds, timephasedFTE, autoCheckIn, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ResourcePlanDataSet ReadResourcePlan(string filter, Guid projectUid, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE, bool autoCheckOut)
	{
		ResourcePlanDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourcePlan", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				retval = resourcePlan.ReadResourcePlan(filter, projectUid, startDate, endDate, timeScale, timephasedFTE, autoCheckOut);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateResourcePlan", new Action[4]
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
				resourcePlan.QueueUpdateResourcePlan(projectUid, rpds, timephasedFTE, autoCheckIn, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeleteResourcePlan(Guid[] projectUids, Guid[] jobUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteResourcePlan", new Action[4]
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
				resourcePlan.QueueDeleteResourcePlan(projectUids, jobUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueuePublishResourcePlan(Guid projectUid, Guid jobUid)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueuePublishResourcePlan", new Action[4]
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
				resourcePlan.QueuePublishResourcePlan(projectUid, jobUid);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus ReadResourcePlanStatus(Guid projectUid)
	{
		Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus retval = Microsoft.Office.Project.Server.Library.ResourcePlan.ResPlanStatus.Absent;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourcePlanStatus", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan resourcePlan = new Microsoft.Office.Project.Server.BusinessLayer.ResourcePlan(base.Context);
				retval = resourcePlan.ReadResourcePlanStatus(projectUid);
			}
		});
		return retval;
	}
}
