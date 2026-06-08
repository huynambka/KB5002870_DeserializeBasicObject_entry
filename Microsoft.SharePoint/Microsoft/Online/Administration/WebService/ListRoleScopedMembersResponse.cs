using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A4 RID: 1188
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListRoleScopedMembersResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ListRoleScopedMembersResponse : Response
	{
		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06003180 RID: 12672 RVA: 0x001F66AA File Offset: 0x001F48AA
		// (set) Token: 0x06003181 RID: 12673 RVA: 0x001F66B2 File Offset: 0x001F48B2
		[DataMember]
		public ListRoleScopedMemberResults ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x04002266 RID: 8806
		private ListRoleScopedMemberResults ReturnValueField;
	}
}
