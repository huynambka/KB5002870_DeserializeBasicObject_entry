namespace AngleSharp.Parser.Css;

internal sealed class CssKeywordToken : CssToken
{
	public CssKeywordToken(CssTokenType type, string data, TextPosition position)
		: base(type, data, position)
	{
	}

	public override string ToValue()
	{
		return base.Type switch
		{
			CssTokenType.Hash => "#" + base.Data, 
			CssTokenType.AtKeyword => "@" + base.Data, 
			CssTokenType.Function => base.Data + "(", 
			_ => base.Data, 
		};
	}
}
