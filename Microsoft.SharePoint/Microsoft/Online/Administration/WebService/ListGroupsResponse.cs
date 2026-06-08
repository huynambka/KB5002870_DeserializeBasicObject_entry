using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200048E RID: 1166
	[DataContract(Name = "ListGroupsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListGroupsResponse : Response
	{
		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x0600313E RID: 12606 RVA: 0x001F6484 File Offset: 0x001F4684
		// (set) Token: 0x0600313F RID: 12607 RVA: 0x001F648C File Offset: 0x001F468C
		[DataMember]
		public ListGroupResults ReturnValue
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

		// Token: 0x04002250 RID: 8784
		private ListGroupResults ReturnValueField;
	}
}
