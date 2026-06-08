using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C7 RID: 967
	[DataContract(Name = "AddServicePrincipalRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddServicePrincipalRequest : Request
	{
		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06002DD3 RID: 11731 RVA: 0x001F47DA File Offset: 0x001F29DA
		// (set) Token: 0x06002DD4 RID: 11732 RVA: 0x001F47E2 File Offset: 0x001F29E2
		[DataMember]
		public bool? AccountEnabled
		{
			get
			{
				return this.AccountEnabledField;
			}
			set
			{
				this.AccountEnabledField = value;
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06002DD5 RID: 11733 RVA: 0x001F47EB File Offset: 0x001F29EB
		// (set) Token: 0x06002DD6 RID: 11734 RVA: 0x001F47F3 File Offset: 0x001F29F3
		[DataMember]
		public RedirectUri[] Addresses
		{
			get
			{
				return this.AddressesField;
			}
			set
			{
				this.AddressesField = value;
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06002DD7 RID: 11735 RVA: 0x001F47FC File Offset: 0x001F29FC
		// (set) Token: 0x06002DD8 RID: 11736 RVA: 0x001F4804 File Offset: 0x001F2A04
		[DataMember]
		public Guid? AppPrincipalId
		{
			get
			{
				return this.AppPrincipalIdField;
			}
			set
			{
				this.AppPrincipalIdField = value;
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06002DD9 RID: 11737 RVA: 0x001F480D File Offset: 0x001F2A0D
		// (set) Token: 0x06002DDA RID: 11738 RVA: 0x001F4815 File Offset: 0x001F2A15
		[DataMember]
		public ServicePrincipalCredential[] Credentials
		{
			get
			{
				return this.CredentialsField;
			}
			set
			{
				this.CredentialsField = value;
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06002DDB RID: 11739 RVA: 0x001F481E File Offset: 0x001F2A1E
		// (set) Token: 0x06002DDC RID: 11740 RVA: 0x001F4826 File Offset: 0x001F2A26
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.DisplayNameField;
			}
			set
			{
				this.DisplayNameField = value;
			}
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06002DDD RID: 11741 RVA: 0x001F482F File Offset: 0x001F2A2F
		// (set) Token: 0x06002DDE RID: 11742 RVA: 0x001F4837 File Offset: 0x001F2A37
		[DataMember]
		public string[] ServicePrincipalNames
		{
			get
			{
				return this.ServicePrincipalNamesField;
			}
			set
			{
				this.ServicePrincipalNamesField = value;
			}
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06002DDF RID: 11743 RVA: 0x001F4840 File Offset: 0x001F2A40
		// (set) Token: 0x06002DE0 RID: 11744 RVA: 0x001F4848 File Offset: 0x001F2A48
		[DataMember]
		public bool? TrustedForDelegation
		{
			get
			{
				return this.TrustedForDelegationField;
			}
			set
			{
				this.TrustedForDelegationField = value;
			}
		}

		// Token: 0x040020FE RID: 8446
		private bool? AccountEnabledField;

		// Token: 0x040020FF RID: 8447
		private RedirectUri[] AddressesField;

		// Token: 0x04002100 RID: 8448
		private Guid? AppPrincipalIdField;

		// Token: 0x04002101 RID: 8449
		private ServicePrincipalCredential[] CredentialsField;

		// Token: 0x04002102 RID: 8450
		private string DisplayNameField;

		// Token: 0x04002103 RID: 8451
		private string[] ServicePrincipalNamesField;

		// Token: 0x04002104 RID: 8452
		private bool? TrustedForDelegationField;
	}
}
