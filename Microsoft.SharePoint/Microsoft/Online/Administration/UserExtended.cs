using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B5 RID: 1461
	[DataContract(Name = "UserExtended", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class UserExtended : User
	{
		// Token: 0x17000F98 RID: 3992
		// (get) Token: 0x060035B7 RID: 13751 RVA: 0x001F89FD File Offset: 0x001F6BFD
		// (set) Token: 0x060035B8 RID: 13752 RVA: 0x001F8A05 File Offset: 0x001F6C05
		[DataMember]
		public string Password
		{
			get
			{
				return this.PasswordField;
			}
			set
			{
				this.PasswordField = value;
			}
		}

		// Token: 0x040024DB RID: 9435
		private string PasswordField;
	}
}
