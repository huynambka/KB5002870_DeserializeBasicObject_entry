using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003CA RID: 970
	[DataContract(Name = "AddServicePrincipalCredentialsBySpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddServicePrincipalCredentialsBySpnRequest : Request
	{
		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06002DEC RID: 11756 RVA: 0x001F48AD File Offset: 0x001F2AAD
		// (set) Token: 0x06002DED RID: 11757 RVA: 0x001F48B5 File Offset: 0x001F2AB5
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

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06002DEE RID: 11758 RVA: 0x001F48BE File Offset: 0x001F2ABE
		// (set) Token: 0x06002DEF RID: 11759 RVA: 0x001F48C6 File Offset: 0x001F2AC6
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

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06002DF0 RID: 11760 RVA: 0x001F48CF File Offset: 0x001F2ACF
		// (set) Token: 0x06002DF1 RID: 11761 RVA: 0x001F48D7 File Offset: 0x001F2AD7
		[DataMember]
		public string ServicePrincipalName
		{
			get
			{
				return this.ServicePrincipalNameField;
			}
			set
			{
				this.ServicePrincipalNameField = value;
			}
		}

		// Token: 0x04002109 RID: 8457
		private ServicePrincipalCredential[] CredentialsField;

		// Token: 0x0400210A RID: 8458
		private bool? MsodsAsKeyStoreField;

		// Token: 0x0400210B RID: 8459
		private string ServicePrincipalNameField;
	}
}
