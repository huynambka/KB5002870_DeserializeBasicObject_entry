using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox
{
	// Token: 0x020002FA RID: 762
	[DataContract]
	public class ExchangeItem : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06002542 RID: 9538 RVA: 0x001E96EB File Offset: 0x001E78EB
		// (set) Token: 0x06002543 RID: 9539 RVA: 0x001E96F3 File Offset: 0x001E78F3
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Id { get; set; }

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06002544 RID: 9540 RVA: 0x001E96FC File Offset: 0x001E78FC
		// (set) Token: 0x06002545 RID: 9541 RVA: 0x001E9704 File Offset: 0x001E7904
		[DataMember(EmitDefaultValue = false)]
		public string Subject { get; set; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06002546 RID: 9542 RVA: 0x001E970D File Offset: 0x001E790D
		// (set) Token: 0x06002547 RID: 9543 RVA: 0x001E9715 File Offset: 0x001E7915
		[DataMember(EmitDefaultValue = false)]
		public ExchangeFolder ParentFolder { get; set; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x001E971E File Offset: 0x001E791E
		// (set) Token: 0x06002549 RID: 9545 RVA: 0x001E9726 File Offset: 0x001E7926
		[DataMember(EmitDefaultValue = false)]
		public string Attachments { get; set; }

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x0600254A RID: 9546 RVA: 0x001E972F File Offset: 0x001E792F
		// (set) Token: 0x0600254B RID: 9547 RVA: 0x001E9737 File Offset: 0x001E7937
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600254C RID: 9548 RVA: 0x001E9740 File Offset: 0x001E7940
		public virtual void Initialize()
		{
			if (this.ParentFolder != null)
			{
				this.ParentFolder.Initialize();
			}
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x001E9755 File Offset: 0x001E7955
		public virtual void Validate()
		{
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x001E9757 File Offset: 0x001E7957
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
