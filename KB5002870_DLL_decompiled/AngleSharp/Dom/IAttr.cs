using System;
using AngleSharp.Attributes;

namespace AngleSharp.Dom;

[DomName("Attr")]
public interface IAttr : IEquatable<IAttr>
{
	[DomName("localName")]
	string LocalName { get; }

	[DomName("name")]
	string Name { get; }

	[DomName("value")]
	string Value { get; set; }

	[DomName("namespaceURI")]
	string NamespaceUri { get; }

	[DomName("prefix")]
	string Prefix { get; }
}
