using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005DA RID: 1498
	[DataContract(Name = "RightsManagementCompanyConfiguration", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class RightsManagementCompanyConfiguration : IExtensibleDataObject
	{
		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x060036ED RID: 14061 RVA: 0x001F943B File Offset: 0x001F763B
		// (set) Token: 0x060036EE RID: 14062 RVA: 0x001F9443 File Offset: 0x001F7643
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

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x060036EF RID: 14063 RVA: 0x001F944C File Offset: 0x001F764C
		// (set) Token: 0x060036F0 RID: 14064 RVA: 0x001F9454 File Offset: 0x001F7654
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

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x060036F1 RID: 14065 RVA: 0x001F945D File Offset: 0x001F765D
		// (set) Token: 0x060036F2 RID: 14066 RVA: 0x001F9465 File Offset: 0x001F7665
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

		// Token: 0x040025A3 RID: 9635
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025A4 RID: 9636
		private byte[] DataField;

		// Token: 0x040025A5 RID: 9637
		private int VersionField;
	}
}
