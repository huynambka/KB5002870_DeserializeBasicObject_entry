using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000408 RID: 1032
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RemoveUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RemoveUserRequest : Request
	{
		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06002EFE RID: 12030 RVA: 0x001F51A7 File Offset: 0x001F33A7
		// (set) Token: 0x06002EFF RID: 12031 RVA: 0x001F51AF File Offset: 0x001F33AF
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

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06002F00 RID: 12032 RVA: 0x001F51B8 File Offset: 0x001F33B8
		// (set) Token: 0x06002F01 RID: 12033 RVA: 0x001F51C0 File Offset: 0x001F33C0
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

		// Token: 0x04002173 RID: 8563
		private Guid ObjectIdField;

		// Token: 0x04002174 RID: 8564
		private bool? RemoveFromRecycleBinField;
	}
}
