using System;
using System.Configuration;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.ServiceModel.Configuration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("66EC0394-BE11-45EB-AC97-AB393BF0865A")]
[IisWebServiceApplicationProxyBackupBehavior]
internal sealed class PsiServiceApplicationProxy : SPIisWebServiceApplicationProxy
{
	[Persisted]
	private SPServiceLoadBalancer loadBalancer;

	public override string TypeName => PrjAdminResourceManager.GetLocalizedString("PsiServiceAppProxy_TypeName");

	internal SPServiceLoadBalancer LoadBalancer => loadBalancer;

	public PsiServiceApplicationProxy()
	{
	}

	internal PsiServiceApplicationProxy(string name, PsiServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, (SPIisWebServiceProxy)(object)serviceProxy, serviceApplicationAddress)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		loadBalancer = (SPServiceLoadBalancer)new SPRoundRobinServiceLoadBalancer(serviceApplicationAddress);
	}

	public override void Provision()
	{
		loadBalancer.Provision();
		((SPServiceApplicationProxy)this).Provision();
		((SPPersistedObject)this).Update();
	}

	public override void Unprovision(bool deleteData)
	{
		loadBalancer.Unprovision();
		((SPServiceApplicationProxy)this).Unprovision(deleteData);
		((SPPersistedObject)this).Update();
	}

	internal static string GetEndpointConfigurationName(Uri address)
	{
		if (address == null)
		{
			throw new ArgumentNullException("address");
		}
		if (address.Scheme == Uri.UriSchemeHttps)
		{
			return "secure";
		}
		return "fast";
	}

	internal ChannelFactory<T> CreateChannelFactory<T>(string endpointConfigurationName)
	{
		ChannelFactory<T> factory = null;
		if (ChannelFactoryCache.TryGetChannelFactory(endpointConfigurationName, out factory))
		{
			return factory;
		}
		string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("webclients\\projectserver");
		Configuration configuration = ((SPServiceApplicationProxy)this).OpenClientConfiguration(currentGenericSetupPath);
		ConfigurationChannelFactory<T> configurationChannelFactory = new ConfigurationChannelFactory<T>(endpointConfigurationName, configuration, null);
		SPChannelFactoryOperations.ConfigureCredentials<T>((ChannelFactory<T>)configurationChannelFactory, (SPServiceAuthenticationMode)0);
		ChannelFactoryCache.AddChannelFactory(endpointConfigurationName, configurationChannelFactory);
		return configurationChannelFactory;
	}
}
