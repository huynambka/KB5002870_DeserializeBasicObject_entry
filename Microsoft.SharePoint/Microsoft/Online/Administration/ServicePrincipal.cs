using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A0 RID: 1440
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ServicePrincipal", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[KnownType(typeof(ServicePrincipalExtended))]
	[DebuggerStepThrough]
	internal class ServicePrincipal : IExtensibleDataObject
	{
		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06003478 RID: 13432 RVA: 0x001F7F6D File Offset: 0x001F616D
		// (set) Token: 0x06003479 RID: 13433 RVA: 0x001F7F75 File Offset: 0x001F6175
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

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x0600347A RID: 13434 RVA: 0x001F7F7E File Offset: 0x001F617E
		// (set) Token: 0x0600347B RID: 13435 RVA: 0x001F7F86 File Offset: 0x001F6186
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

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x0600347C RID: 13436 RVA: 0x001F7F8F File Offset: 0x001F618F
		// (set) Token: 0x0600347D RID: 13437 RVA: 0x001F7F97 File Offset: 0x001F6197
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

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x0600347E RID: 13438 RVA: 0x001F7FA0 File Offset: 0x001F61A0
		// (set) Token: 0x0600347F RID: 13439 RVA: 0x001F7FA8 File Offset: 0x001F61A8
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

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06003480 RID: 13440 RVA: 0x001F7FB1 File Offset: 0x001F61B1
		// (set) Token: 0x06003481 RID: 13441 RVA: 0x001F7FB9 File Offset: 0x001F61B9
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

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06003482 RID: 13442 RVA: 0x001F7FC2 File Offset: 0x001F61C2
		// (set) Token: 0x06003483 RID: 13443 RVA: 0x001F7FCA File Offset: 0x001F61CA
		[DataMember]
		public Guid? ObjectId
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

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x06003484 RID: 13444 RVA: 0x001F7FD3 File Offset: 0x001F61D3
		// (set) Token: 0x06003485 RID: 13445 RVA: 0x001F7FDB File Offset: 0x001F61DB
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

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06003486 RID: 13446 RVA: 0x001F7FE4 File Offset: 0x001F61E4
		// (set) Token: 0x06003487 RID: 13447 RVA: 0x001F7FEC File Offset: 0x001F61EC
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

		// Token: 0x040023AE RID: 9134
		private ExtensionDataObject extensionDataField;

		// Token: 0x040023AF RID: 9135
		private bool? AccountEnabledField;

		// Token: 0x040023B0 RID: 9136
		private RedirectUri[] AddressesField;

		// Token: 0x040023B1 RID: 9137
		private Guid? AppPrincipalIdField;

		// Token: 0x040023B2 RID: 9138
		private string DisplayNameField;

		// Token: 0x040023B3 RID: 9139
		private Guid? ObjectIdField;

		// Token: 0x040023B4 RID: 9140
		private string[] ServicePrincipalNamesField;

		// Token: 0x040023B5 RID: 9141
		private bool? TrustedForDelegationField;
	}
}
