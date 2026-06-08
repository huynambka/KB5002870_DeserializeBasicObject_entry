using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.Office.Project.Server;

internal static class ChannelFactoryCache
{
	[DebuggerDisplay("ConfigurationName={ConfigurationName}, ChannelShape={ChannelShape.Name}")]
	internal class ChannelDetails : IEquatable<ChannelDetails>
	{
		public string ConfigurationName { get; set; }

		public Type ChannelShape { get; set; }

		public static ChannelDetails CreateFromChannelShape<T>(string configurationName)
		{
			ChannelDetails channelDetails = new ChannelDetails();
			channelDetails.ConfigurationName = configurationName;
			channelDetails.ChannelShape = typeof(T);
			return channelDetails;
		}

		public override int GetHashCode()
		{
			return ConfigurationName.GetHashCode() ^ ChannelShape.GetHashCode();
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (!(obj is ChannelDetails other))
			{
				return false;
			}
			return Equals(other);
		}

		public bool Equals(ChannelDetails other)
		{
			if (other == null)
			{
				return false;
			}
			if (ConfigurationName == other.ConfigurationName)
			{
				return ChannelShape == other.ChannelShape;
			}
			return false;
		}
	}

	private static Dictionary<ChannelDetails, ChannelFactory> factories = new Dictionary<ChannelDetails, ChannelFactory>();

	private static object syncLock = new object();

	public static void AddChannelFactory<T>(string configurationName, ChannelFactory<T> factory)
	{
		if (string.IsNullOrEmpty(configurationName))
		{
			configurationName = "default";
		}
		if (factory == null)
		{
			throw new ArgumentNullException("factory");
		}
		ChannelDetails key = ChannelDetails.CreateFromChannelShape<T>(configurationName);
		lock (syncLock)
		{
			if (!factories.ContainsKey(key))
			{
				factories.Add(key, factory);
			}
		}
	}

	public static bool TryGetChannelFactory<T>(string configurationName, out ChannelFactory<T> factory)
	{
		if (string.IsNullOrEmpty(configurationName))
		{
			configurationName = "default";
		}
		ChannelDetails key = ChannelDetails.CreateFromChannelShape<T>(configurationName);
		lock (syncLock)
		{
			ChannelFactory value = null;
			bool flag = factories.TryGetValue(key, out value);
			if (flag)
			{
				factory = value as ChannelFactory<T>;
			}
			else
			{
				factory = null;
			}
			return flag;
		}
	}

	public static ChannelFactory<T> GetChannelFactory<T>(string configurationName)
	{
		ChannelFactory<T> factory = null;
		if (!TryGetChannelFactory(configurationName, out factory))
		{
			string message = $"Channel factory of shape {typeof(T).Name} with configuration name {configurationName} does not exist";
			throw new KeyNotFoundException(message);
		}
		return factory;
	}

	public static bool RemoveChannelFactory<T>(string configurationName)
	{
		if (string.IsNullOrEmpty(configurationName))
		{
			configurationName = "default";
		}
		ChannelDetails key = ChannelDetails.CreateFromChannelShape<T>(configurationName);
		lock (syncLock)
		{
			ChannelFactory value = null;
			if (factories.TryGetValue(key, out value))
			{
				factories.Remove(key);
				((IDisposable)value).Dispose();
				return true;
			}
			return false;
		}
	}
}
