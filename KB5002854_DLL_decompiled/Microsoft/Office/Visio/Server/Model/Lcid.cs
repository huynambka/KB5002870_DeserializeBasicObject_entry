using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Lcid : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public static readonly Lcid XNone = new Lcid(0);

	public static readonly Lcid EnUS = new Lcid(1033);

	private static readonly Dictionary<string, int> FrameworkUnsupportedCultureNames = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
	{
		{ "az-AZ-Cyrl", 2092 },
		{ "az-AZ-Latn", 1068 },
		{ "bs-BA-cyrl", 8218 },
		{ "bs-BA-latn", 5146 },
		{ "cy-CY", 1106 },
		{ "div", 101 },
		{ "div-MV", 1125 },
		{ "en-HK", 15369 },
		{ "en-ID", 14345 },
		{ "iu-CA-latn", 2141 },
		{ "ky-KZ", 1088 },
		{ "pa-PK", 2118 },
		{ "qu-PE", 3179 },
		{ "uz-UZ-Cyrl", 2115 },
		{ "uz-UZ-Latn", 1091 }
	};

	private readonly int value;

	public int Value => value;

	public TokenType TokenType => TokenType.Int32;

	public Unit Unit => Unit.Num;

	private Lcid(int value)
	{
		this.value = value;
	}

	public static Result<int> ValueFromInt32(int value)
	{
		try
		{
			CultureInfo cultureInfo = new CultureInfo(value);
			return new Result<int>(cultureInfo.LCID);
		}
		catch (CultureNotFoundException)
		{
		}
		return new Result<int>(ErrorCode.Value);
	}

	public static Result<int> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (string.IsNullOrEmpty(str))
		{
			return new Result<int>(EnUS.value);
		}
		if (SpecialStringId.XNoneLangId == Helper.GetSpecialStringId(str))
		{
			return new Result<int>(XNone.value);
		}
		try
		{
			CultureInfo cultureInfo = new CultureInfo(str);
			return new Result<int>(cultureInfo.LCID);
		}
		catch (CultureNotFoundException)
		{
			if (FrameworkUnsupportedCultureNames.ContainsKey(str))
			{
				return new Result<int>(FrameworkUnsupportedCultureNames[str]);
			}
		}
		if (int.TryParse(str, out var result))
		{
			return ValueFromInt32(result);
		}
		if (ConvertHelper.HasFlags(options, ConvertOptions.EvaluateFormula))
		{
			FormulaToken token = FormulaBase.Evaluate(str, EntryContext.Empty);
			if (!token.IsError())
			{
				options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
				return ValueFromToken(token, context, options);
			}
		}
		return new Result<int>(ErrorCode.Value);
	}

	private static Result<int> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context, options);
		case TokenType.Boolean:
			return new Result<int>(Convert.ToInt32(((TBoolean)(object)token).Value));
		case TokenType.Int32:
			return new Result<int>(((TInt32)(object)token).Value);
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new Result<int>(ConvertHelper.DoubleToInt32(((INumericToken)token).NumericValue));
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new Result<int>(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		default:
			return new Result<int>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<int> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TInt32(result.Value);
		}
		return ErrorToken.Value;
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
			return new TInt32(Convert.ToInt32(((TBoolean)(object)token).Value));
		case TokenType.Int32:
			return token;
		case TokenType.Byte:
		case TokenType.Int16:
		case TokenType.UInt16:
		case TokenType.UInt32:
		case TokenType.Double:
		case TokenType.Numeric:
		case TokenType.DateTime:
		case TokenType.Currency:
			return new TInt32(ConvertHelper.DoubleToInt32(((INumericToken)token).NumericValue));
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Color:
			return new TInt32(((TColor)(object)token).ToInt32());
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		default:
			return ErrorToken.Value;
		}
	}

	public object GetTokenValue(EntryContext context)
	{
		return value;
	}

	public string ToString(EntryContext context)
	{
		return value.ToString(Helper.GetCultureInfoForDocument(context));
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Int32)
		{
			return false;
		}
		return value == ((Lcid)other).value;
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
