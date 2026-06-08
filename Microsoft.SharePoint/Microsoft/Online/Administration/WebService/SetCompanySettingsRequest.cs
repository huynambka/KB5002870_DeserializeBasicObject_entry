using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000450 RID: 1104
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetCompanySettingsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetCompanySettingsRequest : Request
	{
		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06003056 RID: 12374 RVA: 0x001F5CEF File Offset: 0x001F3EEF
		// (set) Token: 0x06003057 RID: 12375 RVA: 0x001F5CF7 File Offset: 0x001F3EF7
		[DataMember]
		public CompanySettings Settings
		{
			get
			{
				return this.SettingsField;
			}
			set
			{
				this.SettingsField = value;
			}
		}

		// Token: 0x040021FB RID: 8699
		private CompanySettings SettingsField;
	}
}
