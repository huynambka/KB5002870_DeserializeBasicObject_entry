using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E2 RID: 994
	[DataContract(Name = "RemoveKeysRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveKeysRequest : Request
	{
		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06002E54 RID: 11860 RVA: 0x001F4C15 File Offset: 0x001F2E15
		// (set) Token: 0x06002E55 RID: 11861 RVA: 0x001F4C1D File Offset: 0x001F2E1D
		[DataMember]
		public Guid KeyGroupId
		{
			get
			{
				return this.KeyGroupIdField;
			}
			set
			{
				this.KeyGroupIdField = value;
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06002E56 RID: 11862 RVA: 0x001F4C26 File Offset: 0x001F2E26
		// (set) Token: 0x06002E57 RID: 11863 RVA: 0x001F4C2E File Offset: 0x001F2E2E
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

		// Token: 0x04002131 RID: 8497
		private Guid KeyGroupIdField;

		// Token: 0x04002132 RID: 8498
		private Guid[] KeyIdsField;
	}
}
