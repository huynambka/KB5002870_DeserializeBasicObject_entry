using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000411 RID: 1041
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetUserByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetUserByUpnRequest : Request
	{
		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06002F3B RID: 12091 RVA: 0x001F53A9 File Offset: 0x001F35A9
		// (set) Token: 0x06002F3C RID: 12092 RVA: 0x001F53B1 File Offset: 0x001F35B1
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

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06002F3D RID: 12093 RVA: 0x001F53BA File Offset: 0x001F35BA
		// (set) Token: 0x06002F3E RID: 12094 RVA: 0x001F53C2 File Offset: 0x001F35C2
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

		// Token: 0x0400218D RID: 8589
		private bool? ReturnDeletedUsersField;

		// Token: 0x0400218E RID: 8590
		private string UserPrincipalNameField;
	}
}
