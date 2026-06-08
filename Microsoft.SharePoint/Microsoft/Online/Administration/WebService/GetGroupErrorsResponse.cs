using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000494 RID: 1172
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetGroupErrorsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetGroupErrorsResponse : Response
	{
		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06003150 RID: 12624 RVA: 0x001F651A File Offset: 0x001F471A
		// (set) Token: 0x06003151 RID: 12625 RVA: 0x001F6522 File Offset: 0x001F4722
		[DataMember]
		public ValidationError[] ReturnValue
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

		// Token: 0x04002256 RID: 8790
		private ValidationError[] ReturnValueField;
	}
}
