using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Polyline : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public static readonly Polyline Null = new Polyline();

	private uint xType;

	private uint yType;

	private double[] xControlPoints;

	private double[] yControlPoints;

	public uint XType
	{
		get
		{
			return xType;
		}
		set
		{
			xType = value;
		}
	}

	public uint YType
	{
		get
		{
			return yType;
		}
		set
		{
			yType = value;
		}
	}

	public double[] XControlPoints => xControlPoints;

	public double[] YControlPoints => yControlPoints;

	public TokenType TokenType => TokenType.Polyline;

	public Unit Unit => Unit.None;

	public Polyline(uint xType, uint yType, double[] xControlPoints, double[] yControlPoints)
	{
		this.xType = xType;
		this.yType = yType;
		this.xControlPoints = xControlPoints;
		this.yControlPoints = yControlPoints;
	}

	private Polyline()
	{
	}

	public static FormulaToken FromString(string str, ConvertOptions options = ConvertOptions.All)
	{
		if (ConvertHelper.HasFlags(options, ConvertOptions.EvaluateFormula))
		{
			FormulaToken formulaToken = FormulaBase.Evaluate(str, EntryContext.Empty);
			if (formulaToken.TokenType == TokenType.Polyline)
			{
				return formulaToken;
			}
		}
		return ErrorToken.Value;
	}

	public static FormulaToken FromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		return token.TokenType switch
		{
			TokenType.Polyline => (Polyline)token, 
			TokenType.String => FromString(((TString)(object)token).Value, options), 
			TokenType.CellRef => FromToken(((CellRefToken)token).DerefToken(context), context), 
			_ => ErrorToken.Value, 
		};
	}

	internal static Polyline FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return (Polyline)buffer.ReadObject(position.RefOffset);
	}

	public object GetTokenValue(EntryContext context)
	{
		return this;
	}

	public string ToString(EntryContext context)
	{
		throw new NotImplementedException();
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		return this == other;
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		return FromToken(valueToken, context, options);
	}

	int ISerializableToken.GetByteCount()
	{
		return 0;
	}

	int ISerializableToken.GetRefCount()
	{
		return 1;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteObject(this, position.RefOffset);
	}
}
