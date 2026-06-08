using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200048D RID: 1165
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetGroupResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetGroupResponse : Response
	{
		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x0600313B RID: 12603 RVA: 0x001F646B File Offset: 0x001F466B
		// (set) Token: 0x0600313C RID: 12604 RVA: 0x001F6473 File Offset: 0x001F4673
		[DataMember]
		public Group ReturnValue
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

		// Token: 0x0400224F RID: 8783
		private Group ReturnValueField;
	}
}
