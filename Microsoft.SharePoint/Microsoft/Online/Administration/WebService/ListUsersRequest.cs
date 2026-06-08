using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000415 RID: 1045
	[DataContract(Name = "ListUsersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListUsersRequest : Request
	{
		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06002F55 RID: 12117 RVA: 0x001F5484 File Offset: 0x001F3684
		// (set) Token: 0x06002F56 RID: 12118 RVA: 0x001F548C File Offset: 0x001F368C
		[DataMember]
		public UserSearchDefinition UserSearchDefinition
		{
			get
			{
				return this.UserSearchDefinitionField;
			}
			set
			{
				this.UserSearchDefinitionField = value;
			}
		}

		// Token: 0x04002198 RID: 8600
		private UserSearchDefinition UserSearchDefinitionField;
	}
}
