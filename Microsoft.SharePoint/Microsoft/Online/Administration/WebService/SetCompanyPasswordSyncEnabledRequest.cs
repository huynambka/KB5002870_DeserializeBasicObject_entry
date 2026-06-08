using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200044D RID: 1101
	[DebuggerStepThrough]
	[DataContract(Name = "SetCompanyPasswordSyncEnabledRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetCompanyPasswordSyncEnabledRequest : Request
	{
		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06003049 RID: 12361 RVA: 0x001F5C82 File Offset: 0x001F3E82
		// (set) Token: 0x0600304A RID: 12362 RVA: 0x001F5C8A File Offset: 0x001F3E8A
		[DataMember]
		public bool EnablePasswordSync
		{
			get
			{
				return this.EnablePasswordSyncField;
			}
			set
			{
				this.EnablePasswordSyncField = value;
			}
		}

		// Token: 0x040021F6 RID: 8694
		private bool EnablePasswordSyncField;
	}
}
