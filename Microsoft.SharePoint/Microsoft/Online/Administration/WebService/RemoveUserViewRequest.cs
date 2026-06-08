using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C4 RID: 964
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RemoveUserViewRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RemoveUserViewRequest : Request
	{
		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06002DCA RID: 11722 RVA: 0x001F478F File Offset: 0x001F298F
		// (set) Token: 0x06002DCB RID: 11723 RVA: 0x001F4797 File Offset: 0x001F2997
		[DataMember]
		public Guid ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x040020FB RID: 8443
		private Guid ObjectIdField;
	}
}
