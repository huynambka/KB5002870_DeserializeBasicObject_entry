using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005CE RID: 1486
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "PartnerContract", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class PartnerContract : IExtensibleDataObject
	{
		// Token: 0x17000FEF RID: 4079
		// (get) Token: 0x06003676 RID: 13942 RVA: 0x001F904C File Offset: 0x001F724C
		// (set) Token: 0x06003677 RID: 13943 RVA: 0x001F9054 File Offset: 0x001F7254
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

		// Token: 0x17000FF0 RID: 4080
		// (get) Token: 0x06003678 RID: 13944 RVA: 0x001F905D File Offset: 0x001F725D
		// (set) Token: 0x06003679 RID: 13945 RVA: 0x001F9065 File Offset: 0x001F7265
		[DataMember]
		public ContractType? ContractType
		{
			get
			{
				return this.ContractTypeField;
			}
			set
			{
				this.ContractTypeField = value;
			}
		}

		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x0600367A RID: 13946 RVA: 0x001F906E File Offset: 0x001F726E
		// (set) Token: 0x0600367B RID: 13947 RVA: 0x001F9076 File Offset: 0x001F7276
		[DataMember]
		public string DefaultDomainName
		{
			get
			{
				return this.DefaultDomainNameField;
			}
			set
			{
				this.DefaultDomainNameField = value;
			}
		}

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x0600367C RID: 13948 RVA: 0x001F907F File Offset: 0x001F727F
		// (set) Token: 0x0600367D RID: 13949 RVA: 0x001F9087 File Offset: 0x001F7287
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

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x0600367E RID: 13950 RVA: 0x001F9090 File Offset: 0x001F7290
		// (set) Token: 0x0600367F RID: 13951 RVA: 0x001F9098 File Offset: 0x001F7298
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

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06003680 RID: 13952 RVA: 0x001F90A1 File Offset: 0x001F72A1
		// (set) Token: 0x06003681 RID: 13953 RVA: 0x001F90A9 File Offset: 0x001F72A9
		[DataMember]
		public Guid PartnerContext
		{
			get
			{
				return this.PartnerContextField;
			}
			set
			{
				this.PartnerContextField = value;
			}
		}

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06003682 RID: 13954 RVA: 0x001F90B2 File Offset: 0x001F72B2
		// (set) Token: 0x06003683 RID: 13955 RVA: 0x001F90BA File Offset: 0x001F72BA
		[DataMember]
		public Guid TenantId
		{
			get
			{
				return this.TenantIdField;
			}
			set
			{
				this.TenantIdField = value;
			}
		}

		// Token: 0x0400255E RID: 9566
		private ExtensionDataObject extensionDataField;

		// Token: 0x0400255F RID: 9567
		private ContractType? ContractTypeField;

		// Token: 0x04002560 RID: 9568
		private string DefaultDomainNameField;

		// Token: 0x04002561 RID: 9569
		private string NameField;

		// Token: 0x04002562 RID: 9570
		private Guid ObjectIdField;

		// Token: 0x04002563 RID: 9571
		private Guid PartnerContextField;

		// Token: 0x04002564 RID: 9572
		private Guid TenantIdField;
	}
}
