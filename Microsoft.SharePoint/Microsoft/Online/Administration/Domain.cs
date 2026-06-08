using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005DD RID: 1501
	[DataContract(Name = "Domain", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class Domain : IExtensibleDataObject
	{
		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x0600370C RID: 14092 RVA: 0x001F9541 File Offset: 0x001F7741
		// (set) Token: 0x0600370D RID: 14093 RVA: 0x001F9549 File Offset: 0x001F7749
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

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x0600370E RID: 14094 RVA: 0x001F9552 File Offset: 0x001F7752
		// (set) Token: 0x0600370F RID: 14095 RVA: 0x001F955A File Offset: 0x001F775A
		[DataMember]
		public DomainAuthenticationType? Authentication
		{
			get
			{
				return this.AuthenticationField;
			}
			set
			{
				this.AuthenticationField = value;
			}
		}

		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x06003710 RID: 14096 RVA: 0x001F9563 File Offset: 0x001F7763
		// (set) Token: 0x06003711 RID: 14097 RVA: 0x001F956B File Offset: 0x001F776B
		[DataMember]
		public DomainCapabilities? Capabilities
		{
			get
			{
				return this.CapabilitiesField;
			}
			set
			{
				this.CapabilitiesField = value;
			}
		}

		// Token: 0x17001037 RID: 4151
		// (get) Token: 0x06003712 RID: 14098 RVA: 0x001F9574 File Offset: 0x001F7774
		// (set) Token: 0x06003713 RID: 14099 RVA: 0x001F957C File Offset: 0x001F777C
		[DataMember]
		public bool? IsDefault
		{
			get
			{
				return this.IsDefaultField;
			}
			set
			{
				this.IsDefaultField = value;
			}
		}

		// Token: 0x17001038 RID: 4152
		// (get) Token: 0x06003714 RID: 14100 RVA: 0x001F9585 File Offset: 0x001F7785
		// (set) Token: 0x06003715 RID: 14101 RVA: 0x001F958D File Offset: 0x001F778D
		[DataMember]
		public bool? IsInitial
		{
			get
			{
				return this.IsInitialField;
			}
			set
			{
				this.IsInitialField = value;
			}
		}

		// Token: 0x17001039 RID: 4153
		// (get) Token: 0x06003716 RID: 14102 RVA: 0x001F9596 File Offset: 0x001F7796
		// (set) Token: 0x06003717 RID: 14103 RVA: 0x001F959E File Offset: 0x001F779E
		[DataMember]
		public string Name
		{
			get
			{
				return this.NameField;
			}
			set
			{
				this.NameField = value;
			}
		}

		// Token: 0x1700103A RID: 4154
		// (get) Token: 0x06003718 RID: 14104 RVA: 0x001F95A7 File Offset: 0x001F77A7
		// (set) Token: 0x06003719 RID: 14105 RVA: 0x001F95AF File Offset: 0x001F77AF
		[DataMember]
		public string RootDomain
		{
			get
			{
				return this.RootDomainField;
			}
			set
			{
				this.RootDomainField = value;
			}
		}

		// Token: 0x1700103B RID: 4155
		// (get) Token: 0x0600371A RID: 14106 RVA: 0x001F95B8 File Offset: 0x001F77B8
		// (set) Token: 0x0600371B RID: 14107 RVA: 0x001F95C0 File Offset: 0x001F77C0
		[DataMember]
		public DomainStatus? Status
		{
			get
			{
				return this.StatusField;
			}
			set
			{
				this.StatusField = value;
			}
		}

		// Token: 0x1700103C RID: 4156
		// (get) Token: 0x0600371C RID: 14108 RVA: 0x001F95C9 File Offset: 0x001F77C9
		// (set) Token: 0x0600371D RID: 14109 RVA: 0x001F95D1 File Offset: 0x001F77D1
		[DataMember]
		public DomainVerificationMethod? VerificationMethod
		{
			get
			{
				return this.VerificationMethodField;
			}
			set
			{
				this.VerificationMethodField = value;
			}
		}

		// Token: 0x040025B1 RID: 9649
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025B2 RID: 9650
		private DomainAuthenticationType? AuthenticationField;

		// Token: 0x040025B3 RID: 9651
		private DomainCapabilities? CapabilitiesField;

		// Token: 0x040025B4 RID: 9652
		private bool? IsDefaultField;

		// Token: 0x040025B5 RID: 9653
		private bool? IsInitialField;

		// Token: 0x040025B6 RID: 9654
		private string NameField;

		// Token: 0x040025B7 RID: 9655
		private string RootDomainField;

		// Token: 0x040025B8 RID: 9656
		private DomainStatus? StatusField;

		// Token: 0x040025B9 RID: 9657
		private DomainVerificationMethod? VerificationMethodField;
	}
}
