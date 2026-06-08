using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("9A8E194B-2E1F-47b0-9F8D-E9FC30E41E53")]
internal sealed class ProjectQueueServiceInstance : ProjectServiceInstanceBase
{
	public ProjectQueueServiceInstance()
	{
	}

	public ProjectQueueServiceInstance(string name, SPServer server, SPWindowsService service)
		: base(name, server, service)
	{
	}

	public override void Provision()
	{
		base.Provision();
		SPFirewallAssistant.CreateOpenTcpPortRule(((SPPersistedObject)((SPServiceInstance)this).Service).DisplayName, new string[1] { string.Empty }, new int[1] { ProjectQueueService.Local.Settings.NetTcpPort }, edgeTraversal: false);
	}

	public override void Unprovision()
	{
		SPFirewallAssistant.DeleteRule(((SPPersistedObject)((SPServiceInstance)this).Service).DisplayName);
		((SPWindowsServiceInstance)this).Unprovision();
	}
}
