using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200051E RID: 1310
	[DataContract(Name = "UserAlreadyExistsException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class UserAlreadyExistsException : ObjectAlreadyExistsException
	{
		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x060032F8 RID: 13048 RVA: 0x001F72E9 File Offset: 0x001F54E9
		// (set) Token: 0x060032F9 RID: 13049 RVA: 0x001F72F1 File Offset: 0x001F54F1
		[DataMember]
		public bool UserCollisionInLive
		{
			get
			{
				return this.UserCollisionInLiveField;
			}
			set
			{
				this.UserCollisionInLiveField = value;
			}
		}

		// Token: 0x040022E5 RID: 8933
		private bool UserCollisionInLiveField;
	}
}
