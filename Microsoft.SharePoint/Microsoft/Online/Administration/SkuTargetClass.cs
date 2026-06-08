using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C0 RID: 1472
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SkuTargetClass", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum SkuTargetClass
	{
		// Token: 0x0400250B RID: 9483
		[EnumMember]
		NotAvailable,
		// Token: 0x0400250C RID: 9484
		[EnumMember]
		User,
		// Token: 0x0400250D RID: 9485
		[EnumMember]
		Tenant
	}
}
