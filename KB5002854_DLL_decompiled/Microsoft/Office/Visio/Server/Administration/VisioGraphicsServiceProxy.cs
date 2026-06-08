using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Visio.Server.Administration;

[Guid("49EF6FC6-0D6A-471c-B086-D7E2B29BAE57")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportedServiceApplication("ABDAA64B-B1E6-4685-9352-73DEFEB6D662", "1.0.0.0", typeof(VisioGraphicsServiceApplicationProxy))]
internal sealed class VisioGraphicsServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
{
	public VisioGraphicsServiceProxy()
	{
	}

	internal VisioGraphicsServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}

	internal VisioGraphicsServiceProxy(SPFarm farm)
		: base(farm)
	{
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(VisioGraphicsServiceApplicationProxy) };
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		return new SPPersistedTypeDescription(StringResourceManager.GetString("VisioGraphicsServiceProxyName"), StringResourceManager.GetString("VisioGraphicsServiceProxyDescription"));
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(VisioGraphicsServiceApplicationProxy))
		{
			throw new NotSupportedException();
		}
		return (SPServiceApplicationProxy)(object)new VisioGraphicsServiceApplicationProxy(name, this, serviceApplicationUri);
	}
}
