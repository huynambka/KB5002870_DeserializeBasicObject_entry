using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004ED RID: 1261
	[DebuggerStepThrough]
	[DataContract(Name = "AddDomainResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddDomainResponse : Response
	{
		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x0600327D RID: 12925 RVA: 0x001F6EEC File Offset: 0x001F50EC
		// (set) Token: 0x0600327E RID: 12926 RVA: 0x001F6EF4 File Offset: 0x001F50F4
		[DataMember]
		public Domain ReturnValue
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

		// Token: 0x040022C0 RID: 8896
		private Domain ReturnValueField;
	}
}
