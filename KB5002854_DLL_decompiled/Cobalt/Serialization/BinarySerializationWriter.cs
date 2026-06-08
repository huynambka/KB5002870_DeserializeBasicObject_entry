using System;
using System.IO;
using Cobalt.Base.IO;

namespace Cobalt.Serialization;

public class BinarySerializationWriter : SerializationWriter, IBinarySerializationWriter, ISerializationWriter
{
	private readonly CobaltBinaryWriter _writer;

	public CobaltBinaryWriter BinaryWriter => _writer;

	public BinarySerializationWriter(Bytes bytes)
	{
		_writer = new CobaltBinaryWriter(bytes);
	}

	public BinarySerializationWriter(Stream stream)
	{
		_writer = new CobaltBinaryWriter(stream);
	}

	public BinarySerializationWriter(CobaltBinaryWriter writer)
	{
		_writer = writer;
	}

	public BinarySerializationWriter(Stream stream, uint signature)
	{
		_writer = new CobaltBinaryWriter(stream);
		_writer.Write(signature);
	}

	public BinarySerializationWriter(BinaryHeader binaryHeader = null)
	{
		_writer = new CobaltBinaryWriter(new AtomBuilder());
		binaryHeader?.Write(_writer);
	}

	public override void WriteBeginElement(int elementId)
	{
		if (elementId <= 0)
		{
			throw new ArgumentOutOfRangeException("elementId", "Element id must be >0");
		}
		SerializationHeaderFooters.WriteElementHeader(_writer, elementId);
	}

	public override void WriteEndElement()
	{
		SerializationHeaderFooters.WriteElementFooter(_writer);
	}

	public override void Flush()
	{
		_writer.Flush();
	}

	public void WriteBeginItemGroup(int itemGroupId, ulong itemGroupLength)
	{
		SerializationHeaderFooters.WriteItemGroupId(_writer, itemGroupId, itemGroupLength);
	}

	public Atom FinishAndGetAtom()
	{
		Flush();
		if (!(_writer.BaseStream is AtomBuilder atomBuilder))
		{
			throw new InvalidOperationException("SerializationWriter is not initialized for memory writing");
		}
		return atomBuilder.FinishBuild();
	}
}
