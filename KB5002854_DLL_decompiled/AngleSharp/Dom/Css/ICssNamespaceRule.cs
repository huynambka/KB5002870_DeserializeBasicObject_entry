using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSNamespaceRule")]
public interface ICssNamespaceRule : ICssRule, ICssNode, IStyleFormattable
{
	[DomName("namespaceURI")]
	string NamespaceUri { get; set; }

	[DomName("prefix")]
	string Prefix { get; set; }
}
