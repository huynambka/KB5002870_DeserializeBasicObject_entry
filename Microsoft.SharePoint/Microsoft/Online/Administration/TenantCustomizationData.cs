using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005DC RID: 1500
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "TenantCustomizationData", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class TenantCustomizationData : IExtensibleDataObject
	{
		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x060036FD RID: 14077 RVA: 0x001F94C2 File Offset: 0x001F76C2
		// (set) Token: 0x060036FE RID: 14078 RVA: 0x001F94CA File Offset: 0x001F76CA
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

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x060036FF RID: 14079 RVA: 0x001F94D3 File Offset: 0x001F76D3
		// (set) Token: 0x06003700 RID: 14080 RVA: 0x001F94DB File Offset: 0x001F76DB
		[DataMember]
		public byte[] BackgroundImage
		{
			get
			{
				return this.BackgroundImageField;
			}
			set
			{
				this.BackgroundImageField = value;
			}
		}

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x06003701 RID: 14081 RVA: 0x001F94E4 File Offset: 0x001F76E4
		// (set) Token: 0x06003702 RID: 14082 RVA: 0x001F94EC File Offset: 0x001F76EC
		[DataMember]
		public string[] CustomizationStrings
		{
			get
			{
				return this.CustomizationStringsField;
			}
			set
			{
				this.CustomizationStringsField = value;
			}
		}

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x06003703 RID: 14083 RVA: 0x001F94F5 File Offset: 0x001F76F5
		// (set) Token: 0x06003704 RID: 14084 RVA: 0x001F94FD File Offset: 0x001F76FD
		[DataMember]
		public string HomepageIdentifier
		{
			get
			{
				return this.HomepageIdentifierField;
			}
			set
			{
				this.HomepageIdentifierField = value;
			}
		}

		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x06003705 RID: 14085 RVA: 0x001F9506 File Offset: 0x001F7706
		// (set) Token: 0x06003706 RID: 14086 RVA: 0x001F950E File Offset: 0x001F770E
		[DataMember]
		public byte[] NavigationBarLogo
		{
			get
			{
				return this.NavigationBarLogoField;
			}
			set
			{
				this.NavigationBarLogoField = value;
			}
		}

		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x06003707 RID: 14087 RVA: 0x001F9517 File Offset: 0x001F7717
		// (set) Token: 0x06003708 RID: 14088 RVA: 0x001F951F File Offset: 0x001F771F
		[DataMember]
		public Guid? TenantCustomizationDataVersion
		{
			get
			{
				return this.TenantCustomizationDataVersionField;
			}
			set
			{
				this.TenantCustomizationDataVersionField = value;
			}
		}

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x06003709 RID: 14089 RVA: 0x001F9528 File Offset: 0x001F7728
		// (set) Token: 0x0600370A RID: 14090 RVA: 0x001F9530 File Offset: 0x001F7730
		[DataMember]
		public bool? UserPersonalizationAllowed
		{
			get
			{
				return this.UserPersonalizationAllowedField;
			}
			set
			{
				this.UserPersonalizationAllowedField = value;
			}
		}

		// Token: 0x040025AA RID: 9642
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025AB RID: 9643
		private byte[] BackgroundImageField;

		// Token: 0x040025AC RID: 9644
		private string[] CustomizationStringsField;

		// Token: 0x040025AD RID: 9645
		private string HomepageIdentifierField;

		// Token: 0x040025AE RID: 9646
		private byte[] NavigationBarLogoField;

		// Token: 0x040025AF RID: 9647
		private Guid? TenantCustomizationDataVersionField;

		// Token: 0x040025B0 RID: 9648
		private bool? UserPersonalizationAllowedField;
	}
}
