using System;
using System.IO;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class AbsContainerPoolConfig : AbsConfig, IEquatable<AbsContainerPoolConfig>
{
	public const string ConfigPartitionId = "9c67e2a5-ad21-4993-aedc-70e648779803";

	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(AbsContainerPoolElement),
			1
		},
		{
			typeof(AbsContainerElement),
			2
		},
		{
			typeof(GeoAndManagementInfoElement),
			3
		}
	};

	public AbsContainerPool ContainerPool { get; private set; }

	internal override string Partition => "9c67e2a5-ad21-4993-aedc-70e648779803";

	internal static AbsContainerPoolConfig GetConfig(byte[] locatorBytes, Guid requestId)
	{
		using (MemoryStream stream = new MemoryStream(locatorBytes))
		{
			try
			{
				AbsConfigBlobLocator<AbsContainerPoolConfig> absConfigBlobLocator = AbsConfigBlobLocator<AbsContainerPoolConfig>.Deserialize(stream);
				return absConfigBlobLocator.GetConfig(requestId);
			}
			catch (Exception ex)
			{
				Log.WriteTag(24991187u, Log.Tag.Config, Log.Level.Critical, "Failed to get AbsContainerPoolConfig : {0}", ex);
			}
		}
		return null;
	}

	public AbsContainerPoolConfig()
	{
	}

	public AbsContainerPoolConfig(AbsContainerPool containerPool)
	{
		ContainerPool = containerPool;
	}

	internal override void Deserialize(Guid requestId, Stream stream)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			AbsContainerPoolElement element = Serialization.ReadElement<AbsContainerPoolElement>(stream, 0uL);
			ContainerPool = AbsContainerPool.Deserialize(element);
		}
	}

	internal override Stream Serialize()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			SerializationWriter serializationWriter = new SerializationWriter(memoryStream);
			ContainerPool.Serialize(serializationWriter);
			serializationWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
	}

	public bool Equals(AbsContainerPoolConfig other)
	{
		if (other != null)
		{
			if (ContainerPool != null || other.ContainerPool != null)
			{
				return ContainerPool.Equals(other.ContainerPool);
			}
			return true;
		}
		return false;
	}
}
