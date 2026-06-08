using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000491 RID: 1169
	[DataContract(Name = "NavigateGroupMemberResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class NavigateGroupMemberResultsResponse : Response
	{
		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06003147 RID: 12615 RVA: 0x001F64CF File Offset: 0x001F46CF
		// (set) Token: 0x06003148 RID: 12616 RVA: 0x001F64D7 File Offset: 0x001F46D7
		[DataMember]
		public ListGroupMemberResults ReturnValue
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

		// Token: 0x04002253 RID: 8787
		private ListGroupMemberResults ReturnValueField;
	}
}
