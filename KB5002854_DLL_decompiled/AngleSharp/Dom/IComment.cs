using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("Comment")]
public interface IComment : ICharacterData, INode, IEventTarget, IMarkupFormattable, IChildNode, INonDocumentTypeChildNode
{
}
