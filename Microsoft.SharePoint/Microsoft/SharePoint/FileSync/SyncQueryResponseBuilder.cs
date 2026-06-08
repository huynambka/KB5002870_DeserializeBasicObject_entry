using System;
using System.IO;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003418 RID: 13336
	internal abstract class SyncQueryResponseBuilder : SyncResponseBuilderBase<SyncQueryResults>
	{
		// Token: 0x0601F21B RID: 127515 RVA: 0x00AB5928 File Offset: 0x00AB3B28
		protected override Stream GetResponseContentStream(SyncQueryResults responseData)
		{
			Stream stream = null;
			if (responseData != null)
			{
				IXmlBuilder<SyncQueryResults> xmlBuilder = new SyncXmlBuilder();
				stream = xmlBuilder.BuildXmlStream(responseData);
			}
			return stream;
		}
	}
}
