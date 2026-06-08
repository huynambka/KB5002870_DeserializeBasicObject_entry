using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200044B RID: 1099
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetCompanyDirSyncEnabledRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetCompanyDirSyncEnabledRequest : Request
	{
		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x001F5C50 File Offset: 0x001F3E50
		// (set) Token: 0x06003044 RID: 12356 RVA: 0x001F5C58 File Offset: 0x001F3E58
		[DataMember]
		public bool EnableDirSync
		{
			get
			{
				return this.EnableDirSyncField;
			}
			set
			{
				this.EnableDirSyncField = value;
			}
		}

		// Token: 0x040021F4 RID: 8692
		private bool EnableDirSyncField;
	}
}
