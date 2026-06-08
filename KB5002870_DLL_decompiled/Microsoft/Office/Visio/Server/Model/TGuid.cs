using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct TGuid : ILValueToken, ValueToken, ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	internal const int GuidLength = 38;

	internal const string GuidFormat = "B";

	private const byte ByteCount = 16;

	private const byte RefCount = 0;

	public static readonly ILValueToken Empty = new TGuid(Guid.Empty);

	private Guid value;

	public Guid Value => value;

	public TokenType TokenType => TokenType.Guid;

	public Unit Unit => Unit.None;

	public TGuid(Guid value)
	{
		this.value = value;
	}

	public static Result<Guid> ValueFromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		if (Guid.TryParseExact(str, "B", out var result))
		{
			return new Result<Guid>(result);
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
		return new Result<Guid>(ErrorCode.Value);
	}

	public static Result<Guid> ValueFromToken(FormulaToken token, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		switch (token.TokenType)
		{
		case TokenType.Empty:
			return new Result<Guid>(Guid.Empty);
		case TokenType.Themed:
			token = ThemedValue.GetValueToken(context);
			options = ConvertHelper.ClearFlags(options, ConvertOptions.EvaluateFormula);
			return ValueFromToken(token, context, options);
		case TokenType.String:
			return ValueFromString(((TString)(object)token).Value, context, options);
		case TokenType.Guid:
			return new Result<Guid>(((TGuid)(object)token).Value);
		case TokenType.CellRef:
			return ValueFromToken(((CellRefToken)token).DerefToken(context), context);
		default:
			return new Result<Guid>(ErrorCode.Value);
		}
	}

	public static FormulaToken FromString(string str, EntryContext context, ConvertOptions options = ConvertOptions.All)
	{
		Result<Guid> result = ValueFromString(str, context, options);
		if (result.ErrorCode == ErrorCode.NoError)
		{
			return new TGuid(result.Value);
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
		case TokenType.String:
			return FromString(((TString)(object)token).Value, context, options);
		case TokenType.Guid:
			return token;
		case TokenType.CellRef:
			return FromToken(((CellRefToken)token).DerefToken(context), context);
		case TokenType.Empty:
			return Empty;
		default:
			return ErrorToken.Value;
		}
	}

	internal static TGuid FromBuffer(BasicBuffer buffer, BufferPosition position)
	{
		return new TGuid(new Guid(buffer.ReadBytes(position.ByteOffset, 16)));
	}

	public object GetTokenValue(EntryContext context)
	{
		return value;
	}

	public string ToString(EntryContext context)
	{
		return value.ToString("B");
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Guid)
		{
			return false;
		}
		return value == ((TGuid)(object)other).value;
	}

	FormulaToken ILValueToken.CoerceValueToken(ValueToken valueToken, EntryContext context, ConvertOptions options)
	{
		return FromToken(valueToken, context, options);
	}

	int ISerializableToken.GetByteCount()
	{
		return 16;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
		buffer.WriteBytes(value.ToByteArray(), position.ByteOffset);
	}
}
