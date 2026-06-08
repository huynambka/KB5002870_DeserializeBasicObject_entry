using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "154360b4-899f-4237-b0ed-3e35f014c748")]
internal class PageSizes
{
	private PSContext _server;

	[ClientCallableProperty]
	public int EngagementsTimephased => _server.EngagementsTimephasedPageSize;

	[ClientCallableProperty]
	public int EnterpriseResources => _server.EnterpriseResourcesPageSize;

	[ClientCallableProperty]
	public int Projects => _server.ProjectsPageSize;

	[ClientCallable]
	internal PageSizes(PSContext server)
	{
		_server = server;
	}
}
