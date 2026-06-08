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

[ServiceBehavior(Name = "Engagement")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/", Name = "Engagement", Description = "Contains the Engagement web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class EngagementImpl : BusinessObjectWrapperBase, IEngagement
{
	internal EngagementImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Engagement", errorConversionDelegate)
	{
	}

	internal EngagementImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Engagement", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet ReadEngagementsForProject(Guid projectUID)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEngagementsForProject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.ReadEngagementsForProject(projectUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet UpdateEngagementsForProject(EngagementDataSet eds)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateEngagementsForProject", new Action[4]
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
				retval = engagement.UpdateEngagementsForProject(eds);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet ReadEngagementsForResources(Guid[] resourceUIDs)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadEngagementsForResources", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.ReadEngagementsForResources(resourceUIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public EngagementDataSet UpdateEngagementsForResources(EngagementDataSet eds)
	{
		EngagementDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UpdateEngagementsForResources", new Action[4]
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
				retval = engagement.UpdateEngagementsForResources(eds);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public bool MigrateResPlanForProject(Guid projectUID)
	{
		bool retval = false;
		base.Invoker.InvokeBusinessObjectMethod("MigrateResPlanForProject", new Action[4]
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
				retval = engagement.MigrateResPlanForProject(projectUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet GetResPlanMigrateInfoForProject(Guid projectUID)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResPlanMigrateInfoForProject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Engagement engagement = new Engagement(base.Context);
				retval = engagement.GetResPlanMigrateInfoForProject(projectUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourcePlanMigrationStatusSummary GetResourcePlanMigrationStatusSummary()
	{
		ResourcePlanMigrationStatusSummary retval = null;
		base.Invoker.InvokeBusinessObjectMethod("GetResourcePlanMigrationStatusSummary", new Action[3]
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
				retval = engagement.GetResourcePlanMigrationStatusSummary();
			}
		});
		return retval;
	}
}
