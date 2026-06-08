using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F04 RID: 3844
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum ConflictResolutionType
	{
		// Token: 0x04005AA1 RID: 23201
		NeverOverwrite,
		// Token: 0x04005AA2 RID: 23202
		AutoResolve,
		// Token: 0x04005AA3 RID: 23203
		AlwaysOverwrite
	}
}
