using System.Xml;
using System.Xml.Schema;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class XmlSchemaExceptionLineInfo : IXmlLineInfo
{
	private XmlSchemaException _exception;

	public int LineNumber => _exception.LineNumber;

	public int LinePosition => _exception.LinePosition;

	internal XmlSchemaExceptionLineInfo(XmlSchemaException exception)
	{
		_exception = exception;
	}

	public bool HasLineInfo()
	{
		return _exception != null;
	}
}
