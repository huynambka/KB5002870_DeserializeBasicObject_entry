using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class ListViewRenderer : Control
{
	private XslCompiledTransform m_xslCompiledTransform;

	private XsltArgumentList m_xsltArgumentList;

	private XPathNavigator m_dataNavigator;

	public ListViewRenderer(XslCompiledTransform xslcompiled, XsltArgumentList xslArgs, XPathNavigator dataNavigator)
	{
		m_xslCompiledTransform = xslcompiled;
		m_xsltArgumentList = xslArgs;
		m_dataNavigator = dataNavigator;
	}

	protected override void Render(HtmlTextWriter output)
	{
		using (new SPMonitoredScope("Xslt Transform", 1000u, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			XmlWriterSettings xmlWriterSettings = m_xslCompiledTransform.OutputSettings.Clone();
			xmlWriterSettings.CheckCharacters = false;
			if (DataFormWebPart.doNotEscapeUriAttributesSetter != null)
			{
				DataFormWebPart.doNotEscapeUriAttributesSetter(xmlWriterSettings, arg2: true);
			}
			m_xslCompiledTransform.Transform(m_dataNavigator, m_xsltArgumentList, XmlWriter.Create(output, xmlWriterSettings), null);
		}
	}
}
