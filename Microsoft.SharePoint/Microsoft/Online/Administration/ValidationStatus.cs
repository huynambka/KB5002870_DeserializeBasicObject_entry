using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A9 RID: 1449
	[DataContract(Name = "ValidationStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum ValidationStatus
	{
		// Token: 0x040023ED RID: 9197
		[EnumMember]
		NotAvailable,
		// Token: 0x040023EE RID: 9198
		[EnumMember]
		Healthy,
		// Token: 0x040023EF RID: 9199
		[EnumMember]
		Error
	}
}
