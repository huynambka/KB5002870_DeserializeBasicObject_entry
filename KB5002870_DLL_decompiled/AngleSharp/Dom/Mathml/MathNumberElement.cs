using AngleSharp.Html;

namespace AngleSharp.Dom.Mathml;

internal sealed class MathNumberElement : MathElement
{
	public MathNumberElement(Document owner, string prefix = null)
		: base(owner, TagNames.Mn, prefix, NodeFlags.Special | NodeFlags.Scoped | NodeFlags.MathTip)
	{
	}
}
