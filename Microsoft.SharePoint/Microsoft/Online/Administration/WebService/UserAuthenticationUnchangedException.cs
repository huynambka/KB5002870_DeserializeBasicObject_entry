using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200056E RID: 1390
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "UserAuthenticationUnchangedException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class UserAuthenticationUnchangedException : MsolAdministrationException
	{
		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06003390 RID: 13200 RVA: 0x001F77CD File Offset: 0x001F59CD
		// (set) Token: 0x06003391 RID: 13201 RVA: 0x001F77D5 File Offset: 0x001F59D5
		[DataMember]
		public string ObjectKey
		{
			get
			{
				return this.ObjectKeyField;
			}
			set
			{
				this.ObjectKeyField = value;
			}
		}

		// Token: 0x04002309 RID: 8969
		private string ObjectKeyField;
	}
}
