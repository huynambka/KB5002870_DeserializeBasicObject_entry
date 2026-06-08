using System;
using System.IO;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;

namespace Cobalt.StreamObjects;

public class StreamObjectParser
{
	internal enum ObjectParseType
	{
		Nil,
		Singleton,
		CompoundBegin,
		CompoundEnd
	}

	private struct Position
	{
		public uint TypeId;

		public ulong LengthInBytes;

		public ObjectParseType ParseType;

		public StreamObject StreamObject;

		public bool IsFirst;

		public bool Empty => TypeId == 0;

		public void SetEmpty()
		{
			TypeId = 0u;
			LengthInBytes = 0uL;
			ParseType = ObjectParseType.Nil;
			StreamObject = null;
			IsFirst = false;
		}
	}

	public const int StreamBufferSize = 4096;

	private readonly uint _typeIdExpected;

	private ObjectParseType _parseTypeOfRoot;

	private Position _currentPosition;

	private Position _positionForNext;

	private bool _fHaveReachedEnd;

	private bool _fHaveReturnedFirst;

	private bool _isChildParserActive;

	private bool _childParserHasBeenActiveNextMoveNextWillBeAtEnd;

	private readonly StreamObjectParser _parserParent;

	private readonly CobaltBinaryReader _reader;

	public uint TypeIdOfCurrent => _currentPosition.TypeId;

	public static CobaltBinaryReader CreaterReader(CobaltStream data)
	{
		return new CobaltBinaryReader(data);
	}

	public static CobaltBinaryReader CreaterReader(Atom data)
	{
		return new CobaltBinaryReader(new System.IO.BufferedStream(new StreamFromBytes(data), 4096));
	}

	public StreamObjectParser(CobaltBinaryReader reader, uint typeIdExpected, bool okIfNotAtomBased = false)
	{
		_reader = reader;
		_typeIdExpected = typeIdExpected;
	}

	public StreamObjectParser(CobaltStream stream, uint typeIdExpected)
		: this(CreaterReader(stream), typeIdExpected)
	{
	}

	public StreamObjectParser(Atom atom, uint typeIdExpected)
		: this(CreaterReader(atom), typeIdExpected)
	{
	}

	public StreamObjectParser(StreamObjectParser parserParent, uint typeIdExpected)
	{
		_reader = parserParent._reader;
		_typeIdExpected = typeIdExpected;
		_parserParent = parserParent;
		_parserParent._isChildParserActive = true;
		if (!_parserParent._positionForNext.Empty)
		{
			_positionForNext = _parserParent._positionForNext;
			_parserParent._positionForNext.SetEmpty();
		}
		else
		{
			_positionForNext = _parserParent._currentPosition;
			_parserParent._currentPosition.SetEmpty();
		}
		if (_positionForNext.IsFirst)
		{
			_parseTypeOfRoot = _parserParent._parseTypeOfRoot;
			if (_parseTypeOfRoot == ObjectParseType.CompoundBegin)
			{
				_parserParent._childParserHasBeenActiveNextMoveNextWillBeAtEnd = true;
			}
		}
		else
		{
			_parseTypeOfRoot = _positionForNext.ParseType;
		}
	}

