using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.AppManagement;

[Guid("6b1a615a-5131-4f24-8324-a5ccbefaa112")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportedServiceApplication("149836e0-c362-442f-810e-76e7c463ada9", "1.0.0.0", typeof(AppManagementServiceApplicationProxy))]
internal class AppManagementServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
{
	public override string TypeName => SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyTypeName");

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppManagementServiceProxy()
	{
	}

	internal AppManagementServiceProxy(SPFarm farm)
		: base(farm)
	{
	}

	internal AppManagementServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
		Name = name;
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(AppManagementServiceApplicationProxy) };
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		return new SPPersistedTypeDescription(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyTypeName"), SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyTypeDescription"));
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(AppManagementServiceApplicationProxy))
		{
			throw new NotSupportedException();
		}
		return new AppManagementServiceApplicationProxy(name, this, serviceApplicationUri, SPPartitionOptions.UniquePartitionPerSubscription);
	}
}
