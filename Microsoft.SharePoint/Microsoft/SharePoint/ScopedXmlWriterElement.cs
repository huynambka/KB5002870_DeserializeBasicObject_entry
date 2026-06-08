using System;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001221 RID: 4641
	internal class ScopedXmlWriterElement : ScopedObjectUsage<XmlWriter>
	{
		// Token: 0x0600B83E RID: 47166 RVA: 0x004AC917 File Offset: 0x004AAB17
		public ScopedXmlWriterElement(XmlWriter writer, string prefix, string localName, string ns)
			: base(writer, new ScopedObjectUsage<XmlWriter>.UsageCloser(ScopedXmlWriterElement.Closer))
		{
			writer.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x0600B83F RID: 47167 RVA: 0x004AC938 File Offset: 0x004AAB38
		private static void Closer(XmlWriter writer, ScopedObjectUsage<XmlWriter> wrapper)
		{
			try
			{
				writer.WriteEndElement();
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendExceptionTag(17649876U, ULSCat.msoulscat_WSS_SolutionExporter, ex, "Error close out XMLWriter", new object[0]);
			}
		}
	}
}
