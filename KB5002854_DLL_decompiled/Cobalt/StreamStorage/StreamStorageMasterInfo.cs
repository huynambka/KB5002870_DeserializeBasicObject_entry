using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class StreamStorageMasterInfo : ICobaltSerializable
{
	internal static readonly SignatureOnlyBinaryHeader Header = new SignatureOnlyBinaryHeader(StaticGuids.StreamStorageMasterBlobSignatureGuid);

	public ulong StoreMajorVersion { get; set; }

	public ulong StoreMinorVersion { get; set; }

	public ArrayGuid DataElementSerialNumberGuid { get; set; }

	public ArrayGuid IndexSerialNumberGuid { get; set; }

	public ulong MaxSerialNumberBsn { get; set; }

	public StreamStoreConfiguration StoreConfiguration { get; set; }

	public ForensicInfo ForensicInfo { get; set; }

	public StreamStorageMasterInfo()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(StoreMajorVersion);
			num += UInt64BinarySerializer.GetBinarySerializedSize(StoreMinorVersion);
			num += ArrayGuid.GetBinarySerializedSize(DataElementSerialNumberGuid);
			num += ArrayGuid.GetBinarySerializedSize(IndexSerialNumberGuid);
			num += UInt64BinarySerializer.GetBinarySerializedSize(MaxSerialNumberBsn);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, StoreMajorVersion);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, StoreMinorVersion);
			ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, DataElementSerialNumberGuid);
			ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, IndexSerialNumberGuid);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, MaxSerialNumberBsn);
			if (StoreConfiguration != null)
			{
				StoreConfiguration.Serialize(writer, 1, 0);
			}
			if (ForensicInfo != null)
			{
				ForensicInfo.Serialize(writer, 2, 0);
			}
			writer.WriteEndElement();
		}
	}

	public static StreamStorageMasterInfo Deserialize(SerializationReader reader)
	{
		return new StreamStorageMasterInfo(reader);
	}

	private StreamStorageMasterInfo(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				StoreMajorVersion = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					StoreMinorVersion = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						DataElementSerialNumberGuid = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							IndexSerialNumberGuid = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								MaxSerialNumberBsn = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							}
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
				StoreConfiguration = StreamStoreConfiguration.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 2:
				ForensicInfo = ForensicInfo.Deserialize((BinarySerializationReader)serializationReader);
				break;
			}
		}
	}

	public StreamStorageMasterInfo(StreamStorageMasterInfo source)
	{
		StoreMajorVersion = source.StoreMajorVersion;
		StoreMinorVersion = source.StoreMinorVersion;
		DataElementSerialNumberGuid = source.DataElementSerialNumberGuid;
		IndexSerialNumberGuid = source.IndexSerialNumberGuid;
		MaxSerialNumberBsn = source.MaxSerialNumberBsn;
		StoreConfiguration = source.StoreConfiguration;
		ForensicInfo = source.ForensicInfo;
	}

	public Atom Serialize()
	{
		return CobaltSerializable.Serialize(this, Header);
	}

	public static StreamStorageMasterInfo Deserialize(Atom data)
	{
		return CobaltSerializable.Deserialize<StreamStorageMasterInfo>(data, Header);
	}
}
