using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200048B RID: 1163
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddGroupResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class AddGroupResponse : Response
	{
		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06003135 RID: 12597 RVA: 0x001F6439 File Offset: 0x001F4639
		// (set) Token: 0x06003136 RID: 12598 RVA: 0x001F6441 File Offset: 0x001F4641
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

		// Token: 0x0400224D RID: 8781
		private Group ReturnValueField;
	}
}
