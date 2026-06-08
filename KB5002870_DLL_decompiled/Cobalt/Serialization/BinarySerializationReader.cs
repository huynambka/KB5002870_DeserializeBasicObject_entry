using System;
using Cobalt.Base.IO;

namespace Cobalt.Serialization;

public class BinarySerializationReader : SerializationReader
{
	private enum State
	{
		ReadyToReadItems,
		ReadingItems,
		FinishedReadingItems,
		ReadingChildren,
		FinishedReadingChildren
	}

	private readonly CobaltBinaryReader _reader;

	private State _state;

	private int _idOfNext;

	private BinaryItemGroupReader _currentItemGroupReader;

	private BinarySerializationReader _currentChildReader;

	public override SerializationReader CurrentChildReader => _currentChildReader;

	public BinarySerializationReader(CobaltBinaryReader reader)
	{
		SerializationHeaderFooters.Read(reader, out var headerFooterType, out var id, out var _);
		if (headerFooterType != SerializationHeaderFooters.HeaderFooterType.ElementHeader)
		{
			throw new ErrorExceptionTag(23621727u, ErrorValue.InvalidSerialization);
		}
		_reader = reader;
		base.ElementId = id;
	}

	public BinarySerializationReader(Bytes data)
		: this(new CobaltBinaryReader(data))
	{
	}

	private BinarySerializationReader(CobaltBinaryReader reader, int elementId)
	{
		_reader = reader;
		base.ElementId = elementId;
	}

	public override string ToString()
	{
		return _state.ToString();
	}

	public override ItemGroupReader ReadNextItemGroup()
	{
		switch (_state)
		{
		case State.ReadyToReadItems:
			_state = State.ReadingItems;
			break;
		case State.FinishedReadingItems:
			return null;
		default:
			throw new InvalidOperationException();
		case State.ReadingItems:
			break;
		}
		if (_currentItemGroupReader != null)
		{
			_currentItemGroupReader.EnsureFinished();
			_currentItemGroupReader = null;
		}
		SerializationHeaderFooters.Read(_reader, out var headerFooterType, out var id, out var length);
		if (headerFooterType != SerializationHeaderFooters.HeaderFooterType.ItemGroupHeader)
		{
			_idOfNext = id;
			_state = State.FinishedReadingItems;
			return null;
		}
		long logicalPosition = _reader.LogicalPosition;
		long positionEndOfAttributeGroup = checked(logicalPosition + (long)length);
		_currentItemGroupReader = new BinaryItemGroupReader(_reader, positionEndOfAttributeGroup, id);
		return _currentItemGroupReader;
	}

	public override SerializationReader ReadNextChild()
	{
		switch (_state)
		{
		case State.FinishedReadingItems:
			_state = State.ReadingChildren;
			break;
		case State.FinishedReadingChildren:
			return null;
		default:
			throw new InvalidOperationException();
		case State.ReadingChildren:
			break;
		}
		if (_currentChildReader != null)
		{
			_currentChildReader.EnsureReadFinished();
			_currentChildReader = null;
		}
		if (_idOfNext == 0)
		{
			SerializationHeaderFooters.Read(_reader, out var headerFooterType, out var id, out var _);
			switch (headerFooterType)
			{
			case SerializationHeaderFooters.HeaderFooterType.ElementHeader:
				_idOfNext = id;
				break;
			case SerializationHeaderFooters.HeaderFooterType.ElementFooter:
				_idOfNext = -1;
				break;
			default:
				throw new ErrorExceptionTag(23621728u, ErrorValue.InvalidSerialization);
			}
		}
		if (_idOfNext < 0)
		{
			_state = State.FinishedReadingChildren;
			return null;
		}
		if (_idOfNext == 0)
		{
			throw new ErrorExceptionTag(23621729u, ErrorValue.InvalidSerialization);
		}
		_currentChildReader = new BinarySerializationReader(_reader, _idOfNext);
		_idOfNext = 0;
		return _currentChildReader;
	}

	public override void EnsureReadFinished()
	{
		switch (_state)
		{
		case State.ReadyToReadItems:
			SkipElementData(_reader);
			break;
		case State.ReadingItems:
			if (_currentItemGroupReader != null)
			{
				_currentItemGroupReader.EnsureFinished();
				_currentItemGroupReader = null;
			}
			SkipElementData(_reader);
			break;
		case State.FinishedReadingItems:
		case State.ReadingChildren:
			while (ReadNextChild() != null)
			{
			}
			break;
		default:
			throw new MissingCodeException();
		case State.FinishedReadingChildren:
			break;
		}
		_state = State.FinishedReadingChildren;
	}

	internal static void SkipElementData(CobaltBinaryReader reader)
	{
		int num = 0;
		bool flag = false;
		checked
		{
			while (!flag)
			{
				SerializationHeaderFooters.Read(reader, out var headerFooterType, out var _, out var length);
				switch (headerFooterType)
				{
				case SerializationHeaderFooters.HeaderFooterType.ElementHeader:
					num++;
					break;
				case SerializationHeaderFooters.HeaderFooterType.ElementFooter:
					if (num == 0)
					{
						flag = true;
					}
					else
					{
						num--;
					}
					break;
				case SerializationHeaderFooters.HeaderFooterType.ItemGroupHeader:
					reader.SeekForward((long)length);
					break;
				default:
					throw new MissingCodeException();
				}
			}
		}
	}
}
