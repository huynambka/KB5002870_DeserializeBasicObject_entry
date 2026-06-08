using System;
using System.CodeDom.Compiler;
using System.ServiceModel;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Application;

[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[ServiceContract(Namespace = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/")]
public interface IAccessServiceSoap
{
	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetHealthScoreAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetHealthScore", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetHealthScoreResponse")]
	[XmlSerializerFormat]
	CommandResult GetHealthScore();

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/OpenSessionAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/OpenSession", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/OpenSessionResponse")]
	[XmlSerializerFormat]
	CommandResult OpenSession(CommandParameter parameter, CultureCommandParameter cultureParameter, out string sessionId, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/CloseSessionAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/CloseSession", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/CloseSessionResponse")]
	[XmlSerializerFormat]
	CommandResult CloseSession(CommandParameter parameter, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/KeepAliveAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/KeepAlive", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/KeepAliveResponse")]
	[XmlSerializerFormat]
	CommandResult KeepAlive(CommandParameter parameter, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/OpenResultSetAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/OpenResultSet", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/OpenResultSetResponse")]
	[XmlSerializerFormat]
	CommandResult OpenResultSet(CommandParameter parameter, string webUrl, string source, string restriction, KeyValuePair[] queryParameters, string sortExpression, string filterExpression, string[] aggregateExpressions, string moniker, int startRowIndex, int maximumRows, bool autoResync, out string tableXml, out object[] aggregateValues, out int totalRowCount, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetDataAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetData", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetDataResponse")]
	[XmlSerializerFormat]
	CommandResult GetData(CommandParameter parameter, string webUrl, string moniker, int startRowIndex, int maximumRows, CacheCommands cacheCommands, string sortExpression, string filter, out string tableXml, out object[] aggregateValues, out int totalRowCount, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/InsertDataAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/InsertData", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/InsertDataResponse")]
	[XmlSerializerFormat]
	CommandResult InsertData(CommandParameter parameter, string webUrl, string moniker, string listName, KeyValuePair[] values, out int recordsInserted, out string dataMacroId, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/UpdateDataAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/UpdateData", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/UpdateDataResponse")]
	[XmlSerializerFormat]
	CommandResult UpdateData(CommandParameter parameter, string webUrl, string moniker, string listName, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] oldValues, out int recordsUpdated, out string dataMacroId, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/DeleteDataAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/DeleteData", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/DeleteDataResponse")]
	[XmlSerializerFormat]
	CommandResult DeleteData(CommandParameter parameter, string webUrl, string moniker, string listName, KeyValuePair[] keys, KeyValuePair[] oldValues, out int recordsDeleted, out string dataMacroId, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/UpdateCacheAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/UpdateCache", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/UpdateCacheResponse")]
	[XmlSerializerFormat]
	CommandResult UpdateCache(CommandParameter parameter, string webUrl, string moniker, int key, KeyValuePair[] values, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/FixupRowAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/FixupRow", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/FixupRowResponse")]
	[XmlSerializerFormat]
	CommandResult FixupRow(CommandParameter parameter, string webUrl, string moniker, KeyValuePair[] keys, KeyValuePair[] values, out string tableXml, out object[] aggregateValues, out int totalRowCount, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetDistinctValuesAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetDistinctValues", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetDistinctValuesResponse")]
	[XmlSerializerFormat]
	CommandResult GetDistinctValues(CommandParameter parameter, string moniker, string columnName, int maximumRows, out string tableXml, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetMacroStateAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetMacroState", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/GetMacroStateResponse")]
	[XmlSerializerFormat]
	CommandResult GetMacroState(CommandParameter parameter, string macroInstanceId, out DataMacroInstanceState instance, Guid correlationId);

	[FaultContract(typeof(AccessServerMessage), Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/RunDataMacroAccessServerMessageFault")]
	[OperationContract(Action = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/RunDataMacro", ReplyAction = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServerInternalService/AccessServiceSoap/RunDataMacroResponse")]
	[XmlSerializerFormat]
	CommandResult RunDataMacro(CommandParameter parameter, string webUrl, string listName, string macroName, int itemID, KeyValuePair[] oldItemFields, KeyValuePair[] newItemFields, KeyValuePair[] macroParameters, string macroInstanceId, Guid correlationId);
}
