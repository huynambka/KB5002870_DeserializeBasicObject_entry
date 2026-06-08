using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E2 RID: 1506
	[DataContract(Name = "ApplicationPasswordInfo", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ApplicationPasswordInfo : IExtensibleDataObject
	{
		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x0600373A RID: 14138 RVA: 0x001F96C7 File Offset: 0x001F78C7
		// (set) Token: 0x0600373B RID: 14139 RVA: 0x001F96CF File Offset: 0x001F78CF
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

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x0600373C RID: 14140 RVA: 0x001F96D8 File Offset: 0x001F78D8
		// (set) Token: 0x0600373D RID: 14141 RVA: 0x001F96E0 File Offset: 0x001F78E0
		[DataMember]
		public DateTime CreationTime
		{
			get
			{
				return this.CreationTimeField;
			}
			set
			{
				this.CreationTimeField = value;
			}
		}

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x0600373E RID: 14142 RVA: 0x001F96E9 File Offset: 0x001F78E9
		// (set) Token: 0x0600373F RID: 14143 RVA: 0x001F96F1 File Offset: 0x001F78F1
		[DataMember]
		public string PasswordId
		{
			get
			{
				return this.PasswordIdField;
			}
			set
			{
				this.PasswordIdField = value;
			}
		}

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06003740 RID: 14144 RVA: 0x001F96FA File Offset: 0x001F78FA
		// (set) Token: 0x06003741 RID: 14145 RVA: 0x001F9702 File Offset: 0x001F7902
		[DataMember]
		public string PasswordName
		{
			get
			{
				return this.PasswordNameField;
			}
			set
			{
				this.PasswordNameField = value;
			}
		}

		// Token: 0x040025D2 RID: 9682
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025D3 RID: 9683
		private DateTime CreationTimeField;

		// Token: 0x040025D4 RID: 9684
		private string PasswordIdField;

		// Token: 0x040025D5 RID: 9685
		private string PasswordNameField;
	}
}
