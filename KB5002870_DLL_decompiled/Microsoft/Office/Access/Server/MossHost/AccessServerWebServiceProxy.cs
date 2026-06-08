using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Server.MossHost;

[Guid("4E484F0D-EB36-49e8-8E60-4008CC730562")]
[SupportedServiceApplication("15CE6DFE-9527-44cd-9DF1-3C6EA551308A", "1.0.0.0", typeof(AccessServerWebServiceApplicationProxy))]
internal sealed class AccessServerWebServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
{
	internal static AccessServerWebServiceProxy Local
	{
		get
		{
			SPServiceProxyCollection serviceProxies = LocalFarm.ServiceProxies;
			if (serviceProxies == null)
			{
				throw new InvalidOperationException("The SharePoint farm has not been provisioned properly.");
			}
			AccessServerWebServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)serviceProxies).GetValue<AccessServerWebServiceProxy>();
			if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
			{
				throw new InvalidOperationException("The AccessServerWebService has not been properly registered with the config DB.");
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

	public AccessServerWebServiceProxy()
	{
	}

	internal AccessServerWebServiceProxy(SPFarm farm)
		: base(farm)
	{
	}

	internal AccessServerWebServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(AccessServerWebServiceApplicationProxy) };
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		return new SPPersistedTypeDescription(StringManager.GetString(StringManager.StringId.Administration_Services_ApplicationProxy_Name, false, StringManager.EncodingType.NoEncoding), StringManager.GetString(StringManager.StringId.Administration_Services_ApplicationProxy_Description, false, StringManager.EncodingType.NoEncoding));
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(AccessServerWebServiceApplicationProxy))
		{
			throw new NotSupportedException();
		}
		return (SPServiceApplicationProxy)(object)new AccessServerWebServiceApplicationProxy(name, (SPIisWebServiceProxy)(object)this, serviceApplicationUri);
	}

	internal AccessServerWebServiceApplicationProxy GetApplicationProxy(string name)
	{
		return ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)this).ApplicationProxies).GetValue<AccessServerWebServiceApplicationProxy>(name);
	}
}
