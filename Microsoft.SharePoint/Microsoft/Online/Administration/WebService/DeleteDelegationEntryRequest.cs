using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003DD RID: 989
	[DebuggerStepThrough]
	[DataContract(Name = "DeleteDelegationEntryRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DeleteDelegationEntryRequest : Request
	{
		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x06002E41 RID: 11841 RVA: 0x001F4B76 File Offset: 0x001F2D76
		// (set) Token: 0x06002E42 RID: 11842 RVA: 0x001F4B7E File Offset: 0x001F2D7E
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

		// Token: 0x0400212A RID: 8490
		private DelegationEntry DelegationEntryField;
	}
}
