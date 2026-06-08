using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Driver/", Name = "Driver")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface IDriver
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/CreateDriver", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/CreateDriverResponse")]
	void CreateDriver(DriverDataSet dsDriver);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/ReadDriverList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/ReadDriverListResponse")]
	DriverDataSet ReadDriverList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/ReadDriver", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/ReadDriverResponse")]
	DriverDataSet ReadDriver(Guid driverUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/DeleteDrivers", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/DeleteDriversResponse")]
	void DeleteDrivers(Guid[] driverUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/UpdateDriver", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/UpdateDriverResponse")]
	DriverDataSet UpdateDriver(DriverDataSet dsDriver);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/ReadPrioritization", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/ReadPrioritizationResponse")]
	DriverPrioritizationDataSet ReadPrioritization(Guid prioritizationUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/CreatePrioritization", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/CreatePrioritizationResponse")]
	DriverPrioritizationDataSet CreatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/DeletePrioritizations", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/DeletePrioritizationsResponse")]
	void DeletePrioritizations(Guid[] prioritizationUids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/UpdatePrioritization", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/UpdatePrioritizationResponse")]
	DriverPrioritizationDataSet UpdatePrioritization(DriverPrioritizationDataSet driverPrioritizationDataSet);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/Driver/ReadPrioritizationList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/Driver/ReadPrioritizationListResponse")]
	DriverPrioritizationDataSet ReadPrioritizationList();
}
