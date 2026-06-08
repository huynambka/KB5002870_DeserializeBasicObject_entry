using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004EC RID: 1260
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetContactErrorsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetContactErrorsResponse : Response
	{
		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x0600327A RID: 12922 RVA: 0x001F6ED3 File Offset: 0x001F50D3
		// (set) Token: 0x0600327B RID: 12923 RVA: 0x001F6EDB File Offset: 0x001F50DB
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

		// Token: 0x040022BF RID: 8895
		private ValidationError[] ReturnValueField;
	}
}
