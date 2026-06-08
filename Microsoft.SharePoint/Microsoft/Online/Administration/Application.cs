using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005CC RID: 1484
	[DebuggerStepThrough]
	[DataContract(Name = "Application", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class Application : IExtensibleDataObject
	{
		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06003642 RID: 13890 RVA: 0x001F8E93 File Offset: 0x001F7093
		// (set) Token: 0x06003643 RID: 13891 RVA: 0x001F8E9B File Offset: 0x001F709B
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06003644 RID: 13892 RVA: 0x001F8EA4 File Offset: 0x001F70A4
		// (set) Token: 0x06003645 RID: 13893 RVA: 0x001F8EAC File Offset: 0x001F70AC
		[DataMember]
		public Guid? ApplicationId
		{
			get
			{
				return this.ApplicationIdField;
			}
			set
			{
				this.ApplicationIdField = value;
			}
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06003646 RID: 13894 RVA: 0x001F8EB5 File Offset: 0x001F70B5
		// (set) Token: 0x06003647 RID: 13895 RVA: 0x001F8EBD File Offset: 0x001F70BD
		[DataMember]
		public byte[][] AsymmetricKey
		{
			get
			{
				return this.AsymmetricKeyField;
			}
			set
			{
				this.AsymmetricKeyField = value;
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06003648 RID: 13896 RVA: 0x001F8EC6 File Offset: 0x001F70C6
		// (set) Token: 0x06003649 RID: 13897 RVA: 0x001F8ECE File Offset: 0x001F70CE
		[DataMember]
		public bool AvailableToOtherTenants
		{
			get
			{
				return this.AvailableToOtherTenantsField;
			}
			set
			{
				this.AvailableToOtherTenantsField = value;
			}
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x0600364A RID: 13898 RVA: 0x001F8ED7 File Offset: 0x001F70D7
		// (set) Token: 0x0600364B RID: 13899 RVA: 0x001F8EDF File Offset: 0x001F70DF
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

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x0600364C RID: 13900 RVA: 0x001F8EE8 File Offset: 0x001F70E8
		// (set) Token: 0x0600364D RID: 13901 RVA: 0x001F8EF0 File Offset: 0x001F70F0
		[DataMember]
		public Entitlement[] Entitlement
		{
			get
			{
				return this.EntitlementField;
			}
			set
			{
				this.EntitlementField = value;
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x0600364E RID: 13902 RVA: 0x001F8EF9 File Offset: 0x001F70F9
		// (set) Token: 0x0600364F RID: 13903 RVA: 0x001F8F01 File Offset: 0x001F7101
		[DataMember]
		public string Homepage
		{
			get
			{
				return this.HomepageField;
			}
			set
			{
				this.HomepageField = value;
			}
		}

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06003650 RID: 13904 RVA: 0x001F8F0A File Offset: 0x001F710A
		// (set) Token: 0x06003651 RID: 13905 RVA: 0x001F8F12 File Offset: 0x001F7112
		[DataMember]
		public string[] IdentifierUris
		{
			get
			{
				return this.IdentifierUrisField;
			}
			set
			{
				this.IdentifierUrisField = value;
			}
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06003652 RID: 13906 RVA: 0x001F8F1B File Offset: 0x001F711B
		// (set) Token: 0x06003653 RID: 13907 RVA: 0x001F8F23 File Offset: 0x001F7123
		[DataMember]
		public Guid[] KeyGroupId
		{
			get
			{
				return this.KeyGroupIdField;
			}
			set
			{
				this.KeyGroupIdField = value;
			}
		}

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06003654 RID: 13908 RVA: 0x001F8F2C File Offset: 0x001F712C
		// (set) Token: 0x06003655 RID: 13909 RVA: 0x001F8F34 File Offset: 0x001F7134
		[DataMember]
		public byte[] MainLogo
		{
			get
			{
				return this.MainLogoField;
			}
			set
			{
				this.MainLogoField = value;
			}
		}

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06003656 RID: 13910 RVA: 0x001F8F3D File Offset: 0x001F713D
		// (set) Token: 0x06003657 RID: 13911 RVA: 0x001F8F45 File Offset: 0x001F7145
		[DataMember]
		public bool MicrosoftPolicyGroup
		{
			get
			{
				return this.MicrosoftPolicyGroupField;
			}
			set
			{
				this.MicrosoftPolicyGroupField = value;
			}
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06003658 RID: 13912 RVA: 0x001F8F4E File Offset: 0x001F714E
		// (set) Token: 0x06003659 RID: 13913 RVA: 0x001F8F56 File Offset: 0x001F7156
		[DataMember]
		public bool PublicClient
		{
			get
			{
				return this.PublicClientField;
			}
			set
			{
				this.PublicClientField = value;
			}
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x0600365A RID: 13914 RVA: 0x001F8F5F File Offset: 0x001F715F
		// (set) Token: 0x0600365B RID: 13915 RVA: 0x001F8F67 File Offset: 0x001F7167
		[DataMember]
		public string[] ReplyUrls
		{
			get
			{
				return this.ReplyUrlsField;
			}
			set
			{
				this.ReplyUrlsField = value;
			}
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x0600365C RID: 13916 RVA: 0x001F8F70 File Offset: 0x001F7170
		// (set) Token: 0x0600365D RID: 13917 RVA: 0x001F8F78 File Offset: 0x001F7178
		[DataMember]
		public Guid? TenantId
		{
			get
			{
				return this.TenantIdField;
			}
			set
			{
				this.TenantIdField = value;
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x0600365E RID: 13918 RVA: 0x001F8F81 File Offset: 0x001F7181
		// (set) Token: 0x0600365F RID: 13919 RVA: 0x001F8F89 File Offset: 0x001F7189
		[DataMember]
		public bool UseEmailBasedDiscoveryUx
		{
			get
			{
				return this.UseEmailBasedDiscoveryUxField;
			}
			set
			{
				this.UseEmailBasedDiscoveryUxField = value;
			}
		}

		// Token: 0x04002545 RID: 9541
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002546 RID: 9542
		private Guid? ApplicationIdField;

		// Token: 0x04002547 RID: 9543
		private byte[][] AsymmetricKeyField;

		// Token: 0x04002548 RID: 9544
		private bool AvailableToOtherTenantsField;

		// Token: 0x04002549 RID: 9545
		private string DisplayNameField;

		// Token: 0x0400254A RID: 9546
		private Entitlement[] EntitlementField;

		// Token: 0x0400254B RID: 9547
		private string HomepageField;

		// Token: 0x0400254C RID: 9548
		private string[] IdentifierUrisField;

		// Token: 0x0400254D RID: 9549
		private Guid[] KeyGroupIdField;

		// Token: 0x0400254E RID: 9550
		private byte[] MainLogoField;

		// Token: 0x0400254F RID: 9551
		private bool MicrosoftPolicyGroupField;

		// Token: 0x04002550 RID: 9552
		private bool PublicClientField;

		// Token: 0x04002551 RID: 9553
		private string[] ReplyUrlsField;

		// Token: 0x04002552 RID: 9554
		private Guid? TenantIdField;

		// Token: 0x04002553 RID: 9555
		private bool UseEmailBasedDiscoveryUxField;
	}
}
