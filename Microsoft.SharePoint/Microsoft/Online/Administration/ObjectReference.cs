using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005FD RID: 1533
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ObjectReference", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class ObjectReference : IExtensibleDataObject
	{
		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06003813 RID: 14355 RVA: 0x001F9DEF File Offset: 0x001F7FEF
		// (set) Token: 0x06003814 RID: 14356 RVA: 0x001F9DF7 File Offset: 0x001F7FF7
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

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06003815 RID: 14357 RVA: 0x001F9E00 File Offset: 0x001F8000
		// (set) Token: 0x06003816 RID: 14358 RVA: 0x001F9E08 File Offset: 0x001F8008
		[DataMember]
		public Guid ObjectId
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

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x06003817 RID: 14359 RVA: 0x001F9E11 File Offset: 0x001F8011
		// (set) Token: 0x06003818 RID: 14360 RVA: 0x001F9E19 File Offset: 0x001F8019
		[DataMember]
		public string ObjectType
		{
			get
			{
				return this.ObjectTypeField;
			}
			set
			{
				this.ObjectTypeField = value;
			}
		}

		// Token: 0x0400263D RID: 9789
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400263E RID: 9790
		private Guid ObjectIdField;

		// Token: 0x0400263F RID: 9791
		private string ObjectTypeField;
	}
}
