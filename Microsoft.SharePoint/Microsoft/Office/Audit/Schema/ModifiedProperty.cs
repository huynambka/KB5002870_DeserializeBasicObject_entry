using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x020002D2 RID: 722
	[DataContract]
	public class ModifiedProperty : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x001E864A File Offset: 0x001E684A
		// (set) Token: 0x0600237C RID: 9084 RVA: 0x001E8652 File Offset: 0x001E6852
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Name { get; set; }

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x0600237D RID: 9085 RVA: 0x001E865B File Offset: 0x001E685B
		// (set) Token: 0x0600237E RID: 9086 RVA: 0x001E8663 File Offset: 0x001E6863
		[DataMember(EmitDefaultValue = false)]
		public string OldValue { get; set; }

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x0600237F RID: 9087 RVA: 0x001E866C File Offset: 0x001E686C
		// (set) Token: 0x06002380 RID: 9088 RVA: 0x001E8674 File Offset: 0x001E6874
		[DataMember(EmitDefaultValue = false)]
		public string NewValue { get; set; }

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06002381 RID: 9089 RVA: 0x001E867D File Offset: 0x001E687D
		// (set) Token: 0x06002382 RID: 9090 RVA: 0x001E8685 File Offset: 0x001E6885
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002383 RID: 9091 RVA: 0x001E868E File Offset: 0x001E688E
		public virtual void Initialize()
		{
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x001E8690 File Offset: 0x001E6890
		public virtual void Validate()
		{
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x001E8692 File Offset: 0x001E6892
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
