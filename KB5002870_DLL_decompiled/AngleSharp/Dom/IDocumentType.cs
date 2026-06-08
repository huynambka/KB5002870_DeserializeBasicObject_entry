using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("DocumentType")]
public interface IDocumentType : INode, IEventTarget, IMarkupFormattable, IChildNode
{
	[DomName("name")]
	string Name { get; }

	[DomName("publicId")]
	string PublicIdentifier { get; }

	[DomName("systemId")]
	string SystemIdentifier { get; }
}
