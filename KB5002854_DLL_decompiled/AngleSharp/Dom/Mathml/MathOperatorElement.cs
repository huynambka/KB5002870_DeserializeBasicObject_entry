using AngleSharp.Html;

namespace AngleSharp.Dom.Mathml;

internal sealed class MathOperatorElement : MathElement
{
	public MathOperatorElement(Document owner, string prefix = null)
		: base(owner, TagNames.Mo, prefix, NodeFlags.Special | NodeFlags.Scoped | NodeFlags.MathTip)
	{
	}
}
