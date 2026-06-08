using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EC5 RID: 3781
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum BodyTypeResponseType
	{
		// Token: 0x04005A13 RID: 23059
		Best,
		// Token: 0x04005A14 RID: 23060
		HTML,
		// Token: 0x04005A15 RID: 23061
		Text
	}
}
