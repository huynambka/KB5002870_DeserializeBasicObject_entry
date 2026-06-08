using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSCharsetRule")]
public interface ICssCharsetRule : ICssRule, ICssNode, IStyleFormattable
{
	[DomName("encoding")]
	string CharacterSet { get; set; }
}
