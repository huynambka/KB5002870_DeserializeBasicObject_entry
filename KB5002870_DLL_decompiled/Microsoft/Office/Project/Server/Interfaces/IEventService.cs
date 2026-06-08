using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Interfaces;

[ServiceContract(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/EventService/", ConfigurationName = "EventService")]
public interface IEventService
{
	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/EventService/FirePostDelegate", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/EventService/FirePostDelegateResponse")]
	void FirePostDelegate(PSContextInfo contextInfo, string name, byte[] postEvent);

	[OperationContract(Action = "http://schemas.microsoft.com/office/project/server/webservices/EventService/FirePreDelegate", ReplyAction = "http://schemas.microsoft.com/office/project/server/webservices/EventService/FirePreDelegateResponse")]
	byte[] FirePreDelegate(PSContextInfo contextInfo, string name, byte[] preEvent);
}
