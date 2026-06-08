using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("A45C45E9-C233-46dc-AC0A-DDA7BA293763")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SearchServiceProxy : SPServiceProxy, IServiceProxyAdministration
{
	public SearchServiceProxy()
	{
	}

	internal SearchServiceProxy(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	public Type[] GetProxyTypes()
	{
		return new Type[0];
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		throw new NotSupportedException();
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		throw new NotSupportedException();
	}
}
