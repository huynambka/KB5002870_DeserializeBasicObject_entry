using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200043E RID: 1086
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "NavigateAdministrativeUnitMemberResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigateAdministrativeUnitMemberResultsRequest : Request
	{
		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x001F5AA5 File Offset: 0x001F3CA5
		// (set) Token: 0x06003011 RID: 12305 RVA: 0x001F5AAD File Offset: 0x001F3CAD
		[DataMember]
		public byte[] ListContext
		{
			get
			{
				return this.ListContextField;
			}
			set
			{
				this.ListContextField = value;
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x001F5AB6 File Offset: 0x001F3CB6
		// (set) Token: 0x06003013 RID: 12307 RVA: 0x001F5ABE File Offset: 0x001F3CBE
		[DataMember]
		public Page PageToNavigate
		{
			get
			{
				return this.PageToNavigateField;
			}
			set
			{
				this.PageToNavigateField = value;
			}
		}

		// Token: 0x040021E1 RID: 8673
		private byte[] ListContextField;

		// Token: 0x040021E2 RID: 8674
		private Page PageToNavigateField;
	}
}
