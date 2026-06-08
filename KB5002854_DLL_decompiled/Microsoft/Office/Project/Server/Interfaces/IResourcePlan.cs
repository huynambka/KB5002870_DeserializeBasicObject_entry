using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/", Name = "ResourcePlan")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IResourcePlan
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/CheckOutResourcePlans", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/CheckOutResourcePlansResponse")]
	void CheckOutResourcePlans(Guid[] projectUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueueCheckInResourcePlans", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueueCheckInResourcePlansResponse")]
	void QueueCheckInResourcePlans(Guid[] projectUids, bool force, Guid[] jobUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueueCreateResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueueCreateResourcePlanResponse")]
	void QueueCreateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/ReadResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/ReadResourcePlanResponse")]
	ResourcePlanDataSet ReadResourcePlan(string filter, Guid projectUid, DateTime startDate, DateTime endDate, short timeScale, bool timephasedFTE, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueueUpdateResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueueUpdateResourcePlanResponse")]
	void QueueUpdateResourcePlan(Guid projectUid, ResourcePlanDataSet rpds, bool timephasedFTE, bool autoCheckIn, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueueDeleteResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueueDeleteResourcePlanResponse")]
	void QueueDeleteResourcePlan(Guid[] projectUids, Guid[] jobUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueuePublishResourcePlan", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/QueuePublishResourcePlanResponse")]
	void QueuePublishResourcePlan(Guid projectUid, Guid jobUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/ReadResourcePlanStatus", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/ResourcePlan/ReadResourcePlanStatusResponse")]
	ResourcePlan.ResPlanStatus ReadResourcePlanStatus(Guid projectUid);
}
