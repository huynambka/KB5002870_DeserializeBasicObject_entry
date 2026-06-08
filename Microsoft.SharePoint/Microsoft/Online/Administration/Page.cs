using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A2 RID: 1442
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "Page", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum Page
	{
		// Token: 0x040023B8 RID: 9144
		[EnumMember]
		First,
		// Token: 0x040023B9 RID: 9145
		[EnumMember]
		Next,
		// Token: 0x040023BA RID: 9146
		[EnumMember]
		Previous,
		// Token: 0x040023BB RID: 9147
		[EnumMember]
		Last
	}
}
