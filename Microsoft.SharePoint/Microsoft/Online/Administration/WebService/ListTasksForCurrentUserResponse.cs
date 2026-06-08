using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200049F RID: 1183
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListTasksForCurrentUserResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListTasksForCurrentUserResponse : Response
	{
		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06003171 RID: 12657 RVA: 0x001F662D File Offset: 0x001F482D
		// (set) Token: 0x06003172 RID: 12658 RVA: 0x001F6635 File Offset: 0x001F4835
		[DataMember]
		public MsolTask[] ReturnValue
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

		// Token: 0x04002261 RID: 8801
		private MsolTask[] ReturnValueField;
	}
}
