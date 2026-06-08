using System;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal class FunctionToken : ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	private const byte ByteCount = 7;

	private const byte RefCount = 0;

	private readonly ushort functionID;

	private readonly bool adjustDivisionUnits;

	private uint paramCount;

	public virtual TokenType TokenType => TokenType.Function;

	public Unit Unit => Unit.None;

	internal int FunctionID => functionID;

	internal uint ParameterCount
	{
		get
		{
			return paramCount;
		}
		set
		{
			paramCount = value;
		}
	}

	internal bool AdjustDivisionUnits => adjustDivisionUnits;

	internal FunctionToken(int functionID, uint paramCount, bool adjustDivisionUnits = false)
	{
		this.functionID = checked((ushort)functionID);
		this.paramCount = paramCount;
		this.adjustDivisionUnits = adjustDivisionUnits;
	}

	public static FunctionToken FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		ushort num = buffer.ReadUInt16(position.ByteOffset);
		checked
		{
			position.ByteOffset += 2;
			uint num2 = buffer.ReadUInt32(position.ByteOffset);
			position.ByteOffset += 4;
			bool flag = buffer.ReadBoolean(position.ByteOffset);
			return new FunctionToken(num, num2, flag);
		}
	}

	public string ToString(EntryContext context)
	{
		return functionID.ToString(CultureInfo.InvariantCulture);
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		return this == other;
	}

	int ISerializableToken.GetByteCount()
	{
		return 7;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteUInt16(functionID, position.ByteOffset);
		checked
		{
			position.ByteOffset += 2;
			buffer.WriteUInt32(paramCount, position.ByteOffset);
			position.ByteOffset += 2;
			buffer.WriteBoolean(adjustDivisionUnits, position.ByteOffset);
		}
	}
}
