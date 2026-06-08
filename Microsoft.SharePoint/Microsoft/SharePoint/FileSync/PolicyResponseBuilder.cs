using System;
using System.IO;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003417 RID: 13335
	internal class PolicyResponseBuilder : SyncResponseBuilderBase<SyncPolicy>
	{
		// Token: 0x0601F218 RID: 127512 RVA: 0x00AB58F8 File Offset: 0x00AB3AF8
		protected override Stream GetResponseContentStream(SyncPolicy responseData)
		{
			Stream stream = null;
			if (responseData != null)
			{
				IXmlBuilder<SyncPolicy> xmlBuilder = new PolicyXmlBuilder();
				stream = xmlBuilder.BuildXmlStream(responseData);
			}
			return stream;
		}

		// Token: 0x0601F219 RID: 127513 RVA: 0x00AB5919 File Offset: 0x00AB3B19
		protected override string GetContentType()
		{
			return "Application/Xml";
		}
	}
}
