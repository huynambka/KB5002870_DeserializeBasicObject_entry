using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005DF RID: 1503
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainFederationSettings", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class DomainFederationSettings : IExtensibleDataObject
	{
		// Token: 0x1700103D RID: 4157
		// (get) Token: 0x0600371F RID: 14111 RVA: 0x001F95E2 File Offset: 0x001F77E2
		// (set) Token: 0x06003720 RID: 14112 RVA: 0x001F95EA File Offset: 0x001F77EA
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

		// Token: 0x1700103E RID: 4158
		// (get) Token: 0x06003721 RID: 14113 RVA: 0x001F95F3 File Offset: 0x001F77F3
		// (set) Token: 0x06003722 RID: 14114 RVA: 0x001F95FB File Offset: 0x001F77FB
		[DataMember]
		public string ActiveLogOnUri
		{
			get
			{
				return this.ActiveLogOnUriField;
			}
			set
			{
				this.ActiveLogOnUriField = value;
			}
		}

		// Token: 0x1700103F RID: 4159
		// (get) Token: 0x06003723 RID: 14115 RVA: 0x001F9604 File Offset: 0x001F7804
		// (set) Token: 0x06003724 RID: 14116 RVA: 0x001F960C File Offset: 0x001F780C
		[DataMember]
		public string DefaultInteractiveAuthenticationMethod
		{
			get
			{
				return this.DefaultInteractiveAuthenticationMethodField;
			}
			set
			{
				this.DefaultInteractiveAuthenticationMethodField = value;
			}
		}

		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06003725 RID: 14117 RVA: 0x001F9615 File Offset: 0x001F7815
		// (set) Token: 0x06003726 RID: 14118 RVA: 0x001F961D File Offset: 0x001F781D
		[DataMember]
		public string FederationBrandName
		{
			get
			{
				return this.FederationBrandNameField;
			}
			set
			{
				this.FederationBrandNameField = value;
			}
		}

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06003727 RID: 14119 RVA: 0x001F9626 File Offset: 0x001F7826
		// (set) Token: 0x06003728 RID: 14120 RVA: 0x001F962E File Offset: 0x001F782E
		[DataMember]
		public string IssuerUri
		{
			get
			{
				return this.IssuerUriField;
			}
			set
			{
				this.IssuerUriField = value;
			}
		}

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x06003729 RID: 14121 RVA: 0x001F9637 File Offset: 0x001F7837
		// (set) Token: 0x0600372A RID: 14122 RVA: 0x001F963F File Offset: 0x001F783F
		[DataMember]
		public string LogOffUri
		{
			get
			{
				return this.LogOffUriField;
			}
			set
			{
				this.LogOffUriField = value;
			}
		}

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x0600372B RID: 14123 RVA: 0x001F9648 File Offset: 0x001F7848
		// (set) Token: 0x0600372C RID: 14124 RVA: 0x001F9650 File Offset: 0x001F7850
		[DataMember]
		public string MetadataExchangeUri
		{
			get
			{
				return this.MetadataExchangeUriField;
			}
			set
			{
				this.MetadataExchangeUriField = value;
			}
		}

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x0600372D RID: 14125 RVA: 0x001F9659 File Offset: 0x001F7859
		// (set) Token: 0x0600372E RID: 14126 RVA: 0x001F9661 File Offset: 0x001F7861
		[DataMember]
		public string NextSigningCertificate
		{
			get
			{
				return this.NextSigningCertificateField;
			}
			set
			{
				this.NextSigningCertificateField = value;
			}
		}

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x0600372F RID: 14127 RVA: 0x001F966A File Offset: 0x001F786A
		// (set) Token: 0x06003730 RID: 14128 RVA: 0x001F9672 File Offset: 0x001F7872
		[DataMember]
		public string OpenIdConnectDiscoveryEndpoint
		{
			get
			{
				return this.OpenIdConnectDiscoveryEndpointField;
			}
			set
			{
				this.OpenIdConnectDiscoveryEndpointField = value;
			}
		}

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06003731 RID: 14129 RVA: 0x001F967B File Offset: 0x001F787B
		// (set) Token: 0x06003732 RID: 14130 RVA: 0x001F9683 File Offset: 0x001F7883
		[DataMember]
		public string PassiveLogOnUri
		{
			get
			{
				return this.PassiveLogOnUriField;
			}
			set
			{
				this.PassiveLogOnUriField = value;
			}
		}

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06003733 RID: 14131 RVA: 0x001F968C File Offset: 0x001F788C
		// (set) Token: 0x06003734 RID: 14132 RVA: 0x001F9694 File Offset: 0x001F7894
		[DataMember]
		public AuthenticationProtocol? PreferredAuthenticationProtocol
		{
			get
			{
				return this.PreferredAuthenticationProtocolField;
			}
			set
			{
				this.PreferredAuthenticationProtocolField = value;
			}
		}

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06003735 RID: 14133 RVA: 0x001F969D File Offset: 0x001F789D
		// (set) Token: 0x06003736 RID: 14134 RVA: 0x001F96A5 File Offset: 0x001F78A5
		[DataMember]
		public string SigningCertificate
		{
			get
			{
				return this.SigningCertificateField;
			}
			set
			{
				this.SigningCertificateField = value;
			}
		}

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x06003737 RID: 14135 RVA: 0x001F96AE File Offset: 0x001F78AE
		// (set) Token: 0x06003738 RID: 14136 RVA: 0x001F96B6 File Offset: 0x001F78B6
		[DataMember]
		public bool? SupportsMfa
		{
			get
			{
				return this.SupportsMfaField;
			}
			set
			{
				this.SupportsMfaField = value;
			}
		}

		// Token: 0x040025BE RID: 9662
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025BF RID: 9663
		private string ActiveLogOnUriField;

		// Token: 0x040025C0 RID: 9664
		private string DefaultInteractiveAuthenticationMethodField;

		// Token: 0x040025C1 RID: 9665
		private string FederationBrandNameField;

		// Token: 0x040025C2 RID: 9666
		private string IssuerUriField;

		// Token: 0x040025C3 RID: 9667
		private string LogOffUriField;

		// Token: 0x040025C4 RID: 9668
		private string MetadataExchangeUriField;

		// Token: 0x040025C5 RID: 9669
		private string NextSigningCertificateField;

		// Token: 0x040025C6 RID: 9670
		private string OpenIdConnectDiscoveryEndpointField;

		// Token: 0x040025C7 RID: 9671
		private string PassiveLogOnUriField;

		// Token: 0x040025C8 RID: 9672
		private AuthenticationProtocol? PreferredAuthenticationProtocolField;

		// Token: 0x040025C9 RID: 9673
		private string SigningCertificateField;

		// Token: 0x040025CA RID: 9674
		private bool? SupportsMfaField;
	}
}
