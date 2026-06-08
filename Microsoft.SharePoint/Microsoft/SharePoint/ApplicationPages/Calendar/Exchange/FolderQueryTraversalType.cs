using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F0F RID: 3855
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum FolderQueryTraversalType
	{
		// Token: 0x04005AC1 RID: 23233
		Shallow,
		// Token: 0x04005AC2 RID: 23234
		Deep,
		// Token: 0x04005AC3 RID: 23235
		SoftDeleted
	}
}
