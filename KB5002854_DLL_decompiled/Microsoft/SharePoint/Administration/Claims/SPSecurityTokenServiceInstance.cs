using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Claims;

[Guid("9086F16B-2D39-46e5-B199-943BDC7F06E2")]
internal sealed class SPSecurityTokenServiceInstance : SPIisWebServiceInstance
{
	internal const string DefaultLocalObjectName = "SecurityTokenServiceInstance";

	public override string TypeName => SPResource.GetString("SecurityTokenServiceTypeName");

	internal static SPSecurityTokenServiceInstance Local => SPServer.Local.ServiceInstances.GetValue<SPSecurityTokenServiceInstance>("SecurityTokenServiceInstance");

	[EditorBrowsable(EditorBrowsableState.Never)]
	public SPSecurityTokenServiceInstance()
	{
	}

	internal SPSecurityTokenServiceInstance(string name, SPServer server, SPSecurityTokenService service)
		: this(server, service)
	{
	}

	internal SPSecurityTokenServiceInstance(SPServer server, SPSecurityTokenService service)
		: base(server, service)
	{
		Name = "SecurityTokenServiceInstance";
	}

	internal void InternalUnprovision()
	{
		base.Unprovision();
	}

	internal void InternalDelete()
	{
		base.Delete();
	}

	public override void Unprovision()
	{
		throw new InvalidOperationException(SPResource.GetString("SystemServiceInstanceCannotBeDeleted"));
	}

	public override void Delete()
	{
		throw new InvalidOperationException(SPResource.GetString("SystemServiceInstanceCannotBeDeleted"));
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (serverRole == SPServerRole.Invalid)
		{
			ULS.SendTraceTag(8753539u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Security Token Service cannot be provisioned on non-SharePoint server. Return false for ShouldProvision().");
			return false;
		}
		return true;
	}
}
