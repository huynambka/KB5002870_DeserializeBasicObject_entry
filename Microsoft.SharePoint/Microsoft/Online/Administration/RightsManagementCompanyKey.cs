using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005DB RID: 1499
	[DebuggerStepThrough]
	[DataContract(Name = "RightsManagementCompanyKey", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RightsManagementCompanyKey : IExtensibleDataObject
	{
		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x060036F4 RID: 14068 RVA: 0x001F9476 File Offset: 0x001F7676
		// (set) Token: 0x060036F5 RID: 14069 RVA: 0x001F947E File Offset: 0x001F767E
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

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x060036F6 RID: 14070 RVA: 0x001F9487 File Offset: 0x001F7687
		// (set) Token: 0x060036F7 RID: 14071 RVA: 0x001F948F File Offset: 0x001F768F
		[DataMember]
		public byte[] Data
		{
			get
			{
				return this.DataField;
			}
			set
			{
				this.DataField = value;
			}
		}

		// Token: 0x1700102B RID: 4139
		// (get) Token: 0x060036F8 RID: 14072 RVA: 0x001F9498 File Offset: 0x001F7698
		// (set) Token: 0x060036F9 RID: 14073 RVA: 0x001F94A0 File Offset: 0x001F76A0
		[DataMember]
		public Guid KeyIdentifier
		{
			get
			{
				return this.KeyIdentifierField;
			}
			set
			{
				this.KeyIdentifierField = value;
			}
		}

		// Token: 0x1700102C RID: 4140
		// (get) Token: 0x060036FA RID: 14074 RVA: 0x001F94A9 File Offset: 0x001F76A9
		// (set) Token: 0x060036FB RID: 14075 RVA: 0x001F94B1 File Offset: 0x001F76B1
		[DataMember]
		public int Version
		{
			get
			{
				return this.VersionField;
			}
			set
			{
				this.VersionField = value;
			}
		}

		// Token: 0x040025A6 RID: 9638
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025A7 RID: 9639
		private byte[] DataField;

		// Token: 0x040025A8 RID: 9640
		private Guid KeyIdentifierField;

		// Token: 0x040025A9 RID: 9641
		private int VersionField;
	}
}
