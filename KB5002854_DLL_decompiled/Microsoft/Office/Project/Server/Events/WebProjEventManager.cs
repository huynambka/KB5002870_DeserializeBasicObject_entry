namespace Microsoft.Office.Project.Server.Events;

internal class WebProjEventManager
{
	private ServerEventManager _manager;

	public WebProjEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}
}
