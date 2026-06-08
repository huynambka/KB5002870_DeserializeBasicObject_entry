using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200049D RID: 1181
	[DebuggerStepThrough]
	[DataContract(Name = "ListRolesForUserByUpnResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListRolesForUserByUpnResponse : Response
	{
		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x0600316B RID: 12651 RVA: 0x001F65FB File Offset: 0x001F47FB
		// (set) Token: 0x0600316C RID: 12652 RVA: 0x001F6603 File Offset: 0x001F4803
		[DataMember]
		public Role[] ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x0400225F RID: 8799
		private Role[] ReturnValueField;
	}
}
