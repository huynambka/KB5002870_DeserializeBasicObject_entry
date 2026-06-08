using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000495 RID: 1173
	[DebuggerStepThrough]
	[DataContract(Name = "GetGroupMembershipForPrincipalResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetGroupMembershipForPrincipalResponse : Response
	{
		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06003153 RID: 12627 RVA: 0x001F6533 File Offset: 0x001F4733
		// (set) Token: 0x06003154 RID: 12628 RVA: 0x001F653B File Offset: 0x001F473B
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

		// Token: 0x04002257 RID: 8791
		private Guid[] ReturnValueField;
	}
}
