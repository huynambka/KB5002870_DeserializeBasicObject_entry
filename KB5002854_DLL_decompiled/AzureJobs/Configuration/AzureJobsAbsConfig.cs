using System;
using System.IO;
using AbsBlobStore;
using AbsBlobStore.SerializationElements;

namespace AzureJobs.Configuration;

public class AzureJobsAbsConfig : AbsConfig, IEquatable<AzureJobsAbsConfig>
{
	public const string PartitionId = "6c459e70-5a44-4ee2-be82-0f1cc563e134";

	public AzureJobsConfig Config;

	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(AzureJobsConfigElement),
			1
		},
		{
			typeof(AzureJobsProviderElement),
			2
		},
		{
			typeof(AzureJobsMessageProviderSettingsElement),
			3
		}
	};

	internal override string Partition => "6c459e70-5a44-4ee2-be82-0f1cc563e134";

	internal override void Deserialize(Guid requestId, Stream stream)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			AzureJobsConfigElement element = Serialization.ReadElement<AzureJobsConfigElement>(stream, 0uL);
			Config = AzureJobsConfig.Deserialize(element);
		}
	}

	internal override Stream Serialize()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			SerializationWriter serializationWriter = new SerializationWriter(memoryStream);
			Config.Serialize(serializationWriter);
			serializationWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
	}

	public bool Equals(AzureJobsAbsConfig other)
	{
		if (other != null)
		{
			return Config.Equals(other.Config);
		}
		return false;
	}
}
