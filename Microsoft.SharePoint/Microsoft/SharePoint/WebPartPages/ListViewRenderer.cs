using System;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DC4 RID: 11716
	internal class ListViewRenderer : Control
	{
		// Token: 0x0601C696 RID: 116374 RVA: 0x009B1F1B File Offset: 0x009B011B
		public ListViewRenderer(XslCompiledTransform xslcompiled, XsltArgumentList xslArgs, XPathNavigator dataNavigator)
		{
			this.m_xslCompiledTransform = xslcompiled;
			this.m_xsltArgumentList = xslArgs;
			this.m_dataNavigator = dataNavigator;
		}

		// Token: 0x0601C697 RID: 116375 RVA: 0x009B1F38 File Offset: 0x009B0138
		protected override void Render(HtmlTextWriter output)
		{
			using (new SPMonitoredScope("Xslt Transform", 1000U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				XmlWriterSettings xmlWriterSettings = this.m_xslCompiledTransform.OutputSettings.Clone();
				xmlWriterSettings.CheckCharacters = false;
				if (DataFormWebPart.doNotEscapeUriAttributesSetter != null)
				{
					DataFormWebPart.doNotEscapeUriAttributesSetter(xmlWriterSettings, true);
				}
				this.m_xslCompiledTransform.Transform(this.m_dataNavigator, this.m_xsltArgumentList, XmlWriter.Create(output, xmlWriterSettings), null);
			}
		}

		// Token: 0x040179F8 RID: 96760
		private XslCompiledTransform m_xslCompiledTransform;

		// Token: 0x040179F9 RID: 96761
		private XsltArgumentList m_xsltArgumentList;

		// Token: 0x040179FA RID: 96762
		private XPathNavigator m_dataNavigator;
	}
}
