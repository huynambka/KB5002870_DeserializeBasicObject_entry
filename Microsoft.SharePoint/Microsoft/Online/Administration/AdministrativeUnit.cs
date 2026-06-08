using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005CA RID: 1482
	[DataContract(Name = "AdministrativeUnit", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AdministrativeUnit : IExtensibleDataObject
	{
		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06003630 RID: 13872 RVA: 0x001F8DFB File Offset: 0x001F6FFB
		// (set) Token: 0x06003631 RID: 13873 RVA: 0x001F8E03 File Offset: 0x001F7003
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

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06003632 RID: 13874 RVA: 0x001F8E0C File Offset: 0x001F700C
		// (set) Token: 0x06003633 RID: 13875 RVA: 0x001F8E14 File Offset: 0x001F7014
		[DataMember]
		public string Description
		{
			get
			{
				return this.DescriptionField;
			}
			set
			{
				this.DescriptionField = value;
			}
		}

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06003634 RID: 13876 RVA: 0x001F8E1D File Offset: 0x001F701D
		// (set) Token: 0x06003635 RID: 13877 RVA: 0x001F8E25 File Offset: 0x001F7025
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

		// Token: 0x17000FD1 RID: 4049
		// (get) Token: 0x06003636 RID: 13878 RVA: 0x001F8E2E File Offset: 0x001F702E
		// (set) Token: 0x06003637 RID: 13879 RVA: 0x001F8E36 File Offset: 0x001F7036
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

		// Token: 0x0400253D RID: 9533
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400253E RID: 9534
		private string DescriptionField;

		// Token: 0x0400253F RID: 9535
		private string DisplayNameField;

		// Token: 0x04002540 RID: 9536
		private Guid? ObjectIdField;
	}
}
