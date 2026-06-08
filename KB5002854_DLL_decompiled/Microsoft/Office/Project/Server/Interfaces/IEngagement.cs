using System;
using System.Data;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/", Name = "Engagement")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IEngagement
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/ReadEngagementsForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/ReadEngagementsForProjectResponse")]
	EngagementDataSet ReadEngagementsForProject(Guid projectUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/UpdateEngagementsForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/UpdateEngagementsForProjectResponse")]
	EngagementDataSet UpdateEngagementsForProject(EngagementDataSet eds);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/ReadEngagementsForResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/ReadEngagementsForResourcesResponse")]
	EngagementDataSet ReadEngagementsForResources(Guid[] resourceUIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/UpdateEngagementsForResources", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/UpdateEngagementsForResourcesResponse")]
	EngagementDataSet UpdateEngagementsForResources(EngagementDataSet eds);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/MigrateResPlanForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/MigrateResPlanForProjectResponse")]
	bool MigrateResPlanForProject(Guid projectUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/GetResPlanMigrateInfoForProject", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/GetResPlanMigrateInfoForProjectResponse")]
	DataSet GetResPlanMigrateInfoForProject(Guid projectUID);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/GetResourcePlanMigrationStatusSummary", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Engagement/GetResourcePlanMigrationStatusSummaryResponse")]
	ResourcePlanMigrationStatusSummary GetResourcePlanMigrationStatusSummary();
}
