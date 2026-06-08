using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A5 RID: 1189
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "NavigateRoleScopedMemberResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class NavigateRoleScopedMemberResultsResponse : Response
	{
		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06003183 RID: 12675 RVA: 0x001F66C3 File Offset: 0x001F48C3
		// (set) Token: 0x06003184 RID: 12676 RVA: 0x001F66CB File Offset: 0x001F48CB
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

		// Token: 0x04002267 RID: 8807
		private ListRoleScopedMemberResults ReturnValueField;
	}
}
