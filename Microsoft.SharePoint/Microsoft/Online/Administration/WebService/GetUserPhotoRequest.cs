using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000424 RID: 1060
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetUserPhotoRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetUserPhotoRequest : Request
	{
		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06002F9C RID: 12188 RVA: 0x001F56D8 File Offset: 0x001F38D8
		// (set) Token: 0x06002F9D RID: 12189 RVA: 0x001F56E0 File Offset: 0x001F38E0
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x040021B4 RID: 8628
		private string UserPrincipalNameField;
	}
}
