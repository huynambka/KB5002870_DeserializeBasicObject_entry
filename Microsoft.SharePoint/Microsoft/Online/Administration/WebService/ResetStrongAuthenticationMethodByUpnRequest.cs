using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000430 RID: 1072
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ResetStrongAuthenticationMethodByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ResetStrongAuthenticationMethodByUpnRequest : Request
	{
		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06002FD0 RID: 12240 RVA: 0x001F588C File Offset: 0x001F3A8C
		// (set) Token: 0x06002FD1 RID: 12241 RVA: 0x001F5894 File Offset: 0x001F3A94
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

		// Token: 0x040021C8 RID: 8648
		private string UserPrincipalNameField;
	}
}
