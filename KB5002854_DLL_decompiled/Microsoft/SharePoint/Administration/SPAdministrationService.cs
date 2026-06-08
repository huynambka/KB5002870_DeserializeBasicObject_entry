using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("D8FB1C93-459A-47ee-AD04-25DDA0B3B630")]
internal class SPAdministrationService : SPWindowsService
{
	internal override bool IsMonitorable => false;

	public override string TypeName => SPResource.GetString("WssAdminServiceInstanceTypeName");

	public override string Description => SPResource.GetString("WssAdminServiceDescription");

	public override bool SystemService => true;

	public SPAdministrationService()
	{
	}

	public SPAdministrationService(string name, SPFarm farm)
		: base(name, farm)
	{
		SPProcessIdentity processIdentity = base.ProcessIdentity;
		processIdentity.CurrentIdentityType = IdentityType.LocalSystem;
		processIdentity.IsCredentialUpdateEnabled = false;
		processIdentity.IsCredentialDeploymentEnabled = false;
	}
}
