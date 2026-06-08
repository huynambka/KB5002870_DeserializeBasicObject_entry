using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200048C RID: 1164
	[DebuggerStepThrough]
	[DataContract(Name = "AddWellKnownGroupResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddWellKnownGroupResponse : Response
	{
		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06003138 RID: 12600 RVA: 0x001F6452 File Offset: 0x001F4652
		// (set) Token: 0x06003139 RID: 12601 RVA: 0x001F645A File Offset: 0x001F465A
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

		// Token: 0x0400224E RID: 8782
		private Group ReturnValueField;
	}
}
