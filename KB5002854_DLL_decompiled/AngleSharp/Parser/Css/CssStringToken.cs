using AngleSharp.Extensions;

namespace AngleSharp.Parser.Css;

internal sealed class CssStringToken : CssToken
{
	private readonly bool _bad;

	private readonly char _quote;

	public bool IsBad => _bad;

	public char Quote => _quote;

	public CssStringToken(string data, bool bad, char quote, TextPosition position)
		: base(CssTokenType.String, data, position)
	{
		_bad = bad;
		_quote = quote;
	}

	public override string ToValue()
	{
		return base.Data.CssString();
	}
}
