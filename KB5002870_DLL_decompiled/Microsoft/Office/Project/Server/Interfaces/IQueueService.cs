using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/", Name = "QueueService")]
public interface IQueueService
{
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/NotifyJobAvailable", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/NotifyJobAvailableResponse")]
	void NotifyJobAvailable(Guid siteId, int jobCount);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/NotifySiteMove", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/NotifySiteMoveResponse")]
	void NotifySiteMove(Guid siteId);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/CancelJob", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/CancelJob")]
	void CancelJob(Guid siteId, Guid jobId);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/GetServicedSiteIds", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/GetServicedSiteIds")]
	Guid[] GetServicedSiteIds();

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/GetInFlightJobData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/GetInFlightJobData")]
	QueueInFlightJobData[] GetInFlightJobData();

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/GetServiceInternalStateData", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/QueueService/GetServiceInternalStateData")]
	QueueServiceInternalStateData[] GetServiceInternalStateData();
}
