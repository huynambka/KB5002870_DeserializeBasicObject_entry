using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004FA RID: 1274
	[DataContract(Name = "UserIdentityHeader", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class UserIdentityHeader : IExtensibleDataObject
	{
		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x060032A8 RID: 12968 RVA: 0x001F7053 File Offset: 0x001F5253
		// (set) Token: 0x060032A9 RID: 12969 RVA: 0x001F705B File Offset: 0x001F525B
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x060032AA RID: 12970 RVA: 0x001F7064 File Offset: 0x001F5264
		// (set) Token: 0x060032AB RID: 12971 RVA: 0x001F706C File Offset: 0x001F526C
		[DataMember]
		public string BearerToken
		{
			get
			{
				return this.BearerTokenField;
			}
			set
			{
				this.BearerTokenField = value;
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x060032AC RID: 12972 RVA: 0x001F7075 File Offset: 0x001F5275
		// (set) Token: 0x060032AD RID: 12973 RVA: 0x001F707D File Offset: 0x001F527D
		[DataMember]
		public string LiveToken
		{
			get
			{
				return this.LiveTokenField;
			}
			set
			{
				this.LiveTokenField = value;
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x060032AE RID: 12974 RVA: 0x001F7086 File Offset: 0x001F5286
		// (set) Token: 0x060032AF RID: 12975 RVA: 0x001F708E File Offset: 0x001F528E
		[DataMember]
		public string UserConsumerPuid
		{
			get
			{
				return this.UserConsumerPuidField;
			}
			set
			{
				this.UserConsumerPuidField = value;
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x060032B0 RID: 12976 RVA: 0x001F7097 File Offset: 0x001F5297
		// (set) Token: 0x060032B1 RID: 12977 RVA: 0x001F709F File Offset: 0x001F529F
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

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x060032B2 RID: 12978 RVA: 0x001F70A8 File Offset: 0x001F52A8
		// (set) Token: 0x060032B3 RID: 12979 RVA: 0x001F70B0 File Offset: 0x001F52B0
		[DataMember]
		public string UserPuid
		{
			get
			{
				return this.UserPuidField;
			}
			set
			{
				this.UserPuidField = value;
			}
		}

		// Token: 0x040022CF RID: 8911
		private ExtensionDataObject extensionDataField;

		// Token: 0x040022D0 RID: 8912
		private string BearerTokenField;

		// Token: 0x040022D1 RID: 8913
		private string LiveTokenField;

		// Token: 0x040022D2 RID: 8914
		private string UserConsumerPuidField;

		// Token: 0x040022D3 RID: 8915
		private string UserPrincipalNameField;

		// Token: 0x040022D4 RID: 8916
		private string UserPuidField;
	}
}
