using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/", Name = "CubeAdmin")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface ICubeAdmin
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/QueueCBSRequest", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/QueueCBSRequestResponse")]
	Guid QueueCBSRequest(CBSRequestMessage settingcbsMsg);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/ReadCubeFieldSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/ReadCubeFieldSettingsResponse")]
	CubeFieldSettingDataSet ReadCubeFieldSettings();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateCubeCalculatedMemberDefintion", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateCubeCalculatedMemberDefintionResponse")]
	void UpdateCubeCalculatedMemberDefintion(CubeCalculatedMemberDataSet calculatedMembersDataset);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateCubeFieldSettingForDimension", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateCubeFieldSettingForDimensionResponse")]
	void UpdateCubeFieldSettingForDimension(Guid[] Dim_Project_PropUID_Add, Guid[] Dim_Project_PropUID_Del, Guid[] Dim_Resource_PropUID_Add, Guid[] Dim_Resource_PropUID_Del, Guid[] Dim_Task_PropUID_Add, Guid[] Dim_Task_PropUID_Del, Guid[] Dim_Assignment_PropUID_Add, Guid[] Dim_Assignment_PropUID_Del);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateCubeFieldSettingForMeasure", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateCubeFieldSettingForMeasureResponse")]
	void UpdateCubeFieldSettingForMeasure(Guid[] Measure_Project_PropUID_Add, Guid[] Measure_Project_PropUID_Del, Guid[] Measure_Resource_PropUID_Add, Guid[] Measure_Resource_PropUID_Del, Guid[] Measure_Task_PropUID_Add, Guid[] Measure_Task_PropUID_Del, Guid[] Measure_Assignment_PropUID_Add, Guid[] Measure_Assignment_PropUID_Del);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/ReadCalculatedMemberDefinitions", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/ReadCalculatedMemberDefinitionsResponse")]
	CubeCalculatedMemberDataSet ReadCalculatedMemberDefinitions();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateOlapDatabaseSettings", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateOlapDatabaseSettingsResponse")]
	void UpdateOlapDatabaseSettings(Guid olapDatabaseGuidCube, CubeSettingsDataSet cubeSettings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/CreateOlapDatabase", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/CreateOlapDatabaseResponse")]
	void CreateOlapDatabase(Guid olapDatabaseGuidCube, CubeSettingsDataSet cubeSettings);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/ReadOlapDatabaseSetting", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/ReadOlapDatabaseSettingResponse")]
	CubeSettingsDataSet ReadOlapDatabaseSetting(Guid olapDatabaseGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/ReadOlapDatabaseSettingList", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/ReadOlapDatabaseSettingListResponse")]
	CubeSettingsDataSet ReadOlapDatabaseSettingList();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/DeleteOlapDatabaseSetting", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/DeleteOlapDatabaseSettingResponse")]
	void DeleteOlapDatabaseSetting(Guid olapDatabaseGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/GetDefaultOlapDatabase", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/GetDefaultOlapDatabaseResponse")]
	Guid GetDefaultOlapDatabase();

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/SetDefaultOlapDatabase", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/SetDefaultOlapDatabaseResponse")]
	void SetDefaultOlapDatabase(Guid olapDatabaseGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/SetOlapDatabaseEnabled", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/SetOlapDatabaseEnabledResponse")]
	void SetOlapDatabaseEnabled(Guid olapDatabaseGuid, bool isEnabled);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/BuildOlapDatabase", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/BuildOlapDatabaseResponse")]
	Guid BuildOlapDatabase(Guid olapDatabaseGuid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateCubeCalculatedMemberDefinition", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CubeAdmin/UpdateCubeCalculatedMemberDefinitionResponse")]
	void UpdateCubeCalculatedMemberDefinition(CubeCalculatedMemberDataSet calculatedMembersDataset);
}
