using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace schemas.microsoft.com.online.nws.change._2010._01
{
	// Token: 0x0200061B RID: 1563
	[DebuggerStepThrough]
	[DataContract(Name = "NetworkSyntheticFault", Namespace = "http://schemas.microsoft.com/online/nws/change/2010/01")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NetworkSyntheticFault : IExtensibleDataObject
	{
		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06003932 RID: 14642 RVA: 0x001FA76F File Offset: 0x001F896F
		// (set) Token: 0x06003933 RID: 14643 RVA: 0x001FA777 File Offset: 0x001F8977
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

		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06003934 RID: 14644 RVA: 0x001FA780 File Offset: 0x001F8980
		// (set) Token: 0x06003935 RID: 14645 RVA: 0x001FA788 File Offset: 0x001F8988
		[DataMember]
		public string ComponentName
		{
			get
			{
				return this.ComponentNameField;
			}
			set
			{
				this.ComponentNameField = value;
			}
		}

		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06003936 RID: 14646 RVA: 0x001FA791 File Offset: 0x001F8991
		// (set) Token: 0x06003937 RID: 14647 RVA: 0x001FA799 File Offset: 0x001F8999
		[DataMember]
		public string ErrorDescription
		{
			get
			{
				return this.ErrorDescriptionField;
			}
			set
			{
				this.ErrorDescriptionField = value;
			}
		}

		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06003938 RID: 14648 RVA: 0x001FA7A2 File Offset: 0x001F89A2
		// (set) Token: 0x06003939 RID: 14649 RVA: 0x001FA7AA File Offset: 0x001F89AA
		[DataMember]
		public string ServerName
		{
			get
			{
				return this.ServerNameField;
			}
			set
			{
				this.ServerNameField = value;
			}
		}

		// Token: 0x040026E4 RID: 9956
		private ExtensionDataObject extensionDataField;

		// Token: 0x040026E5 RID: 9957
		private string ComponentNameField;

		// Token: 0x040026E6 RID: 9958
		private string ErrorDescriptionField;

		// Token: 0x040026E7 RID: 9959
		private string ServerNameField;
	}
}
