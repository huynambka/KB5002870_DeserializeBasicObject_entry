using System.IO;

namespace AngleSharp.Dom.Css;

internal sealed class EmptyCondition : CssNode, IConditionFunction, ICssNode, IStyleFormattable
{
	public bool Check()
	{
		return true;
	}

	public override void ToCss(TextWriter writer, IStyleFormatter formatter)
	{
	}
}
