using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000490 RID: 1168
	[DataContract(Name = "ListGroupMembersResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListGroupMembersResponse : Response
	{
		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06003144 RID: 12612 RVA: 0x001F64B6 File Offset: 0x001F46B6
		// (set) Token: 0x06003145 RID: 12613 RVA: 0x001F64BE File Offset: 0x001F46BE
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

		// Token: 0x04002252 RID: 8786
		private ListGroupMemberResults ReturnValueField;
	}
}
