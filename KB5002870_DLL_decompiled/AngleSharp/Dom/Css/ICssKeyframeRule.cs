using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSKeyframeRule")]
public interface ICssKeyframeRule : ICssRule, ICssNode, IStyleFormattable
{
	[DomName("keyText")]
	string KeyText { get; set; }

	[DomName("style")]
	ICssStyleDeclaration Style { get; }

	IKeyframeSelector Key { get; set; }
}
