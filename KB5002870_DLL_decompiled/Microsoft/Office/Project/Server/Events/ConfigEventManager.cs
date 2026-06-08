namespace Microsoft.Office.Project.Server.Events;

internal class ConfigEventManager
{
	private ServerEventManager _manager;

	public ConfigEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}
}
