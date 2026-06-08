using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/", Name = "LookupTable")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface ILookupTable
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/CheckOutLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/CheckOutLookupTablesResponse")]
	void CheckOutLookupTables(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/CheckInLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/CheckInLookupTablesResponse")]
	void CheckInLookupTables(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/ReadLookupTablesMultiLang", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/ReadLookupTablesMultiLangResponse")]
	LookupTableMultiLangDataSet ReadLookupTablesMultiLang(string xmlFilter, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/CreateLookupTablesMultiLang", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/CreateLookupTablesMultiLangResponse")]
	void CreateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/DeleteLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/DeleteLookupTablesResponse")]
	void DeleteLookupTables(Guid[] ltGuids);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/UpdateLookupTablesMultiLang", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/UpdateLookupTablesMultiLangResponse")]
	void UpdateLookupTablesMultiLang(LookupTableMultiLangDataSet ltds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/ReadLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/ReadLookupTablesResponse")]
	LookupTableDataSet ReadLookupTables(string xmlFilter, bool autoCheckOut, int language);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/ReadLookupTablesByUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/ReadLookupTablesByUidsResponse")]
	LookupTableDataSet ReadLookupTablesByUids(Guid[] ltUidList, bool autoCheckOut, int language);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/ReadLookupTablesMultiLangByUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/ReadLookupTablesMultiLangByUidsResponse")]
	LookupTableMultiLangDataSet ReadLookupTablesMultiLangByUids(Guid[] ltUidList, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/CreateLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/CreateLookupTablesResponse")]
	void CreateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/UpdateLookupTables", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/LookupTable/UpdateLookupTablesResponse")]
	void UpdateLookupTables(LookupTableDataSet ltds, bool validateOnly, bool autoCheckIn, int language);
}
