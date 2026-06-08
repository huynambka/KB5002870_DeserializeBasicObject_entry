using AngleSharp.Html;

namespace AngleSharp.Dom.Mathml;

internal sealed class MathIdentifierElement : MathElement
{
	public MathIdentifierElement(Document owner, string prefix = null)
		: base(owner, TagNames.Mi, prefix, NodeFlags.Special | NodeFlags.Scoped | NodeFlags.MathTip)
	{
	}
}
