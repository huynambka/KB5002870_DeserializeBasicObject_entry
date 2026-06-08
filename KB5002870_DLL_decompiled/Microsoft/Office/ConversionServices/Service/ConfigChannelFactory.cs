using System;
using System.Configuration;
using System.ServiceModel;
using System.ServiceModel.Configuration;
using System.ServiceModel.Description;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class ConfigChannelFactory<T> : IFormattable
{
	private ConfigurationChannelFactory<T> m_channelFactory;

	internal ConfigurationChannelFactory<T> ChannelFactory
	{
		get
		{
			return m_channelFactory;
		}
		private set
		{
			m_channelFactory = value;
		}
	}

	internal ServiceEndpoint Endpoint => m_channelFactory.Endpoint;

	internal static ConfigChannelFactory<T> Create(string name, string uriScheme)
	{
		string configurationName = name + uriScheme;
		try
		{
			Log.TraceTag(1832021860u, Log.Category.Generic, Log.Level.Verbose, "Channel Factory: Creating for endpoint {0}", configurationName);
			ConfigChannelFactory<T> factory = new ConfigChannelFactory<T>();
			SecurityContext.RunAsProcess(delegate
			{
				Configuration configuration = LoadConfig(configurationName, Helper.ProxyConfigPath);
				factory.ChannelFactory = new ConfigurationChannelFactory<T>(configurationName, configuration, null);
			});
			Log.TraceTag(1832021861u, Log.Category.Generic, Log.Level.Verbose, "Channel Factory: Configuring for claims authentication");
			SPChannelFactoryOperations.ConfigureCredentials<T>((ChannelFactory<T>)factory.ChannelFactory, (SPServiceAuthenticationMode)0);
			Log.TraceTag(1832021862u, Log.Category.Generic, Log.Level.Verbose, "Channel Factory: Completed creation");
			return factory;
		}
		catch (CommunicationException ex)
		{
			Log.TraceTag(2143107u, Log.Category.Generic, Log.Level.Error, "Error creating channel factory for type '{0}' with configuration '{1}': {2}", typeof(T), configurationName, ex);
			throw;
		}
		catch (TimeoutException ex2)
		{
			Log.TraceTag(2143108u, Log.Category.Generic, Log.Level.Error, "Error creating channel factory for type '{0}' with configuration '{1}': {2}", typeof(T), configurationName, ex2);
			throw;
		}
		catch (Exception exc)
		{
			Log.SendExceptionTag(1832021863u, Log.Category.Generic, exc, "Error creating channel factory for type '{0}' with configuration '{1}'.", typeof(T), configurationName);
			throw;
		}
	}

	private ConfigChannelFactory()
	{
	}

	private static Configuration LoadConfig(string configurationName, string configurationFile)
	{
		Log.TraceTag(1832021864u, Log.Category.TimerJob, Log.Level.Verbose, "Channel factory begin loading endpoint config '{0}' from '{1}'", configurationName, configurationFile);
		ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
		exeConfigurationFileMap.ExeConfigFilename = configurationFile;
		Configuration result = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
		Log.TraceTag(1832021865u, Log.Category.TimerJob, Log.Level.Verbose, "Channel factory end loading endpoint config.");
		return result;
	}

	internal T CreateChannel(EndpointAddress address)
	{
		Log.TraceTag(1832021866u, Log.Category.Generic, Log.Level.Verbose, "{0:T}: Creating channel", this);
		T result = SPChannelFactoryOperations.CreateChannelActingAsLoggedOnUser<T>((ChannelFactory<T>)m_channelFactory, address);
		Log.TraceTag(1832021867u, Log.Category.ObjectModel, Log.Level.Verbose, "{0:T}: Channel created", this);
		return result;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Proxy", formatProvider);
	}
}
