using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D5 RID: 981
	[DataContract(Name = "RemoveServicePrincipalCredentialsByAppPrincipalIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class RemoveServicePrincipalCredentialsByAppPrincipalIdRequest : Request
	{
		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06002E1D RID: 11805 RVA: 0x001F4A48 File Offset: 0x001F2C48
		// (set) Token: 0x06002E1E RID: 11806 RVA: 0x001F4A50 File Offset: 0x001F2C50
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

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x001F4A59 File Offset: 0x001F2C59
		// (set) Token: 0x06002E20 RID: 11808 RVA: 0x001F4A61 File Offset: 0x001F2C61
		[DataMember]
		public Guid[] KeyIds
		{
			get
			{
				return this.KeyIdsField;
			}
			set
			{
				this.KeyIdsField = value;
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06002E21 RID: 11809 RVA: 0x001F4A6A File Offset: 0x001F2C6A
		// (set) Token: 0x06002E22 RID: 11810 RVA: 0x001F4A72 File Offset: 0x001F2C72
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

		// Token: 0x0400211C RID: 8476
		private Guid AppPrincipalIdField;

		// Token: 0x0400211D RID: 8477
		private Guid[] KeyIdsField;

		// Token: 0x0400211E RID: 8478
		private bool? MsodsAsKeyStoreField;
	}
}
