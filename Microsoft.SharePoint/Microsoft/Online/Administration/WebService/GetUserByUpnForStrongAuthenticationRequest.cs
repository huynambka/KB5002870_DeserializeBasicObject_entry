using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000412 RID: 1042
	[DebuggerStepThrough]
	[DataContract(Name = "GetUserByUpnForStrongAuthenticationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserByUpnForStrongAuthenticationRequest : Request
	{
		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06002F40 RID: 12096 RVA: 0x001F53D3 File Offset: 0x001F35D3
		// (set) Token: 0x06002F41 RID: 12097 RVA: 0x001F53DB File Offset: 0x001F35DB
		[DataMember]
		public bool? ReturnDeletedUsers
		{
			get
			{
				return this.ReturnDeletedUsersField;
			}
			set
			{
				this.ReturnDeletedUsersField = value;
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06002F42 RID: 12098 RVA: 0x001F53E4 File Offset: 0x001F35E4
		// (set) Token: 0x06002F43 RID: 12099 RVA: 0x001F53EC File Offset: 0x001F35EC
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

		// Token: 0x0400218F RID: 8591
		private bool? ReturnDeletedUsersField;

		// Token: 0x04002190 RID: 8592
		private string UserPrincipalNameField;
	}
}
