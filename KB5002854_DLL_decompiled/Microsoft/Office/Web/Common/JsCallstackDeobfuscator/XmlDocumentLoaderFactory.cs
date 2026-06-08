using System;
using System.IO;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class XmlDocumentLoaderFactory : IXmlDocumentLoaderFactory
{
	public IXmlDocumentLoader Build(string logPrefix, Func<TextReader> textReaderFactory)
	{
		return new XmlDocumentLoader(logPrefix, textReaderFactory);
	}
}
