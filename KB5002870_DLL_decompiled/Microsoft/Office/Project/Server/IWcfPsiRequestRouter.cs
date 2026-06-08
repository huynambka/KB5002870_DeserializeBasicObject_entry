using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.Office.Project.Server;

[ServiceContract(SessionMode = SessionMode.Allowed)]
public interface IWcfPsiRequestRouter
{
	[OperationContract(Action = "*", IsOneWay = false, ReplyAction = "*")]
	Message ProcessMessage(Message message);
}
