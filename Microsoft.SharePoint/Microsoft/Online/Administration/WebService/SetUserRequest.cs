using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200040A RID: 1034
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "SetUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class SetUserRequest : Request
	{
		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06002F08 RID: 12040 RVA: 0x001F51FB File Offset: 0x001F33FB
		// (set) Token: 0x06002F09 RID: 12041 RVA: 0x001F5203 File Offset: 0x001F3403
		[DataMember]
		public User User
		{
			get
			{
				return this.UserField;
			}
			set
			{
				this.UserField = value;
			}
		}

		// Token: 0x04002177 RID: 8567
		private User UserField;
	}
}
