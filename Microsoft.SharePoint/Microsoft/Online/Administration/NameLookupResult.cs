using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005FA RID: 1530
	[DataContract(Name = "NameLookupResult", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class NameLookupResult : IExtensibleDataObject
	{
		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x060037FE RID: 14334 RVA: 0x001F9D3E File Offset: 0x001F7F3E
		// (set) Token: 0x060037FF RID: 14335 RVA: 0x001F9D46 File Offset: 0x001F7F46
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

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06003800 RID: 14336 RVA: 0x001F9D4F File Offset: 0x001F7F4F
		// (set) Token: 0x06003801 RID: 14337 RVA: 0x001F9D57 File Offset: 0x001F7F57
		[DataMember]
		public Guid Identifier
		{
			get
			{
				return this.IdentifierField;
			}
			set
			{
				this.IdentifierField = value;
			}
		}

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06003802 RID: 14338 RVA: 0x001F9D60 File Offset: 0x001F7F60
		// (set) Token: 0x06003803 RID: 14339 RVA: 0x001F9D68 File Offset: 0x001F7F68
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

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x06003804 RID: 14340 RVA: 0x001F9D71 File Offset: 0x001F7F71
		// (set) Token: 0x06003805 RID: 14341 RVA: 0x001F9D79 File Offset: 0x001F7F79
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

		// Token: 0x04002634 RID: 9780
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002635 RID: 9781
		private Guid IdentifierField;

		// Token: 0x04002636 RID: 9782
		private string NameField;

		// Token: 0x04002637 RID: 9783
		private string ObjectTypeField;
	}
}
