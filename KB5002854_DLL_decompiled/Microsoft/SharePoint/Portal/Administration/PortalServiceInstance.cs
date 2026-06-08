using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Administration;

[Guid("1C65FF1A-2A7C-45B4-A79B-69D0197715AB")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PortalServiceInstance : SPServiceInstance
{
	public override string TypeName => StringResourceManager.GetString((LocStringId)7045);

	public override SPActionLink ManageLink => new SPActionLink((SPActionLinkType)0);

	public override SPActionLink ProvisionLink => new SPActionLink((SPActionLinkType)1);

	public override SPActionLink UnprovisionLink => new SPActionLink((SPActionLinkType)1);

	public PortalServiceInstance(SPServer server, PortalService service)
		: base(string.Empty, server, (SPService)(object)service)
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
	}

	public PortalServiceInstance(string name, SPServer server, PortalService service)
		: base(name, server, (SPService)(object)service)
	{
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
	}

	public PortalServiceInstance()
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between I4 and Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between I4 and Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole && 2 != (int)serverRole && 1 != (int)serverRole && 5 != (int)serverRole && 6 != (int)serverRole)
		{
			return 8 == (int)serverRole;
		}
		return true;
	}
}
