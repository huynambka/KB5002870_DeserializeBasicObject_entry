using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("56161562-EEE6-4905-87F6-72821FA47D1A")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPSecurityTokenService : SPIisWebService
{
	internal const string DefaultLocalObjectName = "SecurityTokenService";

	public override string TypeName => SPResource.GetString("SecurityTokenServiceTypeName");

	public override string Description => SPResource.GetString("SecurityTokenServiceDescription");

	public override bool SystemService => true;

	public override bool Hidden => true;

	internal static SPSecurityTokenService Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString("NoFarmObject"));
			}
			SPSecurityTokenService value = local.Services.GetValue<SPSecurityTokenService>("SecurityTokenService");
			if (null == value)
			{
				throw new InvalidOperationException(SPResource.GetString("NoSecurityTokenServiceObject"));
			}
			return value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPSecurityTokenService()
	{
	}

	internal SPSecurityTokenService(string name, SPFarm farm)
		: this(farm)
	{
	}

	internal SPSecurityTokenService(SPFarm farm)
		: base(farm)
	{
		Name = "SecurityTokenService";
	}
}
