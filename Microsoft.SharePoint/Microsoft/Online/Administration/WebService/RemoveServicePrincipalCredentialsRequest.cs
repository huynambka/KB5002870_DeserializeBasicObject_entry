using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D3 RID: 979
	[DebuggerStepThrough]
	[DataContract(Name = "RemoveServicePrincipalCredentialsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveServicePrincipalCredentialsRequest : Request
	{
		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06002E0F RID: 11791 RVA: 0x001F49D2 File Offset: 0x001F2BD2
		// (set) Token: 0x06002E10 RID: 11792 RVA: 0x001F49DA File Offset: 0x001F2BDA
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

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06002E11 RID: 11793 RVA: 0x001F49E3 File Offset: 0x001F2BE3
		// (set) Token: 0x06002E12 RID: 11794 RVA: 0x001F49EB File Offset: 0x001F2BEB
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

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06002E13 RID: 11795 RVA: 0x001F49F4 File Offset: 0x001F2BF4
		// (set) Token: 0x06002E14 RID: 11796 RVA: 0x001F49FC File Offset: 0x001F2BFC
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

		// Token: 0x04002116 RID: 8470
		private Guid[] KeyIdsField;

		// Token: 0x04002117 RID: 8471
		private bool? MsodsAsKeyStoreField;

		// Token: 0x04002118 RID: 8472
		private Guid ObjectIdField;
	}
}
