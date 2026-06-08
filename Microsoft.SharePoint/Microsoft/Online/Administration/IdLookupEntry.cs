using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C4 RID: 1476
	[DebuggerStepThrough]
	[DataContract(Name = "IdLookupEntry", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class IdLookupEntry : IExtensibleDataObject
	{
		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06003619 RID: 13849 RVA: 0x001F8D39 File Offset: 0x001F6F39
		// (set) Token: 0x0600361A RID: 13850 RVA: 0x001F8D41 File Offset: 0x001F6F41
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

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x0600361B RID: 13851 RVA: 0x001F8D4A File Offset: 0x001F6F4A
		// (set) Token: 0x0600361C RID: 13852 RVA: 0x001F8D52 File Offset: 0x001F6F52
		[DataMember]
		public string[] ObjectTypes
		{
			get
			{
				return this.ObjectTypesField;
			}
			set
			{
				this.ObjectTypesField = value;
			}
		}

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x0600361D RID: 13853 RVA: 0x001F8D5B File Offset: 0x001F6F5B
		// (set) Token: 0x0600361E RID: 13854 RVA: 0x001F8D63 File Offset: 0x001F6F63
		[DataMember]
		public string PrincipalName
		{
			get
			{
				return this.PrincipalNameField;
			}
			set
			{
				this.PrincipalNameField = value;
			}
		}

		// Token: 0x04002520 RID: 9504
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002521 RID: 9505
		private string[] ObjectTypesField;

		// Token: 0x04002522 RID: 9506
		private string PrincipalNameField;
	}
}
