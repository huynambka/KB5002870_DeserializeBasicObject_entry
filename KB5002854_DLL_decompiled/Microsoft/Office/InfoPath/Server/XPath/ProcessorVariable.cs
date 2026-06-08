using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.XPath;

internal sealed class ProcessorVariable : IXsltContextVariable
{
	public bool IsLocal => false;

	public bool IsParam => false;

	public XPathResultType VariableType => XPathResultType.Any;

	public object Evaluate(XsltContext xsltContext)
	{
		return string.Empty;
	}
}
