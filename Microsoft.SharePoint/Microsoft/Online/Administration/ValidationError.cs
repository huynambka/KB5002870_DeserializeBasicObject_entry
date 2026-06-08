using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A8 RID: 1448
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ValidationError", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class ValidationError : IExtensibleDataObject
	{
		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x060034E7 RID: 13543 RVA: 0x001F8319 File Offset: 0x001F6519
		// (set) Token: 0x060034E8 RID: 13544 RVA: 0x001F8321 File Offset: 0x001F6521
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

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x060034E9 RID: 13545 RVA: 0x001F832A File Offset: 0x001F652A
		// (set) Token: 0x060034EA RID: 13546 RVA: 0x001F8332 File Offset: 0x001F6532
		[DataMember]
		public XmlElement ErrorDetail
		{
			get
			{
				return this.ErrorDetailField;
			}
			set
			{
				this.ErrorDetailField = value;
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x060034EB RID: 13547 RVA: 0x001F833B File Offset: 0x001F653B
		// (set) Token: 0x060034EC RID: 13548 RVA: 0x001F8343 File Offset: 0x001F6543
		[DataMember]
		public bool Resolved
		{
			get
			{
				return this.ResolvedField;
			}
			set
			{
				this.ResolvedField = value;
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x060034ED RID: 13549 RVA: 0x001F834C File Offset: 0x001F654C
		// (set) Token: 0x060034EE RID: 13550 RVA: 0x001F8354 File Offset: 0x001F6554
		[DataMember]
		public string ServiceInstance
		{
			get
			{
				return this.ServiceInstanceField;
			}
			set
			{
				this.ServiceInstanceField = value;
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x060034EF RID: 13551 RVA: 0x001F835D File Offset: 0x001F655D
		// (set) Token: 0x060034F0 RID: 13552 RVA: 0x001F8365 File Offset: 0x001F6565
		[DataMember]
		public DateTime Timestamp
		{
			get
			{
				return this.TimestampField;
			}
			set
			{
				this.TimestampField = value;
			}
		}

		// Token: 0x040023E7 RID: 9191
		private ExtensionDataObject extensionDataField;

		// Token: 0x040023E8 RID: 9192
		private XmlElement ErrorDetailField;

		// Token: 0x040023E9 RID: 9193
		private bool ResolvedField;

		// Token: 0x040023EA RID: 9194
		private string ServiceInstanceField;

		// Token: 0x040023EB RID: 9195
		private DateTime TimestampField;
	}
}
