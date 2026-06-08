using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E8 RID: 1256
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListContactsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ListContactsResponse : Response
	{
		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x0600326E RID: 12910 RVA: 0x001F6E6F File Offset: 0x001F506F
		// (set) Token: 0x0600326F RID: 12911 RVA: 0x001F6E77 File Offset: 0x001F5077
		[DataMember]
		public ListContactResults ReturnValue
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

		// Token: 0x040022BB RID: 8891
		private ListContactResults ReturnValueField;
	}
}
