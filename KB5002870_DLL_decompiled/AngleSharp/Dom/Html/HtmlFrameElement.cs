using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlFrameElement : HtmlFrameElementBase
{
	public bool NoResize
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.NoResize).ToBoolean();
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.NoResize, value.ToString());
		}
	}

	public HtmlFrameElement(Document owner, string prefix = null)
		: base(owner, TagNames.Frame, prefix, NodeFlags.SelfClosing)
	{
	}
}
