using System;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Webservice;

[WebServiceClass("Engagement")]
public interface IEngagement
{
	[BusinessObjectName("Engagement")]
	[PSIWebMethod("ReadEngagementsForProject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	EngagementDataSet ReadEngagementsForProject(Guid projectUID);

	[BusinessObjectName("Engagement")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("UpdateEngagementsForProject", "CustomPermissions", IsReadOnlySafeMethod = false)]
	EngagementDataSet UpdateEngagementsForProject(EngagementDataSet eds);

	[BusinessObjectName("Engagement")]
	[PSIWebMethod("ReadEngagementsForResources", "CustomPermissions", IsReadOnlySafeMethod = true)]
	EngagementDataSet ReadEngagementsForResources(Guid[] resourceUIDs);

	[BusinessObjectName("Engagement")]
	[InProcessInvocationRequiresSerialization]
	[PSIWebMethod("UpdateEngagementsForResources", "CustomPermissions", IsReadOnlySafeMethod = false)]
	EngagementDataSet UpdateEngagementsForResources(EngagementDataSet eds);

	[BusinessObjectName("Engagement")]
	[PSIWebMethod("MigrateResPlanForProject", "CustomPermissions", IsReadOnlySafeMethod = false)]
	bool MigrateResPlanForProject(Guid projectUID);

	[BusinessObjectName("Engagement")]
	[PSIWebMethod("GetResPlanMigrateInfoForProject", "CustomPermissions", IsReadOnlySafeMethod = true)]
	DataSet GetResPlanMigrateInfoForProject(Guid projectUID);

	[BusinessObjectName("Engagement")]
	[PSIWebMethod("GetResourcePlanMigrationStatusSummary", "LogOn", IsReadOnlySafeMethod = true)]
	ResourcePlanMigrationStatusSummary GetResourcePlanMigrationStatusSummary();
}
