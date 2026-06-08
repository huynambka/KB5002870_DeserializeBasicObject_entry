using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("A0140EA1-2D63-4F20-AF0B-20AA44C6B5F2")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPServiceProxy : SPPersistedUpgradableObject
{
	public virtual SPServiceApplicationProxyCollection ApplicationProxies => new SPServiceApplicationProxyCollection(this);

	protected SPServiceProxy()
	{
	}

	protected SPServiceProxy(string name, SPFarm farm)
		: base(name, farm)
	{
	}

	public virtual SPAdministrationLink GetCreateProxyLink(Type serviceApplicationProxyType)
	{
		if (null == serviceApplicationProxyType)
		{
			throw new ArgumentNullException("serviceApplicationProxyType");
		}
		return new SPAdministrationLink("/_admin/ServiceApplicationConnect.aspx?proxyId=" + base.Id.ToString("N") + "&typeId=" + serviceApplicationProxyType.GUID.ToString("N"));
	}
}
