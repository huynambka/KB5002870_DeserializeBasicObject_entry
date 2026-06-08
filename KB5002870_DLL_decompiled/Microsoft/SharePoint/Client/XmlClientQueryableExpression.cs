using System;
using System.Xml;

namespace Microsoft.SharePoint.Client;

internal class XmlClientQueryableExpression : ClientQueryableExpression
{
	private XmlElement m_element;

	public XmlElement Element => m_element;

	public XmlClientQueryableExpression(XmlElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		m_element = element;
	}
}
