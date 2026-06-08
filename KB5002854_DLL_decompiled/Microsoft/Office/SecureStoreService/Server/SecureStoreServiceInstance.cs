using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Guid("84C582ED-5773-4E0B-9145-2A39604F7C84")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => Resources.ResourceManager.GetString("SharedServiceInstance_TypeName");

	public SecureStoreServiceInstance()
	{
	}

	internal SecureStoreServiceInstance(SPServer server, SecureStoreService service)
		: this(string.Empty, server, service)
	{
	}

	internal SecureStoreServiceInstance(string name, SPServer server, SecureStoreService service)
		: base(server, (SPIisWebService)(object)service)
	{
		((SPPersistedObject)this).Name = name;
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole && 2 != (int)serverRole)
		{
			return 1 == (int)serverRole;
		}
		return true;
	}
}
