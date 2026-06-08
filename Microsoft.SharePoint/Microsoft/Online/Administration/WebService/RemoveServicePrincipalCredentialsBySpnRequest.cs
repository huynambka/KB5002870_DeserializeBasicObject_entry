using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D4 RID: 980
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RemoveServicePrincipalCredentialsBySpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RemoveServicePrincipalCredentialsBySpnRequest : Request
	{
		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06002E16 RID: 11798 RVA: 0x001F4A0D File Offset: 0x001F2C0D
		// (set) Token: 0x06002E17 RID: 11799 RVA: 0x001F4A15 File Offset: 0x001F2C15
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

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06002E18 RID: 11800 RVA: 0x001F4A1E File Offset: 0x001F2C1E
		// (set) Token: 0x06002E19 RID: 11801 RVA: 0x001F4A26 File Offset: 0x001F2C26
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

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x001F4A2F File Offset: 0x001F2C2F
		// (set) Token: 0x06002E1B RID: 11803 RVA: 0x001F4A37 File Offset: 0x001F2C37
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

		// Token: 0x04002119 RID: 8473
		private Guid[] KeyIdsField;

		// Token: 0x0400211A RID: 8474
		private bool? MsodsAsKeyStoreField;

		// Token: 0x0400211B RID: 8475
		private string ServicePrincipalNameField;
	}
}
