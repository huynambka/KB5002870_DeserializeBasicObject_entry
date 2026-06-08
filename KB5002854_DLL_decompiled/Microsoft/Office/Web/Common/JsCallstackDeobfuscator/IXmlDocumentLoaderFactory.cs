using System;
using System.IO;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface IXmlDocumentLoaderFactory
{
	IXmlDocumentLoader Build(string logPrefix, Func<TextReader> textReaderFactory);
}
