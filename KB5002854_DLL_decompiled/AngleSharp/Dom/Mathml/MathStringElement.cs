using AngleSharp.Html;

namespace AngleSharp.Dom.Mathml;

internal sealed class MathStringElement : MathElement
{
	public MathStringElement(Document owner, string prefix = null)
		: base(owner, TagNames.Ms, prefix, NodeFlags.Special | NodeFlags.Scoped | NodeFlags.MathTip)
	{
	}
}
