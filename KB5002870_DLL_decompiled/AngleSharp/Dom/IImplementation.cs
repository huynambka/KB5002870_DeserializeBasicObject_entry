using AngleSharp.Attributes;
using AngleSharp.Dom.Xml;

namespace AngleSharp.Dom;

[DomName("DOMImplementation")]
public interface IImplementation
{
	[DomName("createDocument")]
	IXmlDocument CreateDocument(string namespaceUri, string qualifiedName, IDocumentType doctype);

	[DomName("createHTMLDocument")]
	IDocument CreateHtmlDocument(string title);

	[DomName("createDocumentType")]
	IDocumentType CreateDocumentType(string qualifiedName, string publicId, string systemId);

	[DomName("hasFeature")]
	bool HasFeature(string feature, string version = null);
}
