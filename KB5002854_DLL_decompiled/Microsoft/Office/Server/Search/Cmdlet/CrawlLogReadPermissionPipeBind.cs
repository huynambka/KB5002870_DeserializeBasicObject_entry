using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class CrawlLogReadPermissionPipeBind : SPCmdletPipeBind<SecurityRole>
{
	private SecurityRole pipedObject;

	public CrawlLogReadPermissionPipeBind(SecurityRole inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SecurityRole securityRole)
	{
		pipedObject = securityRole;
	}

	public override SecurityRole Read()
	{
		return pipedObject;
	}

	public SecurityRole Read(SPCmdletPipeBind<SearchServiceApplication> searchAppPipeBind, Guid tenantId, string roleName)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = searchAppPipeBind.Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		SecurityRole val2 = new SecurityRole(val);
		val2.RoleName = roleName;
		val2.TenantId = tenantId;
		return val2;
	}
}
