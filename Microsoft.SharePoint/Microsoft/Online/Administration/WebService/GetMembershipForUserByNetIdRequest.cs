using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200042F RID: 1071
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetMembershipForUserByNetIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetMembershipForUserByNetIdRequest : Request
	{
		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06002FCD RID: 12237 RVA: 0x001F5873 File Offset: 0x001F3A73
		// (set) Token: 0x06002FCE RID: 12238 RVA: 0x001F587B File Offset: 0x001F3A7B
		[DataMember]
		public string NetId
		{
			get
			{
				return this.NetIdField;
			}
			set
			{
				this.NetIdField = value;
			}
		}

		// Token: 0x040021C7 RID: 8647
		private string NetIdField;
	}
}
