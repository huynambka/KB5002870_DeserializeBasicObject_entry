using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000427 RID: 1063
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RestoreUserByUpnRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RestoreUserByUpnRequest : Request
	{
		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x001F5767 File Offset: 0x001F3967
		// (set) Token: 0x06002FAE RID: 12206 RVA: 0x001F576F File Offset: 0x001F396F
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

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06002FAF RID: 12207 RVA: 0x001F5778 File Offset: 0x001F3978
		// (set) Token: 0x06002FB0 RID: 12208 RVA: 0x001F5780 File Offset: 0x001F3980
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

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x001F5789 File Offset: 0x001F3989
		// (set) Token: 0x06002FB2 RID: 12210 RVA: 0x001F5791 File Offset: 0x001F3991
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x040021BB RID: 8635
		private bool? AutoReconcileProxyConflictsField;

		// Token: 0x040021BC RID: 8636
		private string NewUserPrincipalNameField;

		// Token: 0x040021BD RID: 8637
		private string UserPrincipalNameField;
	}
}
