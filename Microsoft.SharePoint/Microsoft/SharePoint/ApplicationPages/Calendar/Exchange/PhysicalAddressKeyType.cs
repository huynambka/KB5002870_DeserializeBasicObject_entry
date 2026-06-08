using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DEF RID: 3567
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum PhysicalAddressKeyType
	{
		// Token: 0x04005682 RID: 22146
		Business,
		// Token: 0x04005683 RID: 22147
		Home,
		// Token: 0x04005684 RID: 22148
		Other
	}
}
