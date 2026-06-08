using AngleSharp.Attributes;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

[DomHistorical]
internal sealed class HtmlMarqueeElement : HtmlElement
{
	public int MinimumDelay { get; private set; }

	public int ScrollAmount { get; set; }

	public int ScrollDelay { get; set; }

	public int Loop { get; set; }

	public HtmlMarqueeElement(Document owner, string prefix = null)
		: base(owner, TagNames.Marquee, prefix, NodeFlags.Special | NodeFlags.Scoped)
	{
	}

	public void Start()
	{
		this.FireSimpleEvent(EventNames.Play);
	}

	public void Stop()
	{
		this.FireSimpleEvent(EventNames.Pause);
	}
}
