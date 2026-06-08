using System;
using System.IO;
using System.Xml;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class XmlDocumentLoader : IXmlDocumentLoader
{
	private readonly Func<TextReader> _textReaderFactory;

	public string LogPrefix { get; private set; }

	public XmlDocumentLoader(string logPrefix, Func<TextReader> textReaderFactory)
	{
		_textReaderFactory = textReaderFactory;
		LogPrefix = logPrefix;
	}

	public bool TryLoad(string expectedRootElement, out XmlElement root)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlReaderSettings settings = new XmlReaderSettings
		{
			XmlResolver = null,
			DtdProcessing = DtdProcessing.Ignore
		};
		root = null;
		try
		{
			using TextReader input = _textReaderFactory();
			using XmlReader reader = XmlReader.Create(input, settings);
			try
			{
				xmlDocument.Load(reader);
			}
			catch (XmlException ex)
			{
				Log.TraceTag(6099716u, (LogCategory)385, Log.Level.Warning, "[{0}] JS map is malformed [Exception: {1}]", LogPrefix, ex);
				return false;
			}
			root = xmlDocument.DocumentElement;
			if (root == null || root.Name != expectedRootElement)
			{
				Log.ShipAssertTag(6099717u, (LogCategory)385, false, "[{0}] JS map is malformed [RootName: {1}] [Expected: {2}]", LogPrefix, (root == null) ? "N/A" : root.Name, expectedRootElement);
				return false;
			}
		}
		catch (Exception ex2)
		{
			if (ExceptionUtils.IsFatalException(ex2))
			{
				throw;
			}
			Log.TraceTag(6099718u, (LogCategory)385, Log.Level.Warning, "[{0}] Couldn't get contents [Exception: {1}]", LogPrefix, ex2);
			return false;
		}
		return true;
	}
}
