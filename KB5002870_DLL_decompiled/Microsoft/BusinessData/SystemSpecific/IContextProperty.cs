using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.SystemSpecific;

public interface IContextProperty
{
	IMethodInstance MethodInstance { get; set; }

	ILobSystemInstance LobSystemInstance { get; set; }

	IExecutionContext ExecutionContext { get; set; }
}
