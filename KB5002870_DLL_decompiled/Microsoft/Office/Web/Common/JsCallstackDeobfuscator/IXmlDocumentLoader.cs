using System.Xml;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface IXmlDocumentLoader
{
	string LogPrefix { get; }

	bool TryLoad(string expectedRootElement, out XmlElement root);
}
