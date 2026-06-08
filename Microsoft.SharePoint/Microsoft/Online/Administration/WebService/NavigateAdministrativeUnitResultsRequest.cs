using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200043A RID: 1082
	[DataContract(Name = "NavigateAdministrativeUnitResultsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateAdministrativeUnitResultsRequest : Request
	{
		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06002FFE RID: 12286 RVA: 0x001F5A0E File Offset: 0x001F3C0E
		// (set) Token: 0x06002FFF RID: 12287 RVA: 0x001F5A16 File Offset: 0x001F3C16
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

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06003000 RID: 12288 RVA: 0x001F5A1F File Offset: 0x001F3C1F
		// (set) Token: 0x06003001 RID: 12289 RVA: 0x001F5A27 File Offset: 0x001F3C27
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

		// Token: 0x040021DA RID: 8666
		private byte[] ListContextField;

		// Token: 0x040021DB RID: 8667
		private Page PageToNavigateField;
	}
}
