using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSCounterStyleRule")]
public interface ICssCounterStyleRule : ICssRule, ICssNode, IStyleFormattable
{
	[DomName("name")]
	string Name { get; set; }

	[DomName("system")]
	string System { get; set; }

	[DomName("symbols")]
	string Symbols { get; set; }

	[DomName("additiveSymbols")]
	string AdditiveSymbols { get; set; }

	[DomName("negative")]
	string Negative { get; set; }

	[DomName("prefix")]
	string Prefix { get; set; }

	[DomName("suffix")]
	string Suffix { get; set; }

	[DomName("range")]
	string Range { get; set; }

	[DomName("pad")]
	string Pad { get; set; }

	[DomName("speakAs")]
	string SpeakAs { get; set; }

	[DomName("fallback")]
	string Fallback { get; set; }
}
