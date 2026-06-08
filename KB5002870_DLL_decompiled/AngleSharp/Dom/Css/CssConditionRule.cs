using AngleSharp.Css;
using AngleSharp.Parser.Css;

namespace AngleSharp.Dom.Css;

internal abstract class CssConditionRule : CssGroupingRule
{
	internal CssConditionRule(CssRuleType type, CssParser parser)
		: base(type, parser)
	{
	}

	internal abstract bool IsValid(RenderDevice device);
}