	public bool MoveNext()
	{
		if (_fHaveReachedEnd)
		{
			return false;
		}
		if (!_positionForNext.Empty)
		{
			if (_typeIdExpected != 0 && _positionForNext.TypeId != _typeIdExpected)
			{
				throw new ErrorExceptionTag(19277320u, ErrorValue.FssHttpInvalidSerialization19, "Unexpected StreamObject");
			}
			if (_positionForNext.ParseType != ObjectParseType.Singleton && _positionForNext.ParseType != ObjectParseType.CompoundBegin)
			{
				throw new ErrorExceptionTag(19277321u, ErrorValue.FssHttpInvalidSerialization20, "StreamObject nesting error");
			}
			_currentPosition = _positionForNext;
			_positionForNext.SetEmpty();
			_currentPosition.ParseType = ObjectParseType.Singleton;
			_fHaveReturnedFirst = true;
			return true;
		}
		checked
		{
			_reader.SeekForward((long)_currentPosition.LengthInBytes);
			_currentPosition.LengthInBytes = 0uL;
			if (_currentPosition.ParseType == ObjectParseType.CompoundBegin)
			{
				int num = 1;
				while (num > 0)
				{
					ReadHeader(_reader, out var objectParseType, out var _, out var dataLengthInBytes);
					_reader.SeekForward((long)dataLengthInBytes);
					switch (objectParseType)
					{
					case ObjectParseType.CompoundBegin:
						num++;
						break;
					case ObjectParseType.CompoundEnd:
						if (num == 0)
						{
							throw new ErrorExceptionTag(19277322u, ErrorValue.FssHttpInvalidSerialization21, "StreamObject nesting error");
						}
						num--;
						break;
					}
				}
			}
			_currentPosition.SetEmpty();
			if (_childParserHasBeenActiveNextMoveNextWillBeAtEnd || (_fHaveReturnedFirst && _parseTypeOfRoot == ObjectParseType.Singleton))
			{
				_fHaveReachedEnd = true;
				OnReachedEnd();
			}
			else
			{
				ReadHeader(_reader, out var objectParseType2, out var streamObjectTypeId2, out var dataLengthInBytes2);
				bool flag = !_fHaveReturnedFirst;
				if (!_fHaveReturnedFirst)
				{
					if (_typeIdExpected != 0 && streamObjectTypeId2 != _typeIdExpected)
					{
						throw new ErrorExceptionTag(19277323u, ErrorValue.FssHttpInvalidSerialization22, "Unexpected StreamObject");
					}
					if (objectParseType2 != ObjectParseType.Singleton && objectParseType2 != ObjectParseType.CompoundBegin)
					{
						throw new ErrorExceptionTag(19277324u, ErrorValue.FssHttpInvalidSerialization23, "StreamObject nesting error");
					}
					_parseTypeOfRoot = objectParseType2;
					_fHaveReturnedFirst = true;
				}
				if (objectParseType2 == ObjectParseType.CompoundEnd)
				{
					if (_parseTypeOfRoot != ObjectParseType.CompoundBegin)
					{
						throw new ErrorExceptionTag(19277325u, ErrorValue.FssHttpInvalidSerialization24, "StreamObject nesting error");
					}
					_fHaveReachedEnd = true;
					OnReachedEnd();
				}
				else
				{
					if (flag)
					{
						_currentPosition.ParseType = ObjectParseType.Singleton;
						_currentPosition.IsFirst = true;
					}
					else
					{
						_currentPosition.ParseType = objectParseType2;
						_currentPosition.IsFirst = false;
					}
					_currentPosition.TypeId = streamObjectTypeId2;
					_currentPosition.LengthInBytes = dataLengthInBytes2;
					_fHaveReturnedFirst = true;
				}
			}
			return !_fHaveReachedEnd;
		}
	}

	public TStreamObject Current<TStreamObject>() where TStreamObject : StreamObject, new()
	{
		if (_currentPosition.StreamObject == null)
		{
			SetCurrentInternal(new TStreamObject());
		}
		return _currentPosition.StreamObject as TStreamObject;
	}

	public bool TryGetCurrent(out StreamObject streamObject)
	{
		if (_currentPosition.StreamObject == null)
		{
			if (!StreamObjectUtils.StreamObjectTypeIdToType(TypeIdOfCurrent, out var type))
			{
				streamObject = null;
				return false;
			}
			SetCurrentInternal((StreamObject)Activator.CreateInstance(type));
		}
		streamObject = _currentPosition.StreamObject;
		return true;
	}

	public TStreamObject SeekNext<TStreamObject>(uint typeId) where TStreamObject : StreamObject, new()
	{
		while (MoveNext())
		{
			if (TypeIdOfCurrent == typeId)
			{
				return Current<TStreamObject>();
			}
		}
		throw new ErrorExceptionTag(19277326u, ErrorValue.FssHttpInvalidSerialization25, "Unexpected stream object");
	}

