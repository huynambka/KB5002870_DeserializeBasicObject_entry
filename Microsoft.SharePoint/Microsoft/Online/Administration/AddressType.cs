using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200059D RID: 1437
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddressType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum AddressType
	{
		// Token: 0x0400239F RID: 9119
		[EnumMember]
		Reply,
		// Token: 0x040023A0 RID: 9120
		[EnumMember]
		Realm,
		// Token: 0x040023A1 RID: 9121
		[EnumMember]
		Error,
		// Token: 0x040023A2 RID: 9122
		[EnumMember]
		Other,
		// Token: 0x040023A3 RID: 9123
		[EnumMember]
		SamlMetadata,
		// Token: 0x040023A4 RID: 9124
		[EnumMember]
		SamlLogout
	}
}
