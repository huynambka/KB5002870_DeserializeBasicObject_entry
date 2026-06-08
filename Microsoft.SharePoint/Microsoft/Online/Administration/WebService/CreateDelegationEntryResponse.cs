using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000488 RID: 1160
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "CreateDelegationEntryResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class CreateDelegationEntryResponse : Response
	{
		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x0600312C RID: 12588 RVA: 0x001F63EE File Offset: 0x001F45EE
		// (set) Token: 0x0600312D RID: 12589 RVA: 0x001F63F6 File Offset: 0x001F45F6
		[DataMember]
		public DelegationEntry ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x0400224A RID: 8778
		private DelegationEntry ReturnValueField;
	}
}
