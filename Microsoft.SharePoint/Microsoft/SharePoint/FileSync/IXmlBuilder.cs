using System;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003429 RID: 13353
	internal interface IXmlBuilder<T>
	{
		// Token: 0x0601F282 RID: 127618
		Stream BuildXmlStream(T inputData);

		// Token: 0x0601F283 RID: 127619
		XmlDocument BuildXmlDocument(T inputData);
	}
}
