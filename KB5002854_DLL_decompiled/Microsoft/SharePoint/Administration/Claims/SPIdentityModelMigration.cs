using System;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Administration.Claims;

internal static class SPIdentityModelMigration
{
	private static readonly Guid IdfxIdentityKillSwitch = new Guid("A606239F-1095-4A56-9273-D8CDCD7D95FC");

	public static bool UseIdfxCodeKillswitch => SPKillSwitch.IsActivated(IdfxIdentityKillSwitch, "1/26/2018", "AuthZen_CleaningUpIdfxCode");

	public static bool UseDotNetIdentityCodePath => false;
}
