using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("ProcessingInstruction")]
public interface IProcessingInstruction : ICharacterData, INode, IEventTarget, IMarkupFormattable, IChildNode, INonDocumentTypeChildNode
{
	[DomName("target")]
	string Target { get; }
}
