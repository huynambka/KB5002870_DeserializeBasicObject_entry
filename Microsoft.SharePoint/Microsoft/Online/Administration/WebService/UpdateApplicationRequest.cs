using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000442 RID: 1090
	[DataContract(Name = "UpdateApplicationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class UpdateApplicationRequest : Request
	{
		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06003020 RID: 12320 RVA: 0x001F5B2B File Offset: 0x001F3D2B
		// (set) Token: 0x06003021 RID: 12321 RVA: 0x001F5B33 File Offset: 0x001F3D33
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

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06003022 RID: 12322 RVA: 0x001F5B3C File Offset: 0x001F3D3C
		// (set) Token: 0x06003023 RID: 12323 RVA: 0x001F5B44 File Offset: 0x001F3D44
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

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x001F5B4D File Offset: 0x001F3D4D
		// (set) Token: 0x06003025 RID: 12325 RVA: 0x001F5B55 File Offset: 0x001F3D55
		[DataMember]
		public Entitlement[] UpdatedEntitlements
		{
			get
			{
				return this.UpdatedEntitlementsField;
			}
			set
			{
				this.UpdatedEntitlementsField = value;
			}
		}

		// Token: 0x040021E7 RID: 8679
		private Application ApplicationField;

		// Token: 0x040021E8 RID: 8680
		private ServicePrincipalCredential[] ApplicationCredentialsField;

		// Token: 0x040021E9 RID: 8681
		private Entitlement[] UpdatedEntitlementsField;
	}
}
