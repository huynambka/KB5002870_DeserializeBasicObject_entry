using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C9 RID: 969
	[DataContract(Name = "AddServicePrincipalCredentialsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddServicePrincipalCredentialsRequest : Request
	{
		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06002DE5 RID: 11749 RVA: 0x001F4872 File Offset: 0x001F2A72
		// (set) Token: 0x06002DE6 RID: 11750 RVA: 0x001F487A File Offset: 0x001F2A7A
		[DataMember]
		public ServicePrincipalCredential[] Credentials
		{
			get
			{
				return this.CredentialsField;
			}
			set
			{
				this.CredentialsField = value;
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06002DE7 RID: 11751 RVA: 0x001F4883 File Offset: 0x001F2A83
		// (set) Token: 0x06002DE8 RID: 11752 RVA: 0x001F488B File Offset: 0x001F2A8B
		[DataMember]
		public bool? MsodsAsKeyStore
		{
			get
			{
				return this.MsodsAsKeyStoreField;
			}
			set
			{
				this.MsodsAsKeyStoreField = value;
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06002DE9 RID: 11753 RVA: 0x001F4894 File Offset: 0x001F2A94
		// (set) Token: 0x06002DEA RID: 11754 RVA: 0x001F489C File Offset: 0x001F2A9C
		[DataMember]
		public Guid ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x04002106 RID: 8454
		private ServicePrincipalCredential[] CredentialsField;

		// Token: 0x04002107 RID: 8455
		private bool? MsodsAsKeyStoreField;

		// Token: 0x04002108 RID: 8456
		private Guid ObjectIdField;
	}
}
