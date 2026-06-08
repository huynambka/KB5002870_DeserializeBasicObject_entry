using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000499 RID: 1177
	[DataContract(Name = "GetRoleResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class GetRoleResponse : Response
	{
		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x001F6597 File Offset: 0x001F4797
		// (set) Token: 0x06003160 RID: 12640 RVA: 0x001F659F File Offset: 0x001F479F
		[DataMember]
		public Role ReturnValue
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

		// Token: 0x0400225B RID: 8795
		private Role ReturnValueField;
	}
}
