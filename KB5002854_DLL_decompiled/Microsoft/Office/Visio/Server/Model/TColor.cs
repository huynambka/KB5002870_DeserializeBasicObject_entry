using System;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TColor : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public const byte PlaceholderColorValue = byte.MaxValue;

	private const byte ByteCount = 4;

	private const byte RefCount = 0;

	private const byte EmptyColorIndex = byte.MaxValue;

	private const string ColorFormat = "RGB({0},{1},{2})";

	public static readonly ILValueToken Empty = new TColor(Color.Empty);

	private readonly int value;

	public TokenType TokenType => TokenType.Color;

	public Unit Unit => Unit.None;

	public TColor(Color color)
	{
		value = color.ToInt32();
	}

	public TColor(ColorItem colorItem)
	{
		checked
		{
			value = unchecked((int)colorItem) + 1;
		}
	}

	public TColor(int value)
	{
		this.value = value;
	}

	public bool IsColorItem()
	{
		if (value > 0)
		{
			return value < 255;
		}
		return false;
	}

	public bool IsColorPlaceHolder()
	{
		return value == 255;
	}

	public bool TryGetColorItem(out ColorItem colorItem)
	{
		colorItem = ColorItem.Dark;
		if (IsColorItem())
		{
			int num = checked(value - 1);
			if (num >= 0 && num < Enum.GetValues(typeof(ColorItem)).Length)
			{
				colorItem = (ColorItem)checked((byte)num);
				return true;
			}
		}
		return false;
	}

	public static Color ColorFromIndex(byte index, EntryContext context)
	{
		if (index == byte.MaxValue)
		{
			return Color.Empty;
		}
		if (context.VObject != null)
		{
			return context.VObject.OwnerDocument.Colors.GetColor(index, Color.Empty);
		}
		return Color.Empty;
	}

	public static Result<Color> ColorFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (Color.TryParse(str, out var color))
		{
			return new Result<Color>(color);
		}
		if (byte.TryParse(str, NumberStyles.None, NumberFormatInfo.InvariantInfo, out var result))
		{
			return new Result<Color>(ColorFromIndex(result, context));
		}
		if (ConvertHelper.HasFlags(options, ConvertOptions.EvaluateFormula))
		{
			FormulaToken token = FormulaBase.Evaluate(str, EntryContext.Empty);
			if (!token.IsError())
			{
				options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
				return ColorFromToken(token, context, options);
			}
		}
		return new Result<Color>(ErrorCode.Value);
	}

	public static Result<Color> ColorFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ColorFromToken(token, context, options);
		case TokenType.Boolean:
			return new Result<Color>(ColorFromIndex(Convert.ToByte(((TBoolean)(object)token).Value), context));
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new Result<Color>(ColorFromIndex(ConvertHelper.DoubleToByte(((INumericToken)token).NumericValue), context));
		case TokenType.Color:
			return new Result<Color>(((TColor)(object)token).GetColorValue());
		case TokenType.String:
			return ColorFromString(((TString)(object)token).Value, context, options);
		case TokenType.CellRef:
			return ColorFromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return new Result<Color>(ColorFromIndex(0, context));
		default:
			return new Result<Color>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<Color> result = ColorFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TColor(result.Value);
		}
		return ErrorToken.Value;
	}

	public static FormulaToken FromIndex(byte index, EntryContext context)
	{
		return new TColor(ColorFromIndex(index, context));
	}

	public static FormulaToken FromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			if (ConvertHelper.HasFlags(options, ConvertOptions.ThemeValue))
			{
				token = ThemedValue.GetValueToken(context);
				options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
				return FromToken(token, context, options);
			}
			return ThemedValue.Instance;
		case TokenType.Boolean:
			return FromIndex(Convert.ToByte(((TBoolean)(object)token).Value), context);
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.Int32:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return FromIndex(ConvertHelper.DoubleToByte(((INumericToken)token).NumericValue), context);
		case TokenType.Color:
			return token;
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return FromIndex(0, context);
		default:
			return ErrorToken.Value;
		}
	}

	internal static TColor FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return new TColor(buffer.ReadInt32(position.ByteOffset));
	}

	public Color GetColorValue()
	{
		return Color.FromArgb(value);
	}

	public Color GetColorValue(EntryContext context)
	{
		if (IsColorItem() || IsColorPlaceHolder())
		{
			ThemeInfo themeInfo = ThemeInfo.Create(context.VObject);
			ValueToken valueToken = SchemeManager.ComputeThemedValue(context.VObject, themeInfo, context.TreePath);
			return ((TColor)(object)valueToken).GetColorValue();
		}
		return GetColorValue();
	}

	public object GetTokenValue(EntryContext context)
	{
		return GetColorValue(context);
	}

	public int ToInt32()
	{
		return value;
	}

	public string ToString(EntryContext context)
	{
		Color color = Color.FromArgb(value);
		if (color.Equals(Color.Empty))
		{
			return byte.MaxValue.ToString(CultureInfo.InvariantCulture);
		}
		return string.Format(CultureInfo.InvariantCulture, "RGB({0},{1},{2})", new object[3] { color.R, color.G, color.B });
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Color)
		{
			return false;
		}
		return value == ((TColor)(object)other).value;
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		return FromToken(valueToken, context, options);
	}

	int ISerializableToken.GetByteCount()
	{
		return 4;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteInt32(value, position.ByteOffset);
	}
}
