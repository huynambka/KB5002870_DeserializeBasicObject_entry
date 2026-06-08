using System.Collections.Generic;
using System.Linq;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlSlotElement : HtmlElement, IHtmlSlotElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers
{
	public string Name
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Name);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Name, value);
		}
	}

	public HtmlSlotElement(Document owner, string prefix = null)
		: base(owner, TagNames.Slot, prefix)
	{
	}

	public IEnumerable<INode> GetDistributedNodes()
	{
		IShadowRoot ancestor = this.GetAncestor<IShadowRoot>();
		if (ancestor != null)
		{
			IElement host = ancestor.Host;
			List<INode> list = new List<INode>();
			{
				foreach (INode childNode in host.ChildNodes)
				{
					if (GetAssignedSlot(childNode) == this)
					{
						if (childNode is HtmlSlotElement htmlSlotElement)
						{
							list.AddRange(htmlSlotElement.GetDistributedNodes());
						}
						else
						{
							list.Add(childNode);
						}
					}
				}
				return list;
			}
		}
		return Enumerable.Empty<INode>();
	}

	private static IElement GetAssignedSlot(INode node)
	{
		return node.NodeType switch
		{
			NodeType.Text => ((IText)node).AssignedSlot, 
			NodeType.Element => ((IElement)node).AssignedSlot, 
			_ => null, 
		};
	}
}
