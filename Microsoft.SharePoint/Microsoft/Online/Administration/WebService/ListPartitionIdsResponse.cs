using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000498 RID: 1176
	[DataContract(Name = "ListPartitionIdsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListPartitionIdsResponse : Response
	{
		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x0600315C RID: 12636 RVA: 0x001F657E File Offset: 0x001F477E
		// (set) Token: 0x0600315D RID: 12637 RVA: 0x001F6586 File Offset: 0x001F4786
		[DataMember]
		public int?[] ReturnValue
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

		// Token: 0x0400225A RID: 8794
		private int?[] ReturnValueField;
	}
}
