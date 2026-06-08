using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct ErrorToken : FormulaToken, IEquatable<FormulaToken>
{
	private const string NullString = "#NULL!";

	private const string DimString = "#DIM!";

	private const string Div0String = "#DIV/0!";

	private const string ValueString = "#VALUE!";

	private const string RefString = "#REF!";

	private const string NameString = "#NAME?";

	private const string NumString = "#NUM!";

	private const string NAString = "#N/A";

	public static readonly FormulaToken Null = new ErrorToken(ErrorCode.Null);

	public static readonly FormulaToken Dim = new ErrorToken(ErrorCode.Dim);

	public static readonly FormulaToken Div0 = new ErrorToken(ErrorCode.Div0);

	public static readonly FormulaToken Value = new ErrorToken(ErrorCode.Value);

	public static readonly FormulaToken Ref = new ErrorToken(ErrorCode.Ref);

	public static readonly FormulaToken Name = new ErrorToken(ErrorCode.Name);

	public static readonly FormulaToken Num = new ErrorToken(ErrorCode.Num);

	public static readonly FormulaToken NA = new ErrorToken(ErrorCode.NA);

	public static readonly FormulaToken Undefined = new ErrorToken(ErrorCode.Undefined);

	private ErrorCode errorCode;

	public ErrorCode ErrorCode => errorCode;

	public TokenType TokenType => TokenType.Error;

	public Unit Unit => Unit.None;

	private ErrorToken(ErrorCode errorCode)
	{
		this.errorCode = errorCode;
	}

	public static FormulaToken FromErrorCode(ErrorCode errorCode)
	{
		return errorCode switch
		{
			ErrorCode.Null => Null, 
			ErrorCode.Dim => Dim, 
			ErrorCode.Div0 => Div0, 
			ErrorCode.Value => Value, 
			ErrorCode.Ref => Ref, 
			ErrorCode.Name => Name, 
			ErrorCode.Num => Num, 
			ErrorCode.NA => NA, 
			ErrorCode.Undefined => Undefined, 
			_ => throw new ArgumentException(null, "errorCode"), 
		};
	}

	public static ErrorCode ErrorCodeFromString(string str)
	{
		switch (str)
		{
		case "":
		case null:
			return ErrorCode.NoError;
		case "#NULL!":
			return ErrorCode.Null;
		case "#DIM!":
			return ErrorCode.Dim;
		case "#DIV/0!":
			return ErrorCode.Div0;
		case "#VALUE!":
			return ErrorCode.Value;
		case "#REF!":
			return ErrorCode.Ref;
		case "#NAME?":
			return ErrorCode.Name;
		case "#NUM!":
			return ErrorCode.Num;
		case "#N/A":
			return ErrorCode.NA;
		default:
			return ErrorCode.Undefined;
		}
	}

	public string ToString(EntryContext context)
	{
		return errorCode switch
		{
			ErrorCode.Null => "#NULL!", 
			ErrorCode.Dim => "#DIM!", 
			ErrorCode.Div0 => "#DIV/0!", 
			_ => string.Empty, 
		};
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null || other.TokenType != TokenType.Error)
		{
			return false;
		}
		return errorCode == ((ErrorToken)(object)other).errorCode;
	}
}
