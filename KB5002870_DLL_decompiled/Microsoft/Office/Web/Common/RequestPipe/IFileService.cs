using System.ServiceModel;

namespace Microsoft.Office.Web.Common.RequestPipe;

[ServiceContract]
[ServiceKnownType("GetKnownTypes", typeof(MessageList))]
public interface IFileService
{
	[OperationContract]
	FileItem GetFileItemForWrite(string itemName);

	[OperationContract]
	void NotifyClosed(string itemName);
}
