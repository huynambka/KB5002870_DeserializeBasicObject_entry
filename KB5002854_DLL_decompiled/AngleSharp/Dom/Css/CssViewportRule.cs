using AngleSharp.Css;
using AngleSharp.Parser.Css;

namespace AngleSharp.Dom.Css;

internal sealed class CssViewportRule : CssDeclarationRule
{
	internal CssViewportRule(CssParser parser)
		: base(CssRuleType.Viewport, RuleNames.ViewPort, parser)
	{
	}

	protected override CssProperty CreateNewProperty(string name)
	{
		return Factory.Properties.CreateViewport(name);
	}
}
