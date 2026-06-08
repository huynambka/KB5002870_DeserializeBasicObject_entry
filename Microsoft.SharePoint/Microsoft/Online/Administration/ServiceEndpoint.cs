using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000603 RID: 1539
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ServiceEndpoint", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class ServiceEndpoint : IExtensibleDataObject
	{
		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06003897 RID: 14487 RVA: 0x001FA24F File Offset: 0x001F844F
		// (set) Token: 0x06003898 RID: 14488 RVA: 0x001FA257 File Offset: 0x001F8457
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

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06003899 RID: 14489 RVA: 0x001FA260 File Offset: 0x001F8460
		// (set) Token: 0x0600389A RID: 14490 RVA: 0x001FA268 File Offset: 0x001F8468
		[DataMember]
		public string Address
		{
			get
			{
				return this.AddressField;
			}
			set
			{
				this.AddressField = value;
			}
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x0600389B RID: 14491 RVA: 0x001FA271 File Offset: 0x001F8471
		// (set) Token: 0x0600389C RID: 14492 RVA: 0x001FA279 File Offset: 0x001F8479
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

		// Token: 0x04002687 RID: 9863
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002688 RID: 9864
		private string AddressField;

		// Token: 0x04002689 RID: 9865
		private string NameField;
	}
}
