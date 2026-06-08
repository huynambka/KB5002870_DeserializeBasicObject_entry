using System;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x0200121E RID: 4638
	internal class ScopedXmlWriter : ScopedObject<XmlWriter>
	{
		// Token: 0x0600B834 RID: 47156 RVA: 0x004AC7B3 File Offset: 0x004AA9B3
		public ScopedXmlWriter(XmlWriter writer, string streamIdentifier)
			: base(writer, new ScopedObject<XmlWriter>.WrappedObjectCloser(ScopedXmlWriter.Closer))
		{
			this.streamIdentifier = streamIdentifier;
		}

		// Token: 0x0600B835 RID: 47157 RVA: 0x004AC7D0 File Offset: 0x004AA9D0
		private static void Closer(XmlWriter writer, ScopedObject<XmlWriter> wrapper)
		{
			if (writer != null)
			{
				ScopedXmlWriter scopedXmlWriter = wrapper as ScopedXmlWriter;
				if (scopedXmlWriter != null)
				{
					ULS.SendTraceTag(894179U, ULSCat.msoulscat_WSS_SolutionExporter, ULSTraceLevel.Verbose, "Closing XmlWriter '{0}'.", new object[] { scopedXmlWriter.streamIdentifier });
				}
				writer.Flush();
				writer.Close();
			}
		}

		// Token: 0x04006CFB RID: 27899
		private string streamIdentifier;
	}
}
