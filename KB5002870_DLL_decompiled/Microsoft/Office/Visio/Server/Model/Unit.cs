using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct Unit : FormulaToken, IEquatable<FormulaToken>
{
	internal const byte ByteCount = 2;

	public static readonly Unit None = new Unit(UnitCode.None, 0);

	public static readonly Unit Num = new Unit(UnitCode.Num, 0);

	public static readonly Unit Date = new Unit(UnitCode.Date);

	public static readonly Unit Currency = new Unit(UnitCode.Cy);

	private UnitCode unitCode;

	private sbyte dimension;

	public UnitCode UnitCode
	{
		get
		{
			return unitCode;
		}
		set
		{
			unitCode = value;
		}
	}

	public sbyte Dimension
	{
		get
		{
			return dimension;
		}
		set
		{
			dimension = value;
		}
	}

	internal bool IsUnitType
	{
		get
		{
			if ((int)unitCode < 4 || (int)unitCode > 48)
			{
				return unitCode == UnitCode.Percent;
			}
			return true;
		}
	}

	internal bool IsDefaultUnit
	{
		get
		{
			if (unitCode != UnitCode.NumDFT && unitCode != UnitCode.PageDFT && unitCode != UnitCode.AngDFT)
			{
				return unitCode == UnitCode.DurDFT;
			}
			return true;
		}
	}

	TokenType FormulaToken.TokenType => TokenType.Unit;

	Unit FormulaToken.Unit => this;

	public Unit(UnitCode unitCode, sbyte dimension)
	{
		this.unitCode = unitCode;
		this.dimension = dimension;
	}

	public Unit(UnitCode unitCode)
	{
		this.unitCode = unitCode;
		dimension = 1;
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Unit)
		{
			return false;
		}
		Unit unit = (Unit)(object)other;
		if (unitCode == unit.unitCode)
		{
			return dimension == unit.dimension;
		}
		return false;
	}

	string FormulaToken.ToString(EntryContext context)
	{
		throw new NotImplementedException();
	}

	internal static Unit FromBuffer(BasicBuffer buffer, int offset)
	{
		UnitCode unitCode = (UnitCode)buffer.ReadByte(offset);
		sbyte b = buffer.ReadSByte(checked(offset + 1));
		return new Unit(unitCode, b);
	}

	internal void ToBuffer(BasicBuffer buffer, int offset)
	{
		buffer.WriteByte((byte)unitCode, offset);
		buffer.WriteSByte(dimension, checked(offset + 1));
	}
}
