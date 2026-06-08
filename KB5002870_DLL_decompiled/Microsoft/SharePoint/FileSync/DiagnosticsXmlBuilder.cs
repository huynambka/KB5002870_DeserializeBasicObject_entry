using System.Xml;
using Cobalt.PerformanceTracing;

namespace Microsoft.SharePoint.FileSync;

internal class DiagnosticsXmlBuilder : XmlBuilderBase<PerformanceTrace>
{
	private const string XmlDocumentTemplate = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Document></Document>";

	private XmlDocument XmlDoc { get; set; }

	internal DiagnosticsXmlBuilder()
	{
		XmlDoc = new XmlDocument();
	}

	protected override XmlDocument BuildXml(PerformanceTrace performanceTrace)
	{
		SyncUtils.LoadXmlDoc(XmlDoc, "<?xml version=\"1.0\" encoding=\"utf-8\"?><Document></Document>");
		if (performanceTrace != null)
		{
			XmlBuilderCommon.AddPerformanceTraceElement(XmlDoc.DocumentElement, performanceTrace);
		}
		return XmlDoc;
	}
}
