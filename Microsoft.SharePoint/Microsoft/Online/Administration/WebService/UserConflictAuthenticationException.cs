using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200052A RID: 1322
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "UserConflictAuthenticationException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class UserConflictAuthenticationException : DataOperationException
	{
		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06003306 RID: 13062 RVA: 0x001F735A File Offset: 0x001F555A
		// (set) Token: 0x06003307 RID: 13063 RVA: 0x001F7362 File Offset: 0x001F5562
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

		// Token: 0x040022E6 RID: 8934
		private string UserPrincipalNameField;
	}
}
