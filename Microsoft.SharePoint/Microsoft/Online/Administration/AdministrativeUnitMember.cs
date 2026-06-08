using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005CB RID: 1483
	[DataContract(Name = "AdministrativeUnitMember", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AdministrativeUnitMember : IExtensibleDataObject
	{
		// Token: 0x17000FD2 RID: 4050
		// (get) Token: 0x06003639 RID: 13881 RVA: 0x001F8E47 File Offset: 0x001F7047
		// (set) Token: 0x0600363A RID: 13882 RVA: 0x001F8E4F File Offset: 0x001F704F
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

		// Token: 0x17000FD3 RID: 4051
		// (get) Token: 0x0600363B RID: 13883 RVA: 0x001F8E58 File Offset: 0x001F7058
		// (set) Token: 0x0600363C RID: 13884 RVA: 0x001F8E60 File Offset: 0x001F7060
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

		// Token: 0x17000FD4 RID: 4052
		// (get) Token: 0x0600363D RID: 13885 RVA: 0x001F8E69 File Offset: 0x001F7069
		// (set) Token: 0x0600363E RID: 13886 RVA: 0x001F8E71 File Offset: 0x001F7071
		[DataMember]
		public string EmailAddress
		{
			get
			{
				return this.EmailAddressField;
			}
			set
			{
				this.EmailAddressField = value;
			}
		}

		// Token: 0x17000FD5 RID: 4053
		// (get) Token: 0x0600363F RID: 13887 RVA: 0x001F8E7A File Offset: 0x001F707A
		// (set) Token: 0x06003640 RID: 13888 RVA: 0x001F8E82 File Offset: 0x001F7082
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

		// Token: 0x04002541 RID: 9537
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002542 RID: 9538
		private string DisplayNameField;

		// Token: 0x04002543 RID: 9539
		private string EmailAddressField;

		// Token: 0x04002544 RID: 9540
		private Guid? ObjectIdField;
	}
}
