using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DF2 RID: 3570
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum ContactSourceType
	{
		// Token: 0x0400569C RID: 22172
		ActiveDirectory,
		// Token: 0x0400569D RID: 22173
		Store
	}
}
