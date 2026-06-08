using System;
using System.Globalization;
using AngleSharp.Dom.Collections;
using AngleSharp.Dom.Css;
using AngleSharp.Dom.Events;
using AngleSharp.Extensions;
using AngleSharp.Html;

namespace AngleSharp.Dom.Html;

internal sealed class HtmlProgressElement : HtmlElement, IHtmlProgressElement, IHtmlElement, IElement, INode, IEventTarget, IMarkupFormattable, IParentNode, IChildNode, INonDocumentTypeChildNode, IElementCssInlineStyle, IGlobalEventHandlers, ILabelabelElement
{
	private readonly NodeList _labels;

	public INodeList Labels => _labels;

	public bool IsDeterminate => !string.IsNullOrEmpty(this.GetOwnAttribute(AttributeNames.Value));

	public double Value
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Value).ToDouble();
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Value, value.ToString(NumberFormatInfo.InvariantInfo));
		}
	}

	public double Maximum
	{
		get
		{
			return this.GetOwnAttribute(AttributeNames.Max).ToDouble(1.0);
		}
		set
		{
			this.SetOwnAttribute(AttributeNames.Max, value.ToString(NumberFormatInfo.InvariantInfo));
		}
	}

	public double Position
	{
		get
		{
			if (!IsDeterminate)
			{
				return -1.0;
			}
			return Math.Max(Math.Min(Value / Maximum, 1.0), 0.0);
		}
	}

	public HtmlProgressElement(Document owner, string prefix = null)
		: base(owner, TagNames.Progress, prefix)
	{
		_labels = new NodeList();
	}
}
