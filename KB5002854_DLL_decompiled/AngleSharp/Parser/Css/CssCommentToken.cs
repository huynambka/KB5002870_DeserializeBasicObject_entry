namespace AngleSharp.Parser.Css;

internal sealed class CssCommentToken : CssToken
{
	private readonly bool _bad;

	public bool IsBad => _bad;

	public CssCommentToken(string data, bool bad, TextPosition position)
		: base(CssTokenType.Comment, data, position)
	{
		_bad = bad;
	}

	public override string ToValue()
	{
		string text = (_bad ? string.Empty : "*/");
		return "/*" + base.Data + text;
	}
}
