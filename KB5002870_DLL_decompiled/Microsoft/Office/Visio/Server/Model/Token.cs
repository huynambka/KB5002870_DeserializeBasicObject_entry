using System;

namespace Microsoft.Office.Visio.Server.Model;

internal struct Token : ISerializableToken, FormulaToken, IEquatable<FormulaToken>
{
	public const byte ByteCount = 0;

	public const byte RefCount = 0;

	private TokenType tokenType;

	public TokenType TokenType => tokenType;

	public Unit Unit => Unit.None;

	public Token(TokenType tokenType)
	{
		if (!TokenHelper.IsParserOnly(tokenType))
		{
			throw new ArgumentException(null, "tokenType");
		}
		this.tokenType = tokenType;
	}

	public string ToString(EntryContext context)
	{
		return tokenType switch
		{
			TokenType.OperatorFirst => "+", 
			TokenType.UMinus => "-", 
			TokenType.Percent => "%", 
			TokenType.Add => "+", 
			TokenType.Sub => "-", 
			TokenType.Mul => "*", 
			TokenType.Div => "/", 
			TokenType.Power => "^", 
			TokenType.Concat => "&", 
			TokenType.LTfuzzy => "<", 
			TokenType.LEfuzzy => "<=", 
			TokenType.EQfuzzy => "=", 
			TokenType.GEfuzzy => ">", 
			TokenType.GTfuzzy => ">=", 
			TokenType.NEfuzzy => "<>", 
			TokenType.LTexact => "_lt_", 
			TokenType.LEexact => "_le_", 
			TokenType.EQexact => "_eq_", 
			TokenType.GEexact => "_ge_", 
			TokenType.GTexact => "_gt_", 
			TokenType.NEexact => "_ne_", 
			_ => throw new InvalidOperationException(), 
		};
	}

	bool IEquatable<FormulaToken>.Equals(FormulaToken other)
	{
		if (other == null)
		{
			return false;
		}
		return tokenType == ((Token)(object)other).TokenType;
	}

	int ISerializableToken.GetByteCount()
	{
		return 0;
	}

	int ISerializableToken.GetRefCount()
	{
		return 0;
	}

	void ISerializableToken.ToBuffer(BasicBuffer buffer, BufferPosition position)
	{
	}
}
