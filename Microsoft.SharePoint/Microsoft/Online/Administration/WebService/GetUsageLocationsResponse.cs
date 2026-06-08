using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000497 RID: 1175
	[DataContract(Name = "GetUsageLocationsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUsageLocationsResponse : Response
	{
		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003159 RID: 12633 RVA: 0x001F6565 File Offset: 0x001F4765
		// (set) Token: 0x0600315A RID: 12634 RVA: 0x001F656D File Offset: 0x001F476D
		[DataMember]
		public string[] ReturnValue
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

		// Token: 0x04002259 RID: 8793
		private string[] ReturnValueField;
	}
}
