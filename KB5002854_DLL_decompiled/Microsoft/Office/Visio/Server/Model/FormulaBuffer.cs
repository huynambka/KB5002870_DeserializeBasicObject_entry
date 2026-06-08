using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal struct FormulaBuffer
{
	private const byte ReservedByteCount = 8;

	private const byte FormulaTypeOffset = 6;

	private BasicBuffer buffer;

	public bool IsEmpty => buffer.IsEmpty;

	public int ByteCount => buffer.ByteCount;

	public int RefCount => buffer.RefCount;

	internal BasicBuffer BasicBuffer => buffer;

	public FormulaType FormulaType
	{
		get
		{
			return (FormulaType)buffer.ReadInt16(6);
		}
		set
		{
			buffer.EnsureByteCount(8);
			buffer.WriteInt16((short)value, 6);
		}
	}

	public static BufferPosition FirstTokenPosition => new BufferPosition(8, 0);

	public void AppendToken(ISerializableToken token, bool dynamicCapacity = true)
	{
		BufferPosition position = (buffer.IsEmpty ? FirstTokenPosition : new BufferPosition(buffer.ByteCount, buffer.RefCount));
		checked
		{
			buffer.EnsureByteCount(position.ByteOffset + 1 + token.GetByteCount(), dynamicCapacity);
			int refCount = token.GetRefCount();
			if (refCount > 0)
			{
				buffer.EnsureRefCount(position.RefOffset + refCount);
			}
			buffer.WriteByte(unchecked((byte)token.TokenType), position.ByteOffset);
			position.ByteOffset++;
			token.ToBuffer(buffer, position);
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

	public void Clear()
	{
		buffer.Clear();
	}

	public ISerializableToken GetToken(BufferPosition position)
	{
		TokenType tokenType = (TokenType)buffer.ReadByte(position.ByteOffset);
		checked
		{
			position.ByteOffset++;
			return TokenFactory.TokenFromFormulaBuffer(tokenType, buffer, position);
		}
	}

	public ISerializableToken GetTokenMoveNext(ref BufferPosition position)
	{
		TokenType tokenType = (TokenType)buffer.ReadByte(position.ByteOffset);
		checked
		{
			position.ByteOffset++;
			ISerializableToken serializableToken = TokenFactory.TokenFromFormulaBuffer(tokenType, buffer, position);
			position.ByteOffset += serializableToken.GetByteCount();
			position.RefOffset += serializableToken.GetRefCount();
			return serializableToken;
		}
	}

	public IEnumerator<FormulaToken> GetTokens()
	{
		if (!buffer.IsEmpty)
		{
			int byteCount = buffer.ByteCount;
			BufferPosition position = FirstTokenPosition;
			while (position.ByteOffset < byteCount)
			{
				yield return GetTokenMoveNext(ref position);
			}
		}
	}

	public void ReplaceTokensLeft(BufferPosition position, ISerializableToken token)
	{
		checked
		{
			int num = 1 + token.GetByteCount();
			int refCount = token.GetRefCount();
			int num2 = position.ByteOffset - 8;
			int delta = num - num2;
			buffer.AdjustBytes(8, num2, delta);
			num2 = position.RefOffset;
			delta = refCount - num2;
			buffer.AdjustRefs(0, num2, delta);
			position = FirstTokenPosition;
			buffer.WriteByte(unchecked((byte)token.TokenType), position.ByteOffset);
			position.ByteOffset++;
			token.ToBuffer(buffer, position);
		}
	}
}
