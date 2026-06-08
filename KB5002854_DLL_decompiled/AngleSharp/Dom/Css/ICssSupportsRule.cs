using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSSupportsRule")]
public interface ICssSupportsRule : ICssConditionRule, ICssGroupingRule, ICssRule, ICssNode, IStyleFormattable, ICssRuleCreator
{
	IConditionFunction Condition { get; }
}
