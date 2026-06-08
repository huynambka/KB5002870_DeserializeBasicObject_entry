using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("5EE49301-B20B-4585-B787-8ADF5388AAF1")]
internal sealed class ProjectEventServiceInstance : ProjectServiceInstanceBase
{
	public ProjectEventServiceInstance()
	{
	}

	public ProjectEventServiceInstance(string name, SPServer server, SPWindowsService service)
		: base(name, server, service)
	{
	}

	public override void Provision()
	{
		base.Provision();
		SPFirewallAssistant.CreateOpenTcpPortRule(((SPPersistedObject)((SPServiceInstance)this).Service).DisplayName, new string[1] { string.Empty }, new int[1] { ProjectEventService.Local.Settings.NetTcpPort }, edgeTraversal: false);
	}

	public override void Unprovision()
	{
		SPFirewallAssistant.DeleteRule(((SPPersistedObject)((SPServiceInstance)this).Service).DisplayName);
		((SPWindowsServiceInstance)this).Unprovision();
	}
}
