using System;
using System.IO;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003428 RID: 13352
	internal class CollabVectorClockReponseBuilder : SyncResponseBuilderBase<CollabVectorClockResult>
	{
		// Token: 0x0601F27F RID: 127615 RVA: 0x00AB6C1C File Offset: 0x00AB4E1C
		protected override Stream GetResponseContentStream(CollabVectorClockResult responseData)
		{
			Stream stream = null;
			if (responseData != null)
			{
				IXmlBuilder<CollabVectorClockResult> xmlBuilder = new CollabVectorClockXmlBuilder();
				stream = xmlBuilder.BuildXmlStream(responseData);
			}
			return stream;
		}

		// Token: 0x0601F280 RID: 127616 RVA: 0x00AB6C3D File Offset: 0x00AB4E3D
		protected override string GetContentType()
		{
			return "Application/Xml";
		}
	}
}
