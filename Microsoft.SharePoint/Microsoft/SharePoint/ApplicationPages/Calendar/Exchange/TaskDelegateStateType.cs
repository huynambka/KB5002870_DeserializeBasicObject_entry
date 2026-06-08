using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E16 RID: 3606
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum TaskDelegateStateType
	{
		// Token: 0x04005764 RID: 22372
		NoMatch,
		// Token: 0x04005765 RID: 22373
		OwnNew,
		// Token: 0x04005766 RID: 22374
		Owned,
		// Token: 0x04005767 RID: 22375
		Accepted,
		// Token: 0x04005768 RID: 22376
		Declined,
		// Token: 0x04005769 RID: 22377
		Max
	}
}
