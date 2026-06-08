using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSRule")]
public interface ICssRule : ICssNode, IStyleFormattable
{
	[DomName("type")]
	CssRuleType Type { get; }

	[DomName("cssText")]
	string CssText { get; set; }

	[DomName("parentRule")]
	ICssRule Parent { get; }

	[DomName("parentStyleSheet")]
	ICssStyleSheet Owner { get; }
}
