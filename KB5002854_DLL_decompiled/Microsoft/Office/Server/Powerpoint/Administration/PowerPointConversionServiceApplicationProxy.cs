using System;
using System.Configuration;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.ServiceModel.Configuration;
using Microsoft.Office.Server.PowerPoint.Conversion;
using Microsoft.Office.Server.PowerPoint.Resources;
using Microsoft.Office.Web.Common;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.PowerPoint.Administration;

[Guid("97B26006-C297-4327-9C57-204BB853F15A")]
[PowerPointConversionServiceApplicationProxyBackupBehavior]
internal sealed class PowerPointConversionServiceApplicationProxy : SPIisWebServiceApplicationProxy, IConversionServiceProvider
{
	private Configuration m_clientConfiguration;

	private ChannelFactory<IConversionService> m_channelFactory;

	private string m_cachedEndpointName;

	private object m_lock = new object();

	[Persisted]
	private PowerPointLoadBalancer m_loadBalancer;

	public override string TypeName => ResourceManager.GetString("PowerPointConversionServiceApplicationProxyName");

	public PowerPointConversionServiceApplicationProxy()
	{
	}

	private PowerPointConversionServiceApplicationProxy(string name, PowerPointConversionServiceProxy serviceProxy, Uri serviceApplicationAddress)
		: base(name, (SPIisWebServiceProxy)(object)serviceProxy, serviceApplicationAddress)
	{
		m_loadBalancer = new PowerPointLoadBalancer(serviceApplicationAddress);
	}

	internal void ResetLoadBalancer()
	{
		Log.TraceTag(598980u, (LogCategory)722, Log.Level.Info, "Resetting the load balancer so it can be reprovisioned.");
		m_loadBalancer = new PowerPointLoadBalancer(((SPIisWebServiceApplicationProxy)this).ServiceEndpointUri);
	}

	public override void Provision()
	{
		Log.TraceTag(598981u, (LogCategory)722, Log.Level.Info, "Begin provisioning PowerPointConversionServiceApplicationProxy, {0}", ((SPPersistedObject)this).Name);
		((SPServiceApplicationProxy)this).Provision();
		((SPServiceLoadBalancer)m_loadBalancer).Provision();
		((SPPersistedObject)this).Update();
		Log.TraceTag(598982u, (LogCategory)722, Log.Level.Info, "Successfully provisioned PowerPointConversionServiceApplicationProxy, {0}", ((SPPersistedObject)this).Name);
	}

	public override void Unprovision(bool deleteData)
	{
		Log.TraceTag(598983u, (LogCategory)722, Log.Level.Info, "Begin unprovisioning PowerPointConversionServiceApplicationProxy, {0}", ((SPPersistedObject)this).Name);
		((SPServiceLoadBalancer)m_loadBalancer).Unprovision();
		((SPServiceApplicationProxy)this).Unprovision(deleteData);
		((SPPersistedObject)this).Update();
		Log.TraceTag(598984u, (LogCategory)722, Log.Level.Info, "Successfully unprovisioned PowerPointConversionServiceApplicationProxy, {0}", ((SPPersistedObject)this).Name);
	}

	private static string GetEndpointName(Uri endpointAddress)
	{
		string text = null;
		if (endpointAddress.Scheme == Uri.UriSchemeHttp)
		{
			return "fast";
		}
		if (endpointAddress.Scheme == Uri.UriSchemeHttps)
		{
			return "secure";
		}
		throw new InvalidOperationException("The specified address is not a valid endpoint");
	}

