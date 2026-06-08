using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F00 RID: 3840
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum DisposalType
	{
		// Token: 0x04005A8F RID: 23183
		HardDelete,
		// Token: 0x04005A90 RID: 23184
		SoftDelete,
		// Token: 0x04005A91 RID: 23185
		MoveToDeletedItems
	}
}
