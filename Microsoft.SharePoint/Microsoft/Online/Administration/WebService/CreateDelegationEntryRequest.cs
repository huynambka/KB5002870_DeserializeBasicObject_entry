using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003DC RID: 988
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "CreateDelegationEntryRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class CreateDelegationEntryRequest : Request
	{
		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06002E3E RID: 11838 RVA: 0x001F4B5D File Offset: 0x001F2D5D
		// (set) Token: 0x06002E3F RID: 11839 RVA: 0x001F4B65 File Offset: 0x001F2D65
		[DataMember]
		public DelegationEntry DelegationEntry
		{
			get
			{
				return this.DelegationEntryField;
			}
			set
			{
				this.DelegationEntryField = value;
			}
		}

		// Token: 0x04002129 RID: 8489
		private DelegationEntry DelegationEntryField;
	}
}
