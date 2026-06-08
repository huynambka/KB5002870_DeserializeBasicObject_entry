using AngleSharp.Html;

namespace AngleSharp.Dom.Mathml;

internal sealed class MathTextElement : MathElement
{
	public MathTextElement(Document owner, string prefix = null)
		: base(owner, TagNames.Mtext, prefix, NodeFlags.Special | NodeFlags.Scoped | NodeFlags.MathTip)
	{
	}
}
