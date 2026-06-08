using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/", Name = "CustomFields")]
[XmlSerializerFormat(Style = OperationFormatStyle.Document)]
public interface ICustomFields
{
	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/CheckOutCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/CheckOutCustomFieldsResponse")]
	void CheckOutCustomFields(Guid[] array);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/CheckInCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/CheckInCustomFieldsResponse")]
	void CheckInCustomFields(Guid[] array, bool force);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFieldsResponse")]
	CustomFieldDataSet ReadCustomFields(string xmlFilter, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFieldsByMdPropUids", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFieldsByMdPropUidsResponse")]
	CustomFieldDataSet ReadCustomFieldsByMdPropUids(Guid[] md_prop_uids, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFieldsByEntity", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFieldsByEntityResponse")]
	CustomFieldDataSet ReadCustomFieldsByEntity(Guid entityUid);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/CreateCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/CreateCustomFieldsResponse")]
	void CreateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/UpdateCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/UpdateCustomFieldsResponse")]
	void UpdateCustomFields(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/DeleteCustomFields", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/DeleteCustomFieldsResponse")]
	void DeleteCustomFields(Guid[] CustomFieldIDs);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/CreateCustomFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/CreateCustomFields2Response")]
	void CreateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/UpdateCustomFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/UpdateCustomFields2Response")]
	void UpdateCustomFields2(CustomFieldDataSet cfds, bool validateOnly, bool autoCheckIn);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFields2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFields2Response")]
	CustomFieldDataSet ReadCustomFields2(string xmlFilter, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFieldsByMdPropUids2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFieldsByMdPropUids2Response")]
	CustomFieldDataSet ReadCustomFieldsByMdPropUids2(Guid[] md_prop_uids, bool autoCheckOut);

	[FaultContract(typeof(DefaultServerFault))]
	[FaultContract(typeof(ServerExecutionFault))]
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFieldsByEntity2", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/CustomFields/ReadCustomFieldsByEntity2Response")]
	CustomFieldDataSet ReadCustomFieldsByEntity2(Guid entityUid);
}
