using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.MossHost;

[Guid("303A04FF-1DE8-4bde-B60C-3AD03B8B00EB")]
[SupportedServiceApplication("93E231CB-8DCB-4df6-9671-654B64392377", "1.0.0.0", typeof(AccessServicesWebServiceApplicationProxy))]
internal sealed class AccessServicesWebServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
{
	internal static AccessServicesWebServiceProxy Local
	{
		get
		{
			SPServiceProxyCollection serviceProxies = LocalFarm.ServiceProxies;
			if (serviceProxies == null)
			{
				throw new InvalidOperationException("The SharePoint farm has not been provisioned properly.");
			}
			AccessServicesWebServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)serviceProxies).GetValue<AccessServicesWebServiceProxy>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new InvalidOperationException("The AccessServicesWebService has not been properly registered with the config DB.");
			}
			return value;
		}
	}

	private static SPFarm LocalFarm
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				throw new InvalidOperationException("The SharePoint farm has not been provisioned properly.");
			}
			return local;
		}
	}

	public AccessServicesWebServiceProxy()
	{
	}

	internal AccessServicesWebServiceProxy(SPFarm farm)
		: base(farm)
	{
	}

	internal AccessServicesWebServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(AccessServicesWebServiceApplicationProxy) };
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		return new SPPersistedTypeDescription(StringManager.GetString(StringManager.StringId.Administration_Services_ApplicationProxy_Name), StringManager.GetString(StringManager.StringId.Administration_Services_ApplicationProxy_Description));
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(AccessServicesWebServiceApplicationProxy))
		{
			throw new NotSupportedException();
		}
		return (SPServiceApplicationProxy)(object)new AccessServicesWebServiceApplicationProxy(name, (SPIisWebServiceProxy)(object)this, serviceApplicationUri);
	}

	internal AccessServicesWebServiceApplicationProxy GetApplicationProxy(string name)
	{
		return ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)this).ApplicationProxies).GetValue<AccessServicesWebServiceApplicationProxy>(name);
	}
}
