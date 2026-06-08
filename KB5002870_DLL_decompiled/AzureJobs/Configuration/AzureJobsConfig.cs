using System;
using System.Collections.Generic;
using System.Linq;
using AbsBlobStore;
using AbsBlobStore.SerializationElements;

namespace AzureJobs.Configuration;

public class AzureJobsConfig : IEquatable<AzureJobsConfig>
{
	private object _logObject;

	public IEnumerable<AzureMessageProviderConfig> Providers { get; set; }

	public object LogObject => _logObject ?? (_logObject = new
	{
		Providers = ((Providers == null) ? null : Providers.Select((AzureMessageProviderConfig provider) => provider.LogObject).ToArray())
	});

	public AzureJobsConfig(IEnumerable<AzureMessageProviderConfig> providers)
	{
		Providers = providers;
	}

	public bool Equals(AzureJobsConfig other)
	{
		if (other != null)
		{
			return Providers.SequenceEqual(other.Providers);
		}
		return false;
	}

	internal static AzureJobsConfig Deserialize(AzureJobsConfigElement element)
	{
		List<AzureMessageProviderConfig> list = new List<AzureMessageProviderConfig>();
		foreach (SerializationElement child in element.Children)
		{
			if (child is AzureJobsProviderElement element2)
			{
				list.Add(AzureMessageProviderConfig.Deserialize(element2));
			}
		}
		return new AzureJobsConfig(list);
	}

	internal void Serialize(SerializationWriter writer)
	{
		AzureJobsConfigElement element = new AzureJobsConfigElement();
		writer.WriteStart(element);
		foreach (AzureMessageProviderConfig provider in Providers)
		{
			provider.Serialize(writer);
		}
		writer.WriteEnd(element);
	}
}
