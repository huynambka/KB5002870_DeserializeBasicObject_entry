using System;
using System.IO;

namespace Cobalt.Base.IO;

public abstract class ByteData : IBinaryPrimitive, ICloneable
{
	public abstract long? Length { get; }

	public static ByteData Get(CobaltStream stream)
	{
		return new ByteDataFromCobaltStream(stream);
	}

	public static ByteData Get(Stream stream)
	{
		return new ByteDataFromStream(stream);
	}

	public static ByteData Get(Bytes bytes)
	{
		return new ByteDataFromBytes(bytes);
	}

	public static ByteData Get(Atom atom)
	{
		return new ByteDataFromAtom(atom);
	}

	public static implicit operator ByteData(CobaltStream stream)
	{
		return new ByteDataFromCobaltStream(stream);
	}

	public static implicit operator ByteData(Stream stream)
	{
		return new ByteDataFromStream(stream);
	}

	public static implicit operator ByteData(Bytes bytes)
	{
		return new ByteDataFromBytes(bytes);
	}

	public static implicit operator ByteData(Atom atom)
	{
		return new ByteDataFromAtom(atom);
	}

	public CobaltStream GetAsStream()
	{
		return OnGetAsStream();
	}

	public Bytes GetAsBytes()
	{
		return OnGetAsBytes();
	}

	public Atom GetAsAtom()
	{
		return OnGetAsAtom();
	}

	public static ByteData ReadFromBinary(CobaltBinaryReader reader)
	{
		return Get(Atom.ReadFromBinary(reader));
	}

	public static void WriteToBinary(CobaltBinaryWriter writer, ByteData value)
	{
		if (value is ByteDataFromAtom)
		{
			Atom.WriteToBinary(writer, value.GetAsAtom());
		}
		else
		{
			Atom.WriteToBinary(writer, value.GetAsBytes());
		}
	}

	public static ulong GetBinarySerializedSize(ByteData value)
	{
		return Atom.GetBinarySerializedSize(value.GetAsBytes());
	}

	public object Clone()
	{
		return Get(GetAsAtom());
	}

	protected abstract CobaltStream OnGetAsStream();

	protected abstract Bytes OnGetAsBytes();

	protected abstract Atom OnGetAsAtom();
}
