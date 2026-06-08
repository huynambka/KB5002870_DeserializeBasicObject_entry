using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004C5 RID: 1221
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetMembershipForUserByNetIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetMembershipForUserByNetIdResponse : Response
	{
		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060031E3 RID: 12771 RVA: 0x001F69E3 File Offset: 0x001F4BE3
		// (set) Token: 0x060031E4 RID: 12772 RVA: 0x001F69EB File Offset: 0x001F4BEB
		[DataMember]
		public MembershipResults ReturnValue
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

		// Token: 0x04002287 RID: 8839
		private MembershipResults ReturnValueField;
	}
}
