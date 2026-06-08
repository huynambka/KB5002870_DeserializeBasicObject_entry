using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000505 RID: 1285
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "UserNotFoundException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class UserNotFoundException : ObjectNotFoundException
	{
		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x060032D9 RID: 13017 RVA: 0x001F71EE File Offset: 0x001F53EE
		// (set) Token: 0x060032DA RID: 13018 RVA: 0x001F71F6 File Offset: 0x001F53F6
		[DataMember]
		public bool SearchedInRecycleBin
		{
			get
			{
				return this.SearchedInRecycleBinField;
			}
			set
			{
				this.SearchedInRecycleBinField = value;
			}
		}

		// Token: 0x040022E2 RID: 8930
		private bool SearchedInRecycleBinField;
	}
}
