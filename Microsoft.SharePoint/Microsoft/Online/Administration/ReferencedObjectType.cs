using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F1 RID: 1521
	[DataContract(Name = "ReferencedObjectType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum ReferencedObjectType
	{
		// Token: 0x040025F1 RID: 9713
		[EnumMember]
		User,
		// Token: 0x040025F2 RID: 9714
		[EnumMember]
		Group,
		// Token: 0x040025F3 RID: 9715
		[EnumMember]
		Contact
	}
}
