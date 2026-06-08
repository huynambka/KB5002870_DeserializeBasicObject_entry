using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Nurbs : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public static readonly Nurbs Null = new Nurbs();

	private readonly double knotLast;

	private readonly int degree;

	private uint xType;

	private uint yType;

	private double[] xControlPoints;

	private double[] yControlPoints;

	private readonly double[] knots;

	private readonly double[] weights;

	public double KnotLast => knotLast;

	public int Degree => degree;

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

	public double[] Knots => knots;

	public double[] Weights => weights;

	public TokenType TokenType => TokenType.Nurbs;

	public Unit Unit => Unit.None;

	public Nurbs(double knotLast, int degree, uint xType, uint yType, double[] xControlPoints, double[] yControlPoints, double[] knots, double[] weights)
	{
		this.knotLast = knotLast;
		this.degree = degree;
		this.xType = xType;
		this.yType = yType;
		this.xControlPoints = xControlPoints;
		this.yControlPoints = yControlPoints;
		this.knots = knots;
		this.weights = weights;
	}

	private Nurbs()
	{
		xControlPoints = new double[0];
		yControlPoints = new double[0];
		knots = new double[0];
		weights = new double[0];
	}

	public static FormulaToken FromString(string str, ConvertOptions options = ConvertOptions.All)
	{
		if (string.IsNullOrEmpty(str))
		{
			return Null;
		}
		if (ConvertHelper.HasFlags(options, ConvertOptions.EvaluateFormula))
		{
			FormulaToken formulaToken = FormulaBase.Evaluate(str, EntryContext.Empty);
			if (formulaToken.TokenType == TokenType.Nurbs)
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
			TokenType.Nurbs => (Nurbs)token, 
			TokenType.String => FromString(((TString)(object)token).Value, options), 
			TokenType.CellRef => FromToken(((CellRefToken)token).DerefToken(context), context), 
			_ => ErrorToken.Value, 
		};
	}

	internal static Nurbs FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return (Nurbs)buffer.ReadObject(position.RefOffset);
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
