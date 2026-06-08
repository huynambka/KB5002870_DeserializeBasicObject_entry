using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000596 RID: 1430
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "IndirectLicenseFilter", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class IndirectLicenseFilter : IExtensibleDataObject
	{
		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x0600344C RID: 13388 RVA: 0x001F7DF9 File Offset: 0x001F5FF9
		// (set) Token: 0x0600344D RID: 13389 RVA: 0x001F7E01 File Offset: 0x001F6001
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

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x0600344E RID: 13390 RVA: 0x001F7E0A File Offset: 0x001F600A
		// (set) Token: 0x0600344F RID: 13391 RVA: 0x001F7E12 File Offset: 0x001F6012
		[DataMember]
		public bool HasErrorsOnly
		{
			get
			{
				return this.HasErrorsOnlyField;
			}
			set
			{
				this.HasErrorsOnlyField = value;
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06003450 RID: 13392 RVA: 0x001F7E1B File Offset: 0x001F601B
		// (set) Token: 0x06003451 RID: 13393 RVA: 0x001F7E23 File Offset: 0x001F6023
		[DataMember]
		public Guid ReferenceObjectId
		{
			get
			{
				return this.ReferenceObjectIdField;
			}
			set
			{
				this.ReferenceObjectIdField = value;
			}
		}

		// Token: 0x0400237F RID: 9087
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002380 RID: 9088
		private bool HasErrorsOnlyField;

		// Token: 0x04002381 RID: 9089
		private Guid ReferenceObjectIdField;
	}
}
