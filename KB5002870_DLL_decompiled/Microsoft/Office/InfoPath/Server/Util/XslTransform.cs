using System.IO;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class XslTransform
{
	private XslCompiledTransform _xslCompiledTransform;

	internal XslTransform()
	{
		_xslCompiledTransform = new XslCompiledTransform();
	}

	internal void Load(XmlReader reader)
	{
		_xslCompiledTransform.Load(reader, new XsltSettings(enableDocumentFunction: false, enableScript: false), null);
	}

	internal void Transform(IXPathNavigable input, XsltArgumentList argumentList, XmlWriter output)
	{
		_xslCompiledTransform.Transform(input, argumentList, output, null);
	}

	internal void Transform(IXPathNavigable input, XsltArgumentList argumentList, TextWriter output)
	{
		using XmlTextWriter results = new XmlTextWriter(output);
		_xslCompiledTransform.Transform(input, argumentList, results, null);
	}
}
