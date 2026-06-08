using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002D6 RID: 726
	[DataContract]
	public class IdentityTypeValuePair : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x060023A5 RID: 9125 RVA: 0x001E885D File Offset: 0x001E6A5D
		// (set) Token: 0x060023A6 RID: 9126 RVA: 0x001E8865 File Offset: 0x001E6A65
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string ID { get; set; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x060023A7 RID: 9127 RVA: 0x001E886E File Offset: 0x001E6A6E
		// (set) Token: 0x060023A8 RID: 9128 RVA: 0x001E8876 File Offset: 0x001E6A76
		[DataMember(IsRequired = true)]
		public IdentityType Type { get; set; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x060023A9 RID: 9129 RVA: 0x001E887F File Offset: 0x001E6A7F
		// (set) Token: 0x060023AA RID: 9130 RVA: 0x001E8887 File Offset: 0x001E6A87
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060023AB RID: 9131 RVA: 0x001E8890 File Offset: 0x001E6A90
		public virtual void Initialize()
		{
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x001E8892 File Offset: 0x001E6A92
		public virtual void Validate()
		{
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x001E8894 File Offset: 0x001E6A94
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
