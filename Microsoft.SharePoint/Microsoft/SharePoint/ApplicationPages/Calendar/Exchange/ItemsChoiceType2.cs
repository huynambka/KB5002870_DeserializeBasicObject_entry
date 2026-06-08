using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E38 RID: 3640
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IncludeInSchema = false)]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum ItemsChoiceType2
	{
		// Token: 0x04005874 RID: 22644
		Create,
		// Token: 0x04005875 RID: 22645
		Delete,
		// Token: 0x04005876 RID: 22646
		ReadFlagChange,
		// Token: 0x04005877 RID: 22647
		Update
	}
}
