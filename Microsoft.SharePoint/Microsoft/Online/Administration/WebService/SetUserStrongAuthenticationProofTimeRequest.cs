using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003BF RID: 959
	[DataContract(Name = "SetUserStrongAuthenticationProofTimeRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetUserStrongAuthenticationProofTimeRequest : Request
	{
		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06002DB9 RID: 11705 RVA: 0x001F4701 File Offset: 0x001F2901
		// (set) Token: 0x06002DBA RID: 11706 RVA: 0x001F4709 File Offset: 0x001F2909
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

		// Token: 0x040020F5 RID: 8437
		private string UserPrincipalNameField;
	}
}
