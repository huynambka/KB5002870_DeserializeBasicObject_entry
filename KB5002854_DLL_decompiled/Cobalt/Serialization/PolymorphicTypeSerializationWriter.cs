using System;
using Cobalt.Base.IO;

namespace Cobalt.Serialization;

public class PolymorphicTypeSerializationWriter
{
	public class OurWriter : SerializationWriter, IBinarySerializationWriter, ISerializationWriter
	{
		private IBinarySerializationWriter _writer;

		private int _elementNestingCount;

		public bool IsFinished => _writer == null;

		public CobaltBinaryWriter BinaryWriter => _writer.BinaryWriter;

		public OurWriter(IBinarySerializationWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException();
			}
			_writer = writer;
		}

		public void Finish()
		{
			_writer = null;
		}

		public override void WriteBeginElement(int elementId)
		{
			if (elementId <= 1 && _elementNestingCount == 0)
			{
				throw new ArgumentOutOfRangeException("elementId", "Child element ids for polymorphic types must be > 1");
			}
			_writer.WriteBeginElement(elementId);
			checked
			{
				_elementNestingCount++;
			}
		}

		public override void WriteEndElement()
		{
			_writer.WriteEndElement();
			checked
			{
				_elementNestingCount--;
			}
		}

		public override void Flush()
		{
			_writer.Flush();
		}

		public void WriteBeginItemGroup(int itemGroupId, ulong itemGroupLength)
		{
			_writer.WriteBeginItemGroup(itemGroupId, itemGroupLength);
		}
	}

	private IBinarySerializationWriter _baseWriter;

	private int _openElements;

	private OurWriter _currentOurWriter;

	public PolymorphicTypeSerializationWriter(IBinarySerializationWriter writer, int elementId, uint typeId)
	{
		_baseWriter = writer;
		writer.WriteBeginElement(elementId);
		ulong binarySerializedSize = UInt64BinarySerializer.GetBinarySerializedSize(typeId);
		writer.WriteBeginItemGroup(0, binarySerializedSize);
		UInt64BinarySerializer.WriteToBinary(writer.BinaryWriter, typeId);
	}

	public OurWriter GetWriter()
	{
		if (_currentOurWriter != null && !_currentOurWriter.IsFinished)
		{
			throw new InvalidOperationException("Previous writer was not finished. Call Finish()");
		}
		_baseWriter.WriteBeginElement(1);
		checked
		{
			_openElements++;
			_currentOurWriter = new OurWriter(_baseWriter);
			return _currentOurWriter;
		}
	}

	public void Finish()
	{
		if (_currentOurWriter != null && !_currentOurWriter.IsFinished)
		{
			throw new InvalidOperationException("Current writer is not finished. Call Finish()");
		}
		for (int i = 0; i < _openElements; i = checked(i + 1))
		{
			_baseWriter.WriteEndElement();
		}
		_baseWriter.WriteEndElement();
		_baseWriter = null;
	}
}
