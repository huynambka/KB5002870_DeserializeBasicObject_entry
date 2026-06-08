using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("DocumentFragment")]
public interface IDocumentFragment : INode, IEventTarget, IMarkupFormattable, IParentNode, INonElementParentNode
{
}
