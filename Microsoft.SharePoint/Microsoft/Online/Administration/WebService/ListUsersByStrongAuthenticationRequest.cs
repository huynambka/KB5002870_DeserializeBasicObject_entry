using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000416 RID: 1046
	[DataContract(Name = "ListUsersByStrongAuthenticationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListUsersByStrongAuthenticationRequest : Request
	{
		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06002F58 RID: 12120 RVA: 0x001F549D File Offset: 0x001F369D
		// (set) Token: 0x06002F59 RID: 12121 RVA: 0x001F54A5 File Offset: 0x001F36A5
		[DataMember]
		public UserSearchByStrongAuthenticationDefinition UserSearchDefinition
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

		// Token: 0x04002199 RID: 8601
		private UserSearchByStrongAuthenticationDefinition UserSearchDefinitionField;
	}
}
