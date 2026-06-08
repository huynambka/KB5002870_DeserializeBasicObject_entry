using System.ServiceModel;

namespace Microsoft.Office.Server.Search.Administration;

[ServiceContract]
public interface INotesWebServiceApplication
{
	[OperationContract]
	SERVERITEM[] EnumerateServers();

	[OperationContract]
	SERVERITEM GetServer(string serverName);

	[OperationContract]
	DATABASEITEMID[] EnumerateDatabases(string serverName, string lastSeenDatabase);

	[OperationContract]
	DATABASEITEM GetDatabase(string databaseName);

	[OperationContract]
	NOTESITEM[] EnumerateItems(string databasePath, string lastSeenItem);

	[OperationContract]
	NOTESITEM FetchItem(string itemId);

	[OperationContract]
	NOTESATTACHMENT FetchAttachment(string itemId, string attachmentName);
}
