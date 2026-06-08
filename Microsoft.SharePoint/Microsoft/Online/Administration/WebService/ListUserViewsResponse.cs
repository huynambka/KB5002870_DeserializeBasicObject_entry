using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200047D RID: 1149
	[DebuggerStepThrough]
	[DataContract(Name = "ListUserViewsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListUserViewsResponse : Response
	{
		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x0600310B RID: 12555 RVA: 0x001F62DB File Offset: 0x001F44DB
		// (set) Token: 0x0600310C RID: 12556 RVA: 0x001F62E3 File Offset: 0x001F44E3
		[DataMember]
		public UserView[] ReturnValue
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

		// Token: 0x0400223F RID: 8767
		private UserView[] ReturnValueField;
	}
}
