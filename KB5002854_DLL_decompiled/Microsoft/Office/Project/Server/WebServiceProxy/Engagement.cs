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
public sealed class Engagement : WcfWorkflowProxyBase<IEngagement>
{
	private IPlatformContext _context;

	private IEngagement Impl => new EngagementImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public EngagementDataSet ReadEngagementsForProject(Guid projectUID)
	{
		return Impl.ReadEngagementsForProject(projectUID);
	}

	public EngagementDataSet UpdateEngagementsForProject(EngagementDataSet eds)
	{
		return Impl.UpdateEngagementsForProject(eds);
	}

	public EngagementDataSet ReadEngagementsForResources(Guid[] resourceUIDs)
	{
		return Impl.ReadEngagementsForResources(resourceUIDs);
	}

	public EngagementDataSet UpdateEngagementsForResources(EngagementDataSet eds)
	{
		return Impl.UpdateEngagementsForResources(eds);
	}

	public bool MigrateResPlanForProject(Guid projectUID)
	{
		return Impl.MigrateResPlanForProject(projectUID);
	}

	public DataSet GetResPlanMigrateInfoForProject(Guid projectUID)
	{
		return Impl.GetResPlanMigrateInfoForProject(projectUID);
	}

	public ResourcePlanMigrationStatusSummary GetResourcePlanMigrationStatusSummary()
	{
		return Impl.GetResourcePlanMigrationStatusSummary();
	}

	internal Engagement(IPlatformContext context)
	{
		_context = context;
	}
}
