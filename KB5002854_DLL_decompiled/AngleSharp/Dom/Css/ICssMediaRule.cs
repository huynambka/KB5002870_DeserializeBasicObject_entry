using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSMediaRule")]
public interface ICssMediaRule : ICssConditionRule, ICssGroupingRule, ICssRule, ICssNode, IStyleFormattable, ICssRuleCreator
{
	[DomName("media")]
	[DomPutForwards("mediaText")]
	IMediaList Media { get; }
}
