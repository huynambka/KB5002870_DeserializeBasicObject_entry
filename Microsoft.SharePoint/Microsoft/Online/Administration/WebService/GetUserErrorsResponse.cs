using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B9 RID: 1209
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetUserErrorsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetUserErrorsResponse : Response
	{
		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x060031BF RID: 12735 RVA: 0x001F68B7 File Offset: 0x001F4AB7
		// (set) Token: 0x060031C0 RID: 12736 RVA: 0x001F68BF File Offset: 0x001F4ABF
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

		// Token: 0x0400227B RID: 8827
		private ValidationError[] ReturnValueField;
	}
}
