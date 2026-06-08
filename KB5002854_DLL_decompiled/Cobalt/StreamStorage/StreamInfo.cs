using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

[AutoRandomUsingConstructor]
public class StreamInfo : ICobaltSerializable, ICloneable
{
	public StreamPath StreamPath { get; private set; }

	public bool Exists { get; private set; }

	public ulong Length { get; private set; }

	public byte[] XorHash { get; private set; }

	public Atom CoherencyToken { get; private set; }

	public StreamInfo()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		byte b = 0;
		checked
		{
			b = (byte)(b | (Exists ? 1 : 0));
			ulong num = 0uL;
			num += Path.GetBinarySerializedSize(StreamPath);
			num += UInt64BinarySerializer.GetBinarySerializedSize(Length);
			num += Atom.GetBinarySerializedSize(CoherencyToken);
			num++;
			num += ByteArrayBinarySerializer.GetBinarySerializedSize(XorHash);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Length);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
			binarySerializationWriter.BinaryWriter.Write(b);
			ByteArrayBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, XorHash);
			writer.WriteEndElement();
		}
	}

	public static StreamInfo Deserialize(SerializationReader reader)
	{
		return new StreamInfo(reader);
	}

	private StreamInfo(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				StreamPath = StreamPath.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					Length = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							byte b = binaryItemGroupReader.BinaryReader.ReadByte();
							if (binaryItemGroupReader.MoreItems)
							{
								XorHash = ByteArrayBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								Exists = (b & 1) > 0;
							}
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected StreamInfo(StreamInfo source)
	{
		StreamPath = ((source.StreamPath != null) ? ((StreamPath)source.StreamPath.Clone()) : null);
		Exists = source.Exists;
		Length = source.Length;
		CoherencyToken = ((source.CoherencyToken != null) ? ((Atom)source.CoherencyToken.Clone()) : null);
		XorHash = ((source.XorHash != null) ? ((byte[])source.XorHash.Clone()) : null);
	}

	public virtual object Clone()
	{
		return new StreamInfo(this);
	}

	public StreamInfo(StreamPath streamPath, bool exists, ulong length, byte[] xorHash, Atom coherencyToken)
	{
		StreamPath = streamPath;
		Exists = exists;
		Length = length;
		XorHash = xorHash;
		CoherencyToken = coherencyToken;
	}

	[AutoRandomConstructor]
	public StreamInfo(StreamPath streamPath, ulong length, byte[] xorHash, Atom coherencyToken)
	{
		StreamPath = streamPath;
		Exists = true;
		Length = length;
		XorHash = xorHash;
		CoherencyToken = coherencyToken;
	}

	[AutoRandomConstructor]
	public StreamInfo(StreamPath streamPath)
	{
		StreamPath = streamPath;
		Exists = false;
	}
}
