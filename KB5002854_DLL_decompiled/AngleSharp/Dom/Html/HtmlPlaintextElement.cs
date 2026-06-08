using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlPlaintextElement : HtmlElement
{
	public HtmlPlaintextElement(Document owner, string prefix)
		: base(owner, TagNames.Plaintext, prefix, NodeFlags.Special | NodeFlags.LiteralText)
	{
	}
}
