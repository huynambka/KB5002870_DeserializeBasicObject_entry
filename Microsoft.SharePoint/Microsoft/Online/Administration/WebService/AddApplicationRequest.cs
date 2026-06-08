using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000441 RID: 1089
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddApplicationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class AddApplicationRequest : Request
	{
		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x0600301B RID: 12315 RVA: 0x001F5B01 File Offset: 0x001F3D01
		// (set) Token: 0x0600301C RID: 12316 RVA: 0x001F5B09 File Offset: 0x001F3D09
		[DataMember]
		public Application Application
		{
			get
			{
				return this.ApplicationField;
			}
			set
			{
				this.ApplicationField = value;
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x0600301D RID: 12317 RVA: 0x001F5B12 File Offset: 0x001F3D12
		// (set) Token: 0x0600301E RID: 12318 RVA: 0x001F5B1A File Offset: 0x001F3D1A
		[DataMember]
		public ServicePrincipalCredential[] ApplicationCredentials
		{
			get
			{
				return this.ApplicationCredentialsField;
			}
			set
			{
				this.ApplicationCredentialsField = value;
			}
		}

		// Token: 0x040021E5 RID: 8677
		private Application ApplicationField;

		// Token: 0x040021E6 RID: 8678
		private ServicePrincipalCredential[] ApplicationCredentialsField;
	}
}
