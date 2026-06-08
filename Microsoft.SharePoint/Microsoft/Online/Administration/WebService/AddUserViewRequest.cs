using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C1 RID: 961
	[DataContract(Name = "AddUserViewRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddUserViewRequest : Request
	{
		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x06002DC1 RID: 11713 RVA: 0x001F4744 File Offset: 0x001F2944
		// (set) Token: 0x06002DC2 RID: 11714 RVA: 0x001F474C File Offset: 0x001F294C
		[DataMember]
		public UserView View
		{
			get
			{
				return this.ViewField;
			}
			set
			{
				this.ViewField = value;
			}
		}

		// Token: 0x040020F8 RID: 8440
		private UserView ViewField;
	}
}
