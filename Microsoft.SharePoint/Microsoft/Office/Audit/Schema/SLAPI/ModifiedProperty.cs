using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI
{
	// Token: 0x0200031B RID: 795
	[DataContract]
	public class ModifiedProperty : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x0600261A RID: 9754 RVA: 0x001E9F45 File Offset: 0x001E8145
		// (set) Token: 0x0600261B RID: 9755 RVA: 0x001E9F4D File Offset: 0x001E814D
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Name { get; set; }

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x0600261C RID: 9756 RVA: 0x001E9F56 File Offset: 0x001E8156
		// (set) Token: 0x0600261D RID: 9757 RVA: 0x001E9F5E File Offset: 0x001E815E
		[DataMember(EmitDefaultValue = false, Name = "<OldValue>")]
		public string OldValue { get; set; }

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x0600261E RID: 9758 RVA: 0x001E9F67 File Offset: 0x001E8167
		// (set) Token: 0x0600261F RID: 9759 RVA: 0x001E9F6F File Offset: 0x001E816F
		[DataMember(EmitDefaultValue = false, Name = "<NewValue>")]
		public string NewValue { get; set; }

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06002620 RID: 9760 RVA: 0x001E9F78 File Offset: 0x001E8178
		// (set) Token: 0x06002621 RID: 9761 RVA: 0x001E9F80 File Offset: 0x001E8180
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002622 RID: 9762 RVA: 0x001E9F89 File Offset: 0x001E8189
		public virtual void Initialize()
		{
		}

		// Token: 0x06002623 RID: 9763 RVA: 0x001E9F8B File Offset: 0x001E818B
		public virtual void Validate()
		{
		}

		// Token: 0x06002624 RID: 9764 RVA: 0x001E9F8D File Offset: 0x001E818D
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
