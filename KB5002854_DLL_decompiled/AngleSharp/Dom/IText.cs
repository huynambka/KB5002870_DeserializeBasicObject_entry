using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("Text")]
public interface IText : ICharacterData, INode, IEventTarget, IMarkupFormattable, IChildNode, INonDocumentTypeChildNode
{
	[DomName("wholeText")]
	string Text { get; }

	[DomName("assignedSlot")]
	IElement AssignedSlot { get; }

	[DomName("splitText")]
	IText Split(int offset);
}
