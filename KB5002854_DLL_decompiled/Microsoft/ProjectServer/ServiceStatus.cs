using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "F256F605-BB33-4D62-B206-72A06A765075")]
internal class ServiceStatus
{
	private PSContext _server;

	[ClientCallableProperty]
	public bool IsReadOnly => _server.IsReadOnly;

	[ClientCallableProperty]
	public bool IsDelegate => _server.IsDelegate;

	[ClientCallable]
	internal ServiceStatus(PSContext server)
	{
		_server = server;
	}

	[ClientCallableMethod]
	public void StopDelegation()
	{
		_server.StopDelegation();
	}
}