	private ChannelFactory<IConversionService> GetChannelFactory(Uri endpointAddress)
	{
		string endpointName = GetEndpointName(endpointAddress);
		if (!endpointName.Equals(m_cachedEndpointName, StringComparison.OrdinalIgnoreCase) || m_channelFactory == null)
		{
			lock (m_lock)
			{
				if (!endpointName.Equals(m_cachedEndpointName, StringComparison.OrdinalIgnoreCase))
				{
					m_channelFactory = null;
					m_cachedEndpointName = endpointName;
				}
				if (m_channelFactory == null)
				{
					if (m_clientConfiguration == null)
					{
						string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\PowerPointConversion");
						Log.TraceTag(598985u, (LogCategory)722, Log.Level.Info, "Opening the PowerPoint Conversion client config file.");
						m_clientConfiguration = ((SPServiceApplicationProxy)this).OpenClientConfiguration(currentGenericSetupPath);
						Log.TraceTag(598986u, (LogCategory)722, Log.Level.Info, "Successfully loaded the PowerPoint Conversion client configuration.");
					}
					Log.TraceTag(598987u, (LogCategory)722, Log.Level.Info, "Constructing channel factory for the PowerPoint Conversion service");
					m_channelFactory = new ConfigurationChannelFactory<IConversionService>(endpointName, m_clientConfiguration, null);
					SPChannelFactoryOperations.ConfigureCredentials<IConversionService>(m_channelFactory, (SPServiceAuthenticationMode)0);
					Log.TraceTag(598988u, (LogCategory)722, Log.Level.Info, "Successfully constructed channel factory for the PowerPoint Conversion service");
				}
			}
		}
		return m_channelFactory;
	}

	public Uri GetEndpointAddress(string loadBalancingKey)
	{
		return m_loadBalancer.GetEndpointAddress(loadBalancingKey);
	}

	public void ReportFailedEndpointAddress(Uri failedEndpointAddress)
	{
		m_loadBalancer.ReportFailedEndpointAddress(failedEndpointAddress);
	}

	public IConversionService GetService(Uri endpointAddress)
	{
		EndpointAddress endpointAddress2 = new EndpointAddress(endpointAddress);
		ChannelFactory<IConversionService> channelFactory = GetChannelFactory(endpointAddress);
		Log.TraceTag(1709974u, (LogCategory)722, Log.Level.Verbose, "Creating channel for URI {0}", endpointAddress.AbsoluteUri);
		return SPChannelFactoryOperations.CreateChannelAsProcess<IConversionService>(channelFactory, endpointAddress2);
	}

	public static PowerPointConversionServiceApplicationProxy CreateLocal(string name, PowerPointConversionServiceApplication application)
	{
		PowerPointConversionServiceProxy local = PowerPointConversionServiceProxy.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Local PowerPointConversionServiceProxy not found");
		}
		return Create(name, local, application);
	}

	public static PowerPointConversionServiceApplicationProxy Create(string name, PowerPointConversionServiceProxy serviceProxy, PowerPointConversionServiceApplication application)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)serviceProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceProxy");
		}
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("application");
		}
		Log.TraceTag(598990u, (LogCategory)722, Log.Level.Info, "Creating PowerPointConversionServiceApplicationProxy, {0}, for application {1}", name, ((SPPersistedObject)application).Name);
		string message = null;
		if (!ValidateName(name, serviceProxy, out message))
		{
			throw new ArgumentException("The specified name is not valid", "name");
		}
		PowerPointConversionServiceApplicationProxy powerPointConversionServiceApplicationProxy = new PowerPointConversionServiceApplicationProxy(name, serviceProxy, ((SPIisWebServiceApplication)application).Uri);
		((SPPersistedObject)powerPointConversionServiceApplicationProxy).Update();
		Log.TraceTag(598991u, (LogCategory)722, Log.Level.Info, "Created a new PowerPointConversionServiceApplicationProxy, {0}, for application {1}", name, ((SPPersistedObject)application).Name);
		return powerPointConversionServiceApplicationProxy;
	}

	public static bool ValidateName(string name, PowerPointConversionServiceProxy serviceProxy, out string message)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)serviceProxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceProxy");
		}
		bool result = true;
		message = null;
		if ((SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)serviceProxy).ApplicationProxies).GetValue<PowerPointConversionServiceApplicationProxy>(name) != (SPPersistedObject)null)
		{
			message = ResourceManager.GetString("NameIsNotUnique", name);
			result = false;
		}
		return result;
	}
}
