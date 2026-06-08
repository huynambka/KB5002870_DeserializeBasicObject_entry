using System.IO;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects;

public class StreamObjectWriter
{
	private readonly CobaltBinaryWriter _binaryWriter;

	public CobaltBinaryWriter Writer => _binaryWriter;

	public StreamObjectWriter(Stream stream)
	{
		_binaryWriter = new CobaltBinaryWriter(stream);
	}

	public StreamObjectWriter(Bytes bytes)
	{
		_binaryWriter = new CobaltBinaryWriter(bytes);
	}

	public StreamObjectWriter(CobaltBinaryWriter binaryWriter)
	{
		_binaryWriter = binaryWriter;
	}

	public void Write(StreamObject streamObject)
	{
		WriteInternal(streamObject, isSingleton: false);
	}

	public void WriteSingle(StreamObject streamObject)
	{
		WriteInternal(streamObject, isSingleton: true);
	}

	public void WriteEnd(StreamObject streamObject)
	{
		WriteEnd(streamObject.TheTypeId);
	}

	public void WriteEnd(uint typeId)
	{
		checked
		{
			if (typeId <= StreamObjectHeaderTerminator8.FieldTypeId.MaxValue)
			{
				BitAccessor64 bitAccessor = new BitAccessor64
				{
					[StreamObjectHeaderBase.FieldIsTerminator] = 1uL,
					[StreamObjectHeaderTerminator.FieldIs16Bit] = 0uL,
					[StreamObjectHeaderTerminator8.FieldTypeId] = typeId
				};
				_binaryWriter.Write((byte)bitAccessor.Value);
			}
			else
			{
				BitAccessor64 bitAccessor2 = new BitAccessor64
				{
					[StreamObjectHeaderBase.FieldIsTerminator] = 1uL,
					[StreamObjectHeaderTerminator.FieldIs16Bit] = 1uL,
					[StreamObjectHeaderTerminator16.FieldTypeId] = typeId
				};
				_binaryWriter.Write((ushort)bitAccessor2.Value);
			}
		}
	}

	public void Flush()
	{
		_binaryWriter.Flush();
	}

	private void WriteInternal(StreamObject streamObject, bool isSingleton)
	{
		uint theTypeId = streamObject.TheTypeId;
		ulong num = streamObject.SizeItems();
		checked
		{
			if (theTypeId <= StreamObjectHeaderStandard16.FieldTypeId.MaxValue && num < StreamObjectHeaderStandard16.FieldLengthInBytes.MaxValue)
			{
				BitAccessor64 bitAccessor = new BitAccessor64
				{
					[StreamObjectHeaderBase.FieldIsTerminator] = 0uL,
					[StreamObjectHeaderStandard.FieldIs32Bit] = 0uL
				};
				if (isSingleton)
				{
					bitAccessor[StreamObjectHeaderStandard.FieldIsCompound] = 0uL;
				}
				else
				{
					bitAccessor[StreamObjectHeaderStandard.FieldIsCompound] = 1uL;
				}
				bitAccessor[StreamObjectHeaderStandard16.FieldTypeId] = theTypeId;
				bitAccessor[StreamObjectHeaderStandard16.FieldLengthInBytes] = (uint)num;
				_binaryWriter.Write((ushort)bitAccessor.Value);
			}
			else
			{
				BitAccessor64 bitAccessor2 = new BitAccessor64
				{
					[StreamObjectHeaderBase.FieldIsTerminator] = 0uL,
					[StreamObjectHeaderStandard.FieldIs32Bit] = 1uL
				};
				if (isSingleton)
				{
					bitAccessor2[StreamObjectHeaderStandard.FieldIsCompound] = 0uL;
				}
				else
				{
					bitAccessor2[StreamObjectHeaderStandard.FieldIsCompound] = 1uL;
				}
				bitAccessor2[StreamObjectHeaderStandard32.FieldTypeId] = theTypeId;
				if (num < StreamObjectHeaderStandard32.FieldLengthInBytes.MaxValue)
				{
					bitAccessor2[StreamObjectHeaderStandard32.FieldLengthInBytes] = (uint)num;
					_binaryWriter.Write((uint)bitAccessor2.Value);
				}
				else
				{
					bitAccessor2[StreamObjectHeaderStandard32.FieldLengthInBytes] = StreamObjectHeaderStandard32.FieldLengthInBytes.MaxValue;
					_binaryWriter.Write((uint)bitAccessor2.Value);
					UInt64BinarySerializer.WriteToBinary(_binaryWriter, num);
				}
			}
			streamObject.WriteItems(_binaryWriter);
		}
	}
}
