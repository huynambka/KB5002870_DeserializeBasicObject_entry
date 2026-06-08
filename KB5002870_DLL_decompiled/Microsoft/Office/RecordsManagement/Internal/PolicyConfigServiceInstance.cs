using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Internal;

[Guid("983FB1FA-0DBD-4987-889E-04B54238907B")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class PolicyConfigServiceInstance : SPServiceInstance
{
	public override bool Hidden => ((SPServiceInstance)this).Service.Hidden;

	public override string DisplayName => ((SPPersistedObject)((SPServiceInstance)this).Service).DisplayName;

	public PolicyConfigServiceInstance()
	{
	}

	public PolicyConfigServiceInstance(string name, SPServer server, PolicyConfigService service)
		: base(name, server, (SPService)(object)service)
	{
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
