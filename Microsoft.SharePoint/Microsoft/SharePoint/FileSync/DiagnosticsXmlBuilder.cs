using System;
using System.Xml;
using Cobalt.PerformanceTracing;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003430 RID: 13360
	internal class DiagnosticsXmlBuilder : XmlBuilderBase<PerformanceTrace>
	{
		// Token: 0x1700A09E RID: 41118
		// (get) Token: 0x0601F2B9 RID: 127673 RVA: 0x00AB874F File Offset: 0x00AB694F
		// (set) Token: 0x0601F2BA RID: 127674 RVA: 0x00AB8757 File Offset: 0x00AB6957
		private XmlDocument XmlDoc { get; set; }

		// Token: 0x0601F2BB RID: 127675 RVA: 0x00AB8760 File Offset: 0x00AB6960
		internal DiagnosticsXmlBuilder()
		{
			this.XmlDoc = new XmlDocument();
		}

		// Token: 0x0601F2BC RID: 127676 RVA: 0x00AB8773 File Offset: 0x00AB6973
		protected override XmlDocument BuildXml(PerformanceTrace performanceTrace)
		{
			SyncUtils.LoadXmlDoc(this.XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><Document></Document>");
			if (performanceTrace != null)
			{
				XmlBuilderCommon.AddPerformanceTraceElement(this.XmlDoc.DocumentElement, performanceTrace);
			}
			return this.XmlDoc;
		}

		// Token: 0x04019A74 RID: 105076
		private const string XmlDocumentTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Document></Document>";
	}
}
