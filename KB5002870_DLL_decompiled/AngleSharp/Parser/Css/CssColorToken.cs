namespace AngleSharp.Parser.Css;

internal sealed class CssColorToken : CssToken
{
	public bool IsBad
	{
		get
		{
			if (base.Data.Length != 3)
			{
				return base.Data.Length != 6;
			}
			return false;
		}
	}

	public CssColorToken(string data, TextPosition position)
		: base(CssTokenType.Color, data, position)
	{
	}

	public override string ToValue()
	{
		return "#" + base.Data;
	}
}
