using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSFontFeatureValuesRule")]
public interface ICssFontFeatureValuesRule : ICssRule, ICssNode, IStyleFormattable
{
	[DomName("fontFamily")]
	string Family { get; set; }
}
