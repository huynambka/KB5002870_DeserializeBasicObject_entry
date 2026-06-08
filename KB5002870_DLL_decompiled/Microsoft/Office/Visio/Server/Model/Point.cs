using System;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Point : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public static readonly Point Null = new Point();

	private readonly double x;

	private readonly double y;

	private readonly Unit xunit;

	private readonly Unit yunit;

	private readonly TreeRef xObject;

	private readonly TreeRef yObject;

	public double X => x;

	public double Y => y;

	public Unit XUnit => xunit;

	public Unit YUnit => yunit;

	public TreeRef XObject => xObject;

	public TreeRef YObject => yObject;

	public TokenType TokenType => TokenType.Point;

	public Unit Unit => Unit.None;

	public Point(double x, double y)
	{
		this.x = x;
		this.y = y;
		xunit = new Unit(UnitCode.NumDFT);
		yunit = new Unit(UnitCode.NumDFT);
		xObject = TreeRef.Empty;
		yObject = TreeRef.Empty;
	}

	public Point(double x, double y, Unit xunit, Unit yunit)
	{
		this.x = x;
		this.y = y;
		this.xunit = xunit;
		this.yunit = yunit;
		xObject = TreeRef.Empty;
		yObject = TreeRef.Empty;
	}

	public Point(double x, double y, Unit xunit, Unit yunit, TreeRef xobj, TreeRef yobj)
	{
		this.x = x;
		this.y = y;
		this.xunit = xunit;
		this.yunit = yunit;
		xObject = xobj;
		yObject = yobj;
	}

	private Point()
	{
	}

	public static FormulaToken FromString(string str, ConvertOptions options = ConvertOptions.All)
	{
		if (ConvertHelper.HasFlags(options, ConvertOptions.EvaluateFormula))
		{
			FormulaToken formulaToken = FormulaBase.Evaluate(str, EntryContext.Empty);
			if (formulaToken.TokenType == TokenType.Point)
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
			TokenType.Point => (Point)token, 
			TokenType.String => FromString(((TString)(object)token).Value, options), 
			TokenType.CellRef => FromToken(((CellRefToken)token).DerefToken(context), context), 
			_ => ErrorToken.Value, 
		};
	}

	internal static Point FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return (Point)buffer.ReadObject(position.RefOffset);
	}

	public object GetTokenValue(EntryContext context)
	{
		return this;
	}

	public string ToString(EntryContext context)
	{
		return string.Format(CultureInfo.InvariantCulture, "Point({0},{1})", new object[2] { x, y });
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
