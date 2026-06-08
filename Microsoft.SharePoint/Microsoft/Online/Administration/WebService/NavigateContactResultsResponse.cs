using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004EB RID: 1259
	[DataContract(Name = "NavigateContactResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateContactResultsResponse : Response
	{
		// Token: 0x17000E55 RID: 3669
		// (get) Token: 0x06003277 RID: 12919 RVA: 0x001F6EBA File Offset: 0x001F50BA
		// (set) Token: 0x06003278 RID: 12920 RVA: 0x001F6EC2 File Offset: 0x001F50C2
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

		// Token: 0x040022BE RID: 8894
		private ListContactResults ReturnValueField;
	}
}
