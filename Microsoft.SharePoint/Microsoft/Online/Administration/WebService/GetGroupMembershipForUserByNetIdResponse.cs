using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C3 RID: 1219
	[DebuggerStepThrough]
	[DataContract(Name = "GetGroupMembershipForUserByNetIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetGroupMembershipForUserByNetIdResponse : Response
	{
		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060031DD RID: 12765 RVA: 0x001F69B1 File Offset: 0x001F4BB1
		// (set) Token: 0x060031DE RID: 12766 RVA: 0x001F69B9 File Offset: 0x001F4BB9
		[DataMember]
		public Guid[] ReturnValue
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

		// Token: 0x04002285 RID: 8837
		private Guid[] ReturnValueField;
	}
}
