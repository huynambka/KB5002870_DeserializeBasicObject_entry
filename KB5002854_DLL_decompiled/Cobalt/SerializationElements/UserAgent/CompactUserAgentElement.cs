using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.UserAgent;

public class CompactUserAgentElement : SerializationElementManual
{
	public ulong ClientId { get; set; }

	public ulong PlatformId { get; set; }

	public ulong MajorClientVersion { get; set; }

	public ulong ClientBuildVersion { get; set; }

	public static CompactUserAgentElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CompactUserAgentElement compactUserAgentElement = new CompactUserAgentElement();
		compactUserAgentElement.ReadFromReader(new BinarySerializationReader(reader));
		return compactUserAgentElement;
	}

	public static CompactUserAgentElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CompactUserAgentElement compactUserAgentElement = new CompactUserAgentElement();
		compactUserAgentElement.ReadFromReader(binarySerializationReader);
		return compactUserAgentElement;
	}

	public static CompactUserAgentElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CompactUserAgentElement compactUserAgentElement = new CompactUserAgentElement();
		compactUserAgentElement.ReadFromReader(binarySerializationReader);
		return compactUserAgentElement;
	}

	public static CompactUserAgentElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CompactUserAgentElement compactUserAgentElement = new CompactUserAgentElement();
		compactUserAgentElement.ReadFromReader(binarySerializationReader);
		return compactUserAgentElement;
	}

	public static CompactUserAgentElement Deserialize(SerializationReader reader)
	{
		CompactUserAgentElement compactUserAgentElement = new CompactUserAgentElement();
		compactUserAgentElement.ReadFromReader(reader);
		return compactUserAgentElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0)
		{
			return;
		}
		BitReader bitReader = new BitReader(reader);
		if (!bitReader.CanRead(10, positionEndOfItems))
		{
			return;
		}
		ClientId = bitReader.ReadBits(10);
		if (!bitReader.CanRead(6, positionEndOfItems))
		{
			return;
		}
		PlatformId = bitReader.ReadBits(6);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			MajorClientVersion = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				ClientBuildVersion = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		bitWriter.WriteBits(ClientId, 10);
		bitWriter.WriteBits(PlatformId, 6);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MajorClientVersion);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ClientBuildVersion);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(MajorClientVersion);
				num += 2;
				return num + UInt64BinarySerializer.GetBinarySerializedSize(ClientBuildVersion);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
