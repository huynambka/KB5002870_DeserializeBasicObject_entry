using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200052D RID: 1325
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RestoreUserNotAllowedException", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RestoreUserNotAllowedException : DataOperationException
	{
		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x0600330F RID: 13071 RVA: 0x001F73A5 File Offset: 0x001F55A5
		// (set) Token: 0x06003310 RID: 13072 RVA: 0x001F73AD File Offset: 0x001F55AD
		[DataMember]
		public bool SoftDeletedUserIsTooOld
		{
			get
			{
				return this.SoftDeletedUserIsTooOldField;
			}
			set
			{
				this.SoftDeletedUserIsTooOldField = value;
			}
		}

		// Token: 0x040022E9 RID: 8937
		private bool SoftDeletedUserIsTooOldField;
	}
}
