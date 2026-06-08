using AngleSharp.Attributes;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

[DomHistorical]
internal sealed class HtmlFrameSetElement : HtmlElement
{
	public int Columns
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Cols).ToInteger(1);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Cols, value.ToString());
		}
	}

	public int Rows
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Rows).ToInteger(1);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Rows, value.ToString());
		}
	}

	public HtmlFrameSetElement(Document owner, string prefix = null)
		: base(owner, TagNames.Frameset, prefix, NodeFlags.Special)
	{
	}
}
