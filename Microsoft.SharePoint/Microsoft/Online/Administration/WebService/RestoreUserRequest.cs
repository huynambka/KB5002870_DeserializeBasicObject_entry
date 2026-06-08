using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000426 RID: 1062
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RestoreUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RestoreUserRequest : Request
	{
		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06002FA6 RID: 12198 RVA: 0x001F572C File Offset: 0x001F392C
		// (set) Token: 0x06002FA7 RID: 12199 RVA: 0x001F5734 File Offset: 0x001F3934
		[DataMember]
		public bool? AutoReconcileProxyConflicts
		{
			get
			{
				return this.AutoReconcileProxyConflictsField;
			}
			set
			{
				this.AutoReconcileProxyConflictsField = value;
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06002FA8 RID: 12200 RVA: 0x001F573D File Offset: 0x001F393D
		// (set) Token: 0x06002FA9 RID: 12201 RVA: 0x001F5745 File Offset: 0x001F3945
		[DataMember]
		public string NewUserPrincipalName
		{
			get
			{
				return this.NewUserPrincipalNameField;
			}
			set
			{
				this.NewUserPrincipalNameField = value;
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06002FAA RID: 12202 RVA: 0x001F574E File Offset: 0x001F394E
		// (set) Token: 0x06002FAB RID: 12203 RVA: 0x001F5756 File Offset: 0x001F3956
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

		// Token: 0x040021B8 RID: 8632
		private bool? AutoReconcileProxyConflictsField;

		// Token: 0x040021B9 RID: 8633
		private string NewUserPrincipalNameField;

		// Token: 0x040021BA RID: 8634
		private Guid ObjectIdField;
	}
}
