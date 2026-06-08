using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F5 RID: 1525
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "Role", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class Role : IExtensibleDataObject
	{
		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x060037D2 RID: 14290 RVA: 0x001F9BCA File Offset: 0x001F7DCA
		// (set) Token: 0x060037D3 RID: 14291 RVA: 0x001F9BD2 File Offset: 0x001F7DD2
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

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x060037D4 RID: 14292 RVA: 0x001F9BDB File Offset: 0x001F7DDB
		// (set) Token: 0x060037D5 RID: 14293 RVA: 0x001F9BE3 File Offset: 0x001F7DE3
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

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x060037D6 RID: 14294 RVA: 0x001F9BEC File Offset: 0x001F7DEC
		// (set) Token: 0x060037D7 RID: 14295 RVA: 0x001F9BF4 File Offset: 0x001F7DF4
		[DataMember]
		public bool? IsEnabled
		{
			get
			{
				return this.IsEnabledField;
			}
			set
			{
				this.IsEnabledField = value;
			}
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x060037D8 RID: 14296 RVA: 0x001F9BFD File Offset: 0x001F7DFD
		// (set) Token: 0x060037D9 RID: 14297 RVA: 0x001F9C05 File Offset: 0x001F7E05
		[DataMember]
		public bool? IsSystem
		{
			get
			{
				return this.IsSystemField;
			}
			set
			{
				this.IsSystemField = value;
			}
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x060037DA RID: 14298 RVA: 0x001F9C0E File Offset: 0x001F7E0E
		// (set) Token: 0x060037DB RID: 14299 RVA: 0x001F9C16 File Offset: 0x001F7E16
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

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x060037DC RID: 14300 RVA: 0x001F9C1F File Offset: 0x001F7E1F
		// (set) Token: 0x060037DD RID: 14301 RVA: 0x001F9C27 File Offset: 0x001F7E27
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

		// Token: 0x04002619 RID: 9753
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400261A RID: 9754
		private string DescriptionField;

		// Token: 0x0400261B RID: 9755
		private bool? IsEnabledField;

		// Token: 0x0400261C RID: 9756
		private bool? IsSystemField;

		// Token: 0x0400261D RID: 9757
		private string NameField;

		// Token: 0x0400261E RID: 9758
		private Guid? ObjectIdField;
	}
}
