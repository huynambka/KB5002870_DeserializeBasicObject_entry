using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSConditionRule")]
[DomNoInterfaceObject]
public interface ICssConditionRule : ICssGroupingRule, ICssRule, ICssNode, IStyleFormattable, ICssRuleCreator
{
	[DomName("conditionText")]
	string ConditionText { get; set; }
}
