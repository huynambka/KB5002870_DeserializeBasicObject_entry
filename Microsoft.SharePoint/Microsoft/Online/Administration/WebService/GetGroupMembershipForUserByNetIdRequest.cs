using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200042D RID: 1069
	[DataContract(Name = "GetGroupMembershipForUserByNetIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetGroupMembershipForUserByNetIdRequest : Request
	{
		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06002FC5 RID: 12229 RVA: 0x001F5830 File Offset: 0x001F3A30
		// (set) Token: 0x06002FC6 RID: 12230 RVA: 0x001F5838 File Offset: 0x001F3A38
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

		// Token: 0x040021C4 RID: 8644
		private string NetIdField;
	}
}
