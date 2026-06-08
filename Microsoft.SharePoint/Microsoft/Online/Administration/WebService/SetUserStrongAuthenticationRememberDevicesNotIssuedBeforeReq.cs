using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C0 RID: 960
	[DataContract(Name = "SetUserStrongAuthenticationRememberDevicesNotIssuedBeforeRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetUserStrongAuthenticationRememberDevicesNotIssuedBeforeRequest : Request
	{
		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06002DBC RID: 11708 RVA: 0x001F471A File Offset: 0x001F291A
		// (set) Token: 0x06002DBD RID: 11709 RVA: 0x001F4722 File Offset: 0x001F2922
		[DataMember]
		public DateTime Timestamp
		{
			get
			{
				return this.TimestampField;
			}
			set
			{
				this.TimestampField = value;
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x06002DBE RID: 11710 RVA: 0x001F472B File Offset: 0x001F292B
		// (set) Token: 0x06002DBF RID: 11711 RVA: 0x001F4733 File Offset: 0x001F2933
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x040020F6 RID: 8438
		private DateTime TimestampField;

		// Token: 0x040020F7 RID: 8439
		private string UserPrincipalNameField;
	}
}
