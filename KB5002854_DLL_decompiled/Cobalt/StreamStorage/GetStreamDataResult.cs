using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class GetStreamDataResult : ICobaltSerializable, ICloneable
{
	public Atom Data { get; private set; }

	public Range Location { get; private set; }

	public ulong StreamLength { get; private set; }

	public Atom CoherencyToken { get; private set; }

	public GetStreamDataResult()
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
			num += Atom.GetBinarySerializedSize(Data);
			num += Range.GetBinarySerializedSize(Location);
			num += UInt64BinarySerializer.GetBinarySerializedSize(StreamLength);
			num += Atom.GetBinarySerializedSize(CoherencyToken);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Data);
			Range.WriteToBinary(binarySerializationWriter.BinaryWriter, Location);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamLength);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
			writer.WriteEndElement();
		}
	}

	public static GetStreamDataResult Deserialize(SerializationReader reader)
	{
		return new GetStreamDataResult(reader);
	}

	private GetStreamDataResult(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Data = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					Location = Range.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						StreamLength = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected GetStreamDataResult(GetStreamDataResult source)
	{
		Data = ((source.Data != null) ? ((Atom)source.Data.Clone()) : null);
		Location = source.Location;
		StreamLength = source.StreamLength;
		CoherencyToken = ((source.CoherencyToken != null) ? ((Atom)source.CoherencyToken.Clone()) : null);
	}

	public virtual object Clone()
	{
		return new GetStreamDataResult(this);
	}

	public GetStreamDataResult(Atom data, Range location, ulong streamLength, Atom coherencyToken)
	{
		Data = data;
		Location = location;
		StreamLength = streamLength;
		CoherencyToken = coherencyToken;
	}
}
