using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface IExecutionInfo : IDisposable
{
	ILobSystemInstance LobSystemInstance { get; }

	Exception Exception { get; }
}
