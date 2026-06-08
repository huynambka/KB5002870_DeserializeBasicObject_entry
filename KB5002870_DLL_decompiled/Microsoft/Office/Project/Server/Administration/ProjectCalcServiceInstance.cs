using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("76fd4e63-4f34-4484-90c1-205e47e9c3aa")]
internal sealed class ProjectCalcServiceInstance : ProjectServiceInstanceBase
{
	public ProjectCalcServiceInstance()
	{
	}

	public ProjectCalcServiceInstance(string name, SPServer server, SPWindowsService service)
		: base(name, server, service)
	{
	}

	public override void Provision()
	{
		base.Provision();
		SPFirewallAssistant.CreateOpenTcpPortRule(((SPPersistedObject)((SPServiceInstance)this).Service).DisplayName, new string[1] { string.Empty }, new int[1] { ProjectCalcService.Local.Settings.NetTcpPort }, edgeTraversal: false);
	}

	public override void Unprovision()
	{
		SPFirewallAssistant.DeleteRule(((SPPersistedObject)((SPServiceInstance)this).Service).DisplayName);
		((SPWindowsServiceInstance)this).Unprovision();
	}
}
