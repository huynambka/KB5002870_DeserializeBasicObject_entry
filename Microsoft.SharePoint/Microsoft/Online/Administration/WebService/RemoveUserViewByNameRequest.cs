using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C5 RID: 965
	[DataContract(Name = "RemoveUserViewByNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveUserViewByNameRequest : Request
	{
		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06002DCD RID: 11725 RVA: 0x001F47A8 File Offset: 0x001F29A8
		// (set) Token: 0x06002DCE RID: 11726 RVA: 0x001F47B0 File Offset: 0x001F29B0
		[DataMember]
		public string ViewName
		{
			get
			{
				return this.ViewNameField;
			}
			set
			{
				this.ViewNameField = value;
			}
		}

		// Token: 0x040020FC RID: 8444
		private string ViewNameField;
	}
}
