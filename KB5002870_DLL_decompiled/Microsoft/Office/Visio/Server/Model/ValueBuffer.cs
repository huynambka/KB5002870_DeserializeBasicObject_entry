using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct ValueBuffer
{
	internal const byte ReservedByteCount = 6;

	private const byte EntryFlagsMask = 15;

	private const byte ErrorCodeMask = 240;

	private const byte ErrorCodeShift = 4;

	private BasicBuffer buffer;

	public bool IsEmpty => buffer.IsEmpty;

	public int ByteCount => buffer.ByteCount;

	public int RefCount => buffer.RefCount;

	public EntryFlags GetEntryFlags(MetaProperty property, int index)
	{
		if (!buffer.IsEmpty)
		{
			BufferPosition bufferPosition = property.GetBufferPosition(index);
			if (bufferPosition.ByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferPosition.ByteOffset);
				return GetEntryFlags(data);
			}
		}
		return EntryFlags.Empty;
	}

	public FormulaToken GetToken(MetaProperty property, int index)
	{
		if (!buffer.IsEmpty)
		{
			BufferPosition bufferPosition = property.GetBufferPosition(index);
			if (bufferPosition.ByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferPosition.ByteOffset);
				ErrorCode errorCodeBits = GetErrorCodeBits(data);
				if (errorCodeBits == ErrorCode.NoError)
				{
					EntryFlags entryFlags = GetEntryFlags(data);
					return GetValueToken(entryFlags, property.TokenType, bufferPosition);
				}
				return ErrorToken.FromErrorCode(errorCodeBits);
			}
		}
		return EmptyValue.Instance;
	}

	public void SetToken(MetaProperty property, int index, FormulaToken token)
	{
		if (token != null)
		{
			switch (token.TokenType)
			{
			case TokenType.Empty:
				SetEmpty(property, index);
				return;
			case TokenType.Themed:
				SetThemed(property, index);
				return;
			case TokenType.Deleted:
				SetDeleted(property, index);
				return;
			case TokenType.Error:
				SetErrorCode(property, index, ((ErrorToken)(object)token).ErrorCode);
				return;
			}
			ValueToken valueToken = (ValueToken)token;
			if (property.DefaultToken.TokenType == TokenType.Variant && GetValueToken(property, index) is ILValueToken iLValueToken)
			{
				token = iLValueToken.CoerceValueToken(valueToken, EntryContext.Current);
				if (!token.IsError())
				{
					valueToken = (ValueToken)token;
				}
			}
			token = property.CoerceValueToken(valueToken, EntryContext.Current);
			if (!token.IsError())
			{
				SerializeToken(property, index, (ISerializableToken)token);
			}
			else
			{
				SetErrorCode(property, index, ((ErrorToken)(object)token).ErrorCode);
			}
		}
		else
		{
			SerializeToken(property, index, property.DefaultToken);
		}
	}

	public ValueToken GetValueToken(MetaProperty property, int index)
	{
		if (!buffer.IsEmpty)
		{
			BufferPosition bufferPosition = property.GetBufferPosition(index);
			if (bufferPosition.ByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferPosition.ByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				return GetValueToken(entryFlags, property.TokenType, bufferPosition);
			}
		}
		return EmptyValue.Instance;
	}

	public EntryFlags TryGetValue(MetaProperty property, int index, out bool value)
	{
		if (property.TokenType != TokenType.Boolean)
		{
			throw new ArgumentException(null, "property");
		}
		if (!buffer.IsEmpty)
		{
			int bufferByteOffset = property.GetBufferByteOffset(index);
			if (bufferByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				if (entryFlags == EntryFlags.Value)
				{
					bufferByteOffset = checked(bufferByteOffset + 1);
					value = buffer.ReadBoolean(bufferByteOffset);
				}
				else
				{
					value = false;
				}
				return entryFlags;
			}
		}
		value = false;
		return EntryFlags.Empty;
	}

	public EntryFlags TryGetValue(MetaProperty property, int index, out byte value)
	{
		if (property.TokenType != TokenType.Byte)
		{
			throw new ArgumentException(null, "property");
		}
		if (!buffer.IsEmpty)
		{
			int bufferByteOffset = property.GetBufferByteOffset(index);
			if (bufferByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				if (entryFlags == EntryFlags.Value)
				{
					bufferByteOffset = checked(bufferByteOffset + 1);
					value = buffer.ReadByte(bufferByteOffset);
				}
				else
				{
					value = 0;
				}
				return entryFlags;
			}
		}
		value = 0;
		return EntryFlags.Empty;
	}

	public EntryFlags TryGetValue(MetaProperty property, int index, out short value)
	{
		if (property.TokenType != TokenType.Int16)
		{
			throw new ArgumentException(null, "property");
		}
		if (!buffer.IsEmpty)
		{
			int bufferByteOffset = property.GetBufferByteOffset(index);
			if (bufferByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				if (entryFlags == EntryFlags.Value)
				{
					bufferByteOffset = checked(bufferByteOffset + 1);
					value = buffer.ReadInt16(bufferByteOffset);
				}
				else
				{
					value = 0;
				}
				return entryFlags;
			}
		}
		value = 0;
		return EntryFlags.Empty;
	}

	public EntryFlags TryGetValue(MetaProperty property, int index, out ushort value)
	{
		if (property.TokenType != TokenType.UInt16)
		{
			throw new ArgumentException(null, "property");
		}
		if (!buffer.IsEmpty)
		{
			int bufferByteOffset = property.GetBufferByteOffset(index);
			if (bufferByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				if (entryFlags == EntryFlags.Value)
				{
					bufferByteOffset = checked(bufferByteOffset + 1);
					value = buffer.ReadUInt16(bufferByteOffset);
				}
				else
				{
					value = 0;
				}
				return entryFlags;
			}
		}
		value = 0;
		return EntryFlags.Empty;
	}

	public EntryFlags TryGetValue(MetaProperty property, int index, out int value)
	{
		if (property.TokenType != TokenType.Int32)
		{
			throw new ArgumentException(null, "property");
		}
		if (!buffer.IsEmpty)
		{
			int bufferByteOffset = property.GetBufferByteOffset(index);
			if (bufferByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				if (entryFlags == EntryFlags.Value)
				{
					bufferByteOffset = checked(bufferByteOffset + 1);
					value = buffer.ReadInt32(bufferByteOffset);
				}
				else
				{
					value = 0;
				}
				return entryFlags;
			}
		}
		value = 0;
		return EntryFlags.Empty;
	}

	public EntryFlags TryGetValue(MetaProperty property, int index, out uint value)
	{
		if (property.TokenType != TokenType.UInt32)
		{
			throw new ArgumentException(null, "property");
		}
		if (!buffer.IsEmpty)
		{
			int bufferByteOffset = property.GetBufferByteOffset(index);
			if (bufferByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				if (entryFlags == EntryFlags.Value)
				{
					bufferByteOffset = checked(bufferByteOffset + 1);
					value = buffer.ReadUInt32(bufferByteOffset);
				}
				else
				{
					value = 0u;
				}
				return entryFlags;
			}
		}
		value = 0u;
		return EntryFlags.Empty;
	}

	public EntryFlags TryGetValue(MetaProperty property, int index, out double value)
	{
		if (!TokenHelper.IsStoredAsDouble(property.TokenType))
		{
			throw new ArgumentException(null, "property");
		}
		if (!buffer.IsEmpty)
		{
			int bufferByteOffset = property.GetBufferByteOffset(index);
			if (bufferByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				if (entryFlags == EntryFlags.Value)
				{
					bufferByteOffset = checked(bufferByteOffset + 1);
					value = buffer.ReadDouble(bufferByteOffset);
				}
				else
				{
					value = 0.0;
				}
				return entryFlags;
			}
		}
		value = 0.0;
		return EntryFlags.Empty;
	}

	public EntryFlags TryGetValue(MetaProperty property, int index, out Color value)
	{
		if (property.TokenType != TokenType.Color)
		{
			throw new ArgumentException(null, "property");
		}
		if (!buffer.IsEmpty)
		{
			int bufferByteOffset = property.GetBufferByteOffset(index);
			if (bufferByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				if (entryFlags == EntryFlags.Value)
				{
					bufferByteOffset = checked(bufferByteOffset + 1);
					value = Color.FromArgb(buffer.ReadInt32(bufferByteOffset));
				}
				else
				{
					value = Color.Empty;
				}
				return entryFlags;
			}
		}
		value = Color.Empty;
		return EntryFlags.Empty;
	}

	public object GetValue(MetaProperty property, int index)
	{
		return GetValueToken(property, index)?.GetTokenValue(EntryContext.Current);
	}

	public void SetValue(MetaProperty property, int index, object value)
	{
		FormulaToken formulaToken = value as ValueToken;
		if (formulaToken == null)
		{
			formulaToken = TokenFactory.TokenFromValue(value);
		}
		SetToken(property, index, formulaToken);
	}

	public ErrorCode GetErrorCode(MetaProperty property, int index)
	{
		if (!buffer.IsEmpty)
		{
			BufferPosition bufferPosition = property.GetBufferPosition(index);
			if (bufferPosition.ByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferPosition.ByteOffset);
				return GetErrorCodeBits(data);
			}
		}
		return ErrorCode.NoError;
	}

	public void SetErrorCode(MetaProperty property, int index, ErrorCode errorCode)
	{
		SetTokenToDefaultIfEmpty(property, index);
		if (!buffer.IsEmpty)
		{
			BufferPosition bufferPosition = property.GetBufferPosition(index);
			if (bufferPosition.ByteOffset < buffer.ByteCount)
			{
				byte data = buffer.ReadByte(bufferPosition.ByteOffset);
				EntryFlags entryFlags = GetEntryFlags(data);
				if (!Entry.IsMissing(entryFlags))
				{
					data = SetErrorCodeBits(data, errorCode);
					buffer.WriteByte(data, bufferPosition.ByteOffset);
					return;
				}
			}
		}
		throw new InvalidOperationException();
	}

	public void EnsureCapacity(int byteCount, int refCount)
	{
		buffer.EnsureByteCount(byteCount, dynamicCapacity: false);
		if (refCount > 0)
		{
			buffer.EnsureRefCount(refCount);
		}
	}

	public void TrimExcess()
	{
		if (!buffer.IsEmpty)
		{
			buffer.TrimBytes(buffer.ByteCount);
			buffer.TrimRefs(buffer.RefCount);
		}
	}

	public ValueBuffer Clone()
	{
		Func<object, object> cloneFunction = (object valueObject) => (valueObject is ValueNode valueNode) ? valueNode.Clone() : valueObject;
		return new ValueBuffer
		{
			buffer = buffer.Clone(cloneFunction)
		};
	}

	internal void Merge(ValueBuffer other, MetaProperty property, BufferPosition position)
	{
		byte data = buffer.ReadByte(position.ByteOffset);
		if (GetEntryFlags(data) != EntryFlags.Empty)
		{
			return;
		}
		buffer.WriteBytes(other.buffer, position.ByteOffset, property.ByteCount);
		if (property.IsComposite)
		{
			if (position.RefOffset < other.buffer.RefCount)
			{
				ValueNode valueNode = (ValueNode)other.buffer.ReadObject(position.RefOffset);
				if (valueNode != null)
				{
					MetaType metaType = valueNode.GetMetaType();
					valueNode = metaType.CreateNode(property, valueNode.NodeName);
					buffer.WriteObject(valueNode, position.RefOffset);
				}
			}
		}
		else if (position.RefOffset < other.buffer.RefCount)
		{
			buffer.WriteObjects(other.buffer, position.RefOffset, property.RefCount);
		}
	}

	internal static bool Equals(ValueBuffer vbuffer1, ValueBuffer vbuffer2)
	{
		if (vbuffer1.IsEmpty)
		{
			return vbuffer2.IsEmpty;
		}
		if (vbuffer2.IsEmpty)
		{
			return false;
		}
		return BasicBuffer.Equals(vbuffer1.buffer, vbuffer2.buffer);
	}

	internal static bool Equals(ValueBuffer vbuffer1, ValueBuffer vbuffer2, MetaProperty property)
	{
		if (vbuffer1.IsEmpty)
		{
			return vbuffer2.IsEmpty;
		}
		if (vbuffer2.IsEmpty)
		{
			return false;
		}
		return BasicBuffer.Equals(vbuffer1.buffer, vbuffer2.buffer, new BufferPosition(property.ByteOffset, property.RefOffset));
	}

	private static EntryFlags GetEntryFlags(byte data)
	{
		return (EntryFlags)checked((byte)(data & 0xF));
	}

	private static byte SetEntryFlags(byte data, EntryFlags entryFlags)
	{
		checked
		{
			return (byte)((data & -16) | unchecked((int)entryFlags));
		}
	}

	private static ErrorCode GetErrorCodeBits(byte data)
	{
		return (ErrorCode)checked((byte)((data & 0xF0) >> 4));
	}

	private static byte SetErrorCodeBits(byte data, ErrorCode errorCode)
	{
		checked
		{
			return (byte)((data & -241) | unchecked((int)((uint)errorCode << 4)));
		}
	}

	private ValueToken GetValueToken(EntryFlags entryFlags, TokenType tokenType, BufferPosition position)
	{
		checked
		{
			switch (entryFlags)
			{
			case EntryFlags.Empty:
				return EmptyValue.Instance;
			case EntryFlags.Deleted:
				return DeletedValue.Instance;
			case EntryFlags.Themed:
				return ThemedValue.Instance;
			case EntryFlags.Value:
				position.ByteOffset++;
				return TokenFactory.TokenFromValueBuffer(tokenType, buffer, position);
			default:
				throw new ArgumentException(null, "entryFlags");
			}
		}
	}

	private void SetEmpty(MetaProperty property, int index)
	{
		BufferPosition bufferPosition = property.GetBufferPosition(index);
		if (bufferPosition.ByteOffset < buffer.ByteCount)
		{
			byte data = buffer.ReadByte(bufferPosition.ByteOffset);
			data = SetEntryFlags(data, EntryFlags.Empty);
			buffer.WriteByte(data, bufferPosition.ByteOffset);
			buffer.ReleaseRefs(bufferPosition.RefOffset, property.RefCount);
		}
	}

	private void SetDeleted(MetaProperty property, int index)
	{
		if (property.IsComposite)
		{
			BufferPosition bufferPosition = property.GetBufferPosition(index);
			buffer.EnsureByteCount(checked(bufferPosition.ByteOffset + property.ByteCount));
			byte data = buffer.ReadByte(bufferPosition.ByteOffset);
			data = SetEntryFlags(data, EntryFlags.Deleted);
			buffer.WriteByte(data, bufferPosition.ByteOffset);
			buffer.ReleaseRefs(bufferPosition.RefOffset, property.RefCount);
			return;
		}
		throw new InvalidOperationException();
	}

	private void SetThemed(MetaProperty property, int index)
	{
		if (property.IsSimple)
		{
			BufferPosition bufferPosition = property.GetBufferPosition(index);
			buffer.EnsureByteCount(checked(bufferPosition.ByteOffset + property.ByteCount));
			byte data = buffer.ReadByte(bufferPosition.ByteOffset);
			data = SetEntryFlags(data, EntryFlags.Themed);
			buffer.WriteByte(data, bufferPosition.ByteOffset);
			buffer.ReleaseRefs(bufferPosition.RefOffset, property.RefCount);
			return;
		}
		throw new InvalidOperationException();
	}

	private void SerializeToken(MetaProperty property, int index, ISerializableToken serializableToken)
	{
		BufferPosition bufferPosition = property.GetBufferPosition(index);
		checked
		{
			buffer.EnsureByteCount(bufferPosition.ByteOffset + property.ByteCount);
			byte data = buffer.ReadByte(bufferPosition.ByteOffset);
			data = SetEntryFlags(data, EntryFlags.Value);
			buffer.WriteByte(data, bufferPosition.ByteOffset);
			if (property.RefCount > 0)
			{
				buffer.EnsureRefCount(bufferPosition.RefOffset + property.RefCount);
			}
			bufferPosition.ByteOffset++;
			serializableToken.ToBuffer(buffer, bufferPosition);
		}
	}

	private void SetTokenToDefaultIfEmpty(MetaProperty property, int index)
	{
		if (buffer.IsEmpty)
		{
			SerializeToken(property, index, property.DefaultToken);
			return;
		}
		BufferPosition bufferPosition = property.GetBufferPosition(index);
		if (bufferPosition.ByteOffset >= buffer.ByteCount)
		{
			SerializeToken(property, index, property.DefaultToken);
			return;
		}
		byte data = buffer.ReadByte(bufferPosition.ByteOffset);
		if (GetEntryFlags(data) == EntryFlags.Empty)
		{
			SerializeToken(property, index, property.DefaultToken);
		}
	}
}
