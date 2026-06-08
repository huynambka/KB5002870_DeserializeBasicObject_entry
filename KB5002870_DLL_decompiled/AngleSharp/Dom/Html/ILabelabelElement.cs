using AngleSharp.Attributes;

namespace AngleSharp.Dom.Html;

[DomNoInterfaceObject]
public interface ILabelabelElement
{
	[DomName("labels")]
	INodeList Labels { get; }
}
