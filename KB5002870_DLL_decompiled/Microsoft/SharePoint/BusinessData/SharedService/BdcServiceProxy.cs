using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[Guid("828604BF-9183-475e-AAAD-01EB8D39E775")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SupportedServiceApplication("8801A560-B15B-41e5-A661-E1AC85BDAD9E", "1.0.0.0", typeof(BdcServiceApplicationProxy))]
public sealed class BdcServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
{
	public override string TypeName => Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_TypeName");

	public BdcServiceProxy()
	{
	}

	internal BdcServiceProxy(SPFarm farm)
		: base(farm)
	{
	}

	internal BdcServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
		Name = name;
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		PersistedLoadControllerThrottleData.EnsureDefaultThrottleData(base.Farm);
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(BdcServiceApplicationProxy) };
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		return new SPPersistedTypeDescription(Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_TypeName"), Resources.ResourceManager.GetString("ApplicationRegistry_BdcServiceProxy_TypeDescription"));
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(BdcServiceApplicationProxy))
		{
			throw new NotSupportedException();
		}
		return new BdcServiceApplicationProxy(name, this, serviceApplicationUri, SPPartitionOptions.UnPartitioned);
	}
}
