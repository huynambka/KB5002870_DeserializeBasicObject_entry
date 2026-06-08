using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000409 RID: 1033
	[DataContract(Name = "RemoveUserByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveUserByUpnRequest : Request
	{
		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06002F03 RID: 12035 RVA: 0x001F51D1 File Offset: 0x001F33D1
		// (set) Token: 0x06002F04 RID: 12036 RVA: 0x001F51D9 File Offset: 0x001F33D9
		[DataMember]
		public bool? RemoveFromRecycleBin
		{
			get
			{
				return this.RemoveFromRecycleBinField;
			}
			set
			{
				this.RemoveFromRecycleBinField = value;
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06002F05 RID: 12037 RVA: 0x001F51E2 File Offset: 0x001F33E2
		// (set) Token: 0x06002F06 RID: 12038 RVA: 0x001F51EA File Offset: 0x001F33EA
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

		// Token: 0x04002175 RID: 8565
		private bool? RemoveFromRecycleBinField;

		// Token: 0x04002176 RID: 8566
		private string UserPrincipalNameField;
	}
}
