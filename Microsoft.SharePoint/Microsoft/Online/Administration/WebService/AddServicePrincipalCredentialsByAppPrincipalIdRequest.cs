using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003CB RID: 971
	[DataContract(Name = "AddServicePrincipalCredentialsByAppPrincipalIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddServicePrincipalCredentialsByAppPrincipalIdRequest : Request
	{
		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06002DF3 RID: 11763 RVA: 0x001F48E8 File Offset: 0x001F2AE8
		// (set) Token: 0x06002DF4 RID: 11764 RVA: 0x001F48F0 File Offset: 0x001F2AF0
		[DataMember]
		public Guid AppPrincipalId
		{
			get
			{
				return this.AppPrincipalIdField;
			}
			set
			{
				this.AppPrincipalIdField = value;
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06002DF5 RID: 11765 RVA: 0x001F48F9 File Offset: 0x001F2AF9
		// (set) Token: 0x06002DF6 RID: 11766 RVA: 0x001F4901 File Offset: 0x001F2B01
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

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x06002DF7 RID: 11767 RVA: 0x001F490A File Offset: 0x001F2B0A
		// (set) Token: 0x06002DF8 RID: 11768 RVA: 0x001F4912 File Offset: 0x001F2B12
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

		// Token: 0x0400210C RID: 8460
		private Guid AppPrincipalIdField;

		// Token: 0x0400210D RID: 8461
		private ServicePrincipalCredential[] CredentialsField;

		// Token: 0x0400210E RID: 8462
		private bool? MsodsAsKeyStoreField;
	}
}
