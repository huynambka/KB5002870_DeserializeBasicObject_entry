using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class SetStreamData : ICobaltSerializable, ICloneable
{
	public StreamPath StreamPath { get; private set; }

	public ByteData Data { get; private set; }

	public bool IsDiffGram { get; private set; }

	public Atom CoherencyToken { get; private set; }

	public FileHash ExpectedFinalDataHash { get; private set; }

	public StreamAccessHints StreamAccessHints { get; private set; }

	public SetStreamData()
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
			b = (byte)(b | (IsDiffGram ? 1 : 0));
			ulong num = 0uL;
			num += Path.GetBinarySerializedSize(StreamPath);
			num += ByteData.GetBinarySerializedSize(Data);
			num += Atom.GetBinarySerializedSize(CoherencyToken);
			num++;
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
			ByteData.WriteToBinary(binarySerializationWriter.BinaryWriter, Data);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
			binarySerializationWriter.BinaryWriter.Write(b);
			if (ExpectedFinalDataHash != null)
			{
				ExpectedFinalDataHash.Serialize(writer, 2);
			}
			if (StreamAccessHints != null)
			{
				StreamAccessHints.Serialize(writer, 3, 0);
			}
			writer.WriteEndElement();
		}
	}

	public static SetStreamData Deserialize(SerializationReader reader)
	{
		return new SetStreamData(reader);
	}

	private SetStreamData(SerializationReader reader)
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
					Data = ByteData.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							byte b = binaryItemGroupReader.BinaryReader.ReadByte();
							IsDiffGram = (b & 1) > 0;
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
			case 2:
				ExpectedFinalDataHash = FileHash.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 3:
				StreamAccessHints = StreamAccessHints.Deserialize((BinarySerializationReader)serializationReader);
				break;
			}
		}
	}

	protected SetStreamData(SetStreamData source)
	{
		StreamPath = ((source.StreamPath != null) ? ((StreamPath)source.StreamPath.Clone()) : null);
		Data = ((source.Data != null) ? ((ByteData)source.Data.Clone()) : null);
		IsDiffGram = source.IsDiffGram;
		CoherencyToken = ((source.CoherencyToken != null) ? ((Atom)source.CoherencyToken.Clone()) : null);
		ExpectedFinalDataHash = ((source.ExpectedFinalDataHash != null) ? ((FileHash)source.ExpectedFinalDataHash.Clone()) : null);
		StreamAccessHints = ((source.StreamAccessHints != null) ? ((StreamAccessHints)source.StreamAccessHints.Clone()) : null);
	}

	public virtual object Clone()
	{
		return new SetStreamData(this);
	}

	public SetStreamData(StreamPath streamPath, ByteData data, bool isDiffGram, Atom coherencyToken, FileHash expectedFinalDataHash = null, StreamAccessHints streamAccessHints = null)
	{
		if (streamPath == null)
		{
			throw new ArgumentNullException("streamPath");
		}
		if (data == null)
		{
			throw new ArgumentNullException("data");
		}
		StreamPath = streamPath;
		Data = data;
		IsDiffGram = isDiffGram;
		CoherencyToken = coherencyToken;
		ExpectedFinalDataHash = expectedFinalDataHash;
		StreamAccessHints = streamAccessHints ?? StreamAccessHints.Default;
	}
}
