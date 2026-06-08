using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000422 RID: 1058
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "SetUserPreferencesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class SetUserPreferencesRequest : Request
	{
		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06002F94 RID: 12180 RVA: 0x001F5695 File Offset: 0x001F3895
		// (set) Token: 0x06002F95 RID: 12181 RVA: 0x001F569D File Offset: 0x001F389D
		[DataMember]
		public UserPreference UserPreference
		{
			get
			{
				return this.UserPreferenceField;
			}
			set
			{
				this.UserPreferenceField = value;
			}
		}

		// Token: 0x040021B1 RID: 8625
		private UserPreference UserPreferenceField;
	}
}
