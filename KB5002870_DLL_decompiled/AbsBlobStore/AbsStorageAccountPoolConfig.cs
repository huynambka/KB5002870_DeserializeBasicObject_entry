using System;
using System.IO;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class AbsStorageAccountPoolConfig : AbsConfig, IEquatable<AbsStorageAccountPoolConfig>
{
	public const string ConfigPartitionId = "bc319146-fe7a-4972-a071-51777e3ddd60";

	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(AbsStorageAccountPoolElement),
			1
		},
		{
			typeof(GeoAndManagementInfoElement),
			2
		},
		{
			typeof(AbsStorageAccountCredPoolElement),
			3
		},
		{
			typeof(AbsStorageAccountCredElement),
			4
		}
	};

	public AbsStorageAccountPool StorageAccountPool { get; private set; }

	internal override string Partition => "bc319146-fe7a-4972-a071-51777e3ddd60";

	public AbsStorageAccountPoolConfig()
	{
	}

	public AbsStorageAccountPoolConfig(AbsStorageAccountPool storageAccountPool)
	{
		if (storageAccountPool == null)
		{
			throw new ArgumentNullException("storageAccountPool");
		}
		StorageAccountPool = storageAccountPool;
	}

	internal static AbsStorageAccountPoolConfig GetConfig(byte[] locatorBytes, Guid requestId)
	{
		try
		{
			AbsConfigBlobLocator<AbsStorageAccountPoolConfig> absConfigBlobLocator = AbsConfigBlobLocator<AbsStorageAccountPoolConfig>.Deserialize(locatorBytes);
			return absConfigBlobLocator.GetConfig(requestId);
		}
		catch (Exception ex)
		{
			Log.WriteTag(34436617u, Log.Tag.Config, Log.Level.Critical, "Failed to get AbsStorageAccountPoolConfig : {0}", ex);
		}
		return null;
	}

	internal override void Deserialize(Guid requestId, Stream stream)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			AbsStorageAccountPoolElement element = Serialization.ReadElement<AbsStorageAccountPoolElement>(stream, 0uL);
			StorageAccountPool = AbsStorageAccountPool.Deserialize(element);
		}
	}

	internal override Stream Serialize()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			SerializationWriter serializationWriter = new SerializationWriter(memoryStream);
			StorageAccountPool.Serialize(serializationWriter);
			serializationWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
	}

	public bool Equals(AbsStorageAccountPoolConfig other)
	{
		if (other != null)
		{
			return StorageAccountPool.Equals(other.StorageAccountPool);
		}
		return false;
	}
}
