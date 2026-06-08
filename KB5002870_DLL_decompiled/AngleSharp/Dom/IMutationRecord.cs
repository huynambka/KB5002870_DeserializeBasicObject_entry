using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("MutationRecord")]
public interface IMutationRecord
{
	[DomName("type")]
	string Type { get; }

	[DomName("target")]
	INode Target { get; }

	[DomName("addedNodes")]
	INodeList Added { get; }

	[DomName("removedNodes")]
	INodeList Removed { get; }

	[DomName("previousSibling")]
	INode PreviousSibling { get; }

	[DomName("nextSibling")]
	INode NextSibling { get; }

	[DomName("attributeName")]
	string AttributeName { get; }

	[DomName("attributeNamespace")]
	string AttributeNamespace { get; }

	[DomName("oldValue")]
	string PreviousValue { get; }
}
