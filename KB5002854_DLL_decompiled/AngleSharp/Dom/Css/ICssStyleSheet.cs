using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSStyleSheet")]
public interface ICssStyleSheet : IStyleSheet, IStyleFormattable, ICssNode, ICssRuleCreator
{
	[DomName("ownerRule")]
	ICssRule OwnerRule { get; }

	[DomName("cssRules")]
	ICssRuleList Rules { get; }

	[DomName("parentStyleSheet")]
	ICssStyleSheet Parent { get; }

	[DomName("insertRule")]
	int Insert(string rule, int index);

	[DomName("deleteRule")]
	void RemoveAt(int index);
}