	public void SeekNext(uint typeId)
	{
		while (MoveNext())
		{
			if (TypeIdOfCurrent == typeId)
			{
				return;
			}
		}
		throw new ErrorExceptionTag(19277327u, ErrorValue.FssHttpInvalidSerialization26, "Unexpected stream object");
	}

	public void MoveToEnd()
	{
		while (MoveNext())
		{
		}
	}

	private void SetCurrentInternal(StreamObject streamObject)
	{
		if (streamObject.TheTypeId != TypeIdOfCurrent)
		{
			throw new ErrorExceptionTag(19277328u, ErrorValue.FssHttpInvalidSerialization27, "Unexpected stream object");
		}
		long logicalPosition = _reader.LogicalPosition;
		checked
		{
			streamObject.ReadItems(_reader, logicalPosition + (long)_currentPosition.LengthInBytes);
			ulong num = (ulong)(_reader.LogicalPosition - logicalPosition);
			if (num > _currentPosition.LengthInBytes)
			{
				throw new ErrorExceptionTag(19277329u, ErrorValue.FssHttpInvalidSerialization28, "Stream object over-parse error");
			}
			_currentPosition.LengthInBytes -= num;
			_currentPosition.StreamObject = streamObject;
		}
	}

	internal static void ReadHeader(CobaltBinaryReader reader, out ObjectParseType objectParseType, out uint streamObjectTypeId, out ulong dataLengthInBytes)
	{
		BitVector64 bitsAddTo = reader.ReadBits(8);
		checked
		{
			if (bitsAddTo[StreamObjectHeaderBase.FieldIsTerminator] == 0)
			{
				BitField fieldIs32Bit = StreamObjectHeaderStandard.FieldIs32Bit;
				BitField fieldIsCompound = StreamObjectHeaderStandard.FieldIsCompound;
				BitField fieldTypeId;
				BitField fieldLengthInBytes;
				if (bitsAddTo[fieldIs32Bit] == 0)
				{
					bitsAddTo = reader.ReadMoreBits(bitsAddTo, 8);
					fieldTypeId = StreamObjectHeaderStandard16.FieldTypeId;
					fieldLengthInBytes = StreamObjectHeaderStandard16.FieldLengthInBytes;
				}
				else
				{
					bitsAddTo = reader.ReadMoreBits(bitsAddTo, 24);
					fieldTypeId = StreamObjectHeaderStandard32.FieldTypeId;
					fieldLengthInBytes = StreamObjectHeaderStandard32.FieldLengthInBytes;
				}
				if (bitsAddTo[fieldIsCompound] == 1)
				{
					objectParseType = ObjectParseType.CompoundBegin;
				}
				else
				{
					objectParseType = ObjectParseType.Singleton;
				}
				streamObjectTypeId = (uint)bitsAddTo[fieldTypeId];
				dataLengthInBytes = (uint)bitsAddTo[fieldLengthInBytes];
				if (dataLengthInBytes == fieldLengthInBytes.MaxValue)
				{
					dataLengthInBytes = UInt64BinarySerializer.ReadFromBinary(reader);
				}
			}
			else
			{
				BitField fieldIs16Bit = StreamObjectHeaderTerminator.FieldIs16Bit;
				BitField fieldTypeId2;
				if (bitsAddTo[fieldIs16Bit] == 0)
				{
					fieldTypeId2 = StreamObjectHeaderTerminator8.FieldTypeId;
				}
				else
				{
					bitsAddTo = reader.ReadMoreBits(bitsAddTo, 8);
					fieldTypeId2 = StreamObjectHeaderTerminator8.FieldTypeId;
				}
				objectParseType = ObjectParseType.CompoundEnd;
				streamObjectTypeId = (uint)bitsAddTo[fieldTypeId2];
				dataLengthInBytes = 0uL;
			}
		}
	}

	private void OnReachedEnd()
	{
		if (_parserParent != null)
		{
			_parserParent._isChildParserActive = false;
		}
	}
}
