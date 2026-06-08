using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002EC RID: 748
	[DataContract]
	public class SensitiveInformation : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06002470 RID: 9328 RVA: 0x001E8ED4 File Offset: 0x001E70D4
		// (set) Token: 0x06002471 RID: 9329 RVA: 0x001E8EDC File Offset: 0x001E70DC
		[DataMember(EmitDefaultValue = false)]
		public Guid? SensitiveType { get; set; }

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06002472 RID: 9330 RVA: 0x001E8EE5 File Offset: 0x001E70E5
		// (set) Token: 0x06002473 RID: 9331 RVA: 0x001E8EED File Offset: 0x001E70ED
		[DataMember(EmitDefaultValue = false)]
		public int? Count { get; set; }

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06002474 RID: 9332 RVA: 0x001E8EF6 File Offset: 0x001E70F6
		// (set) Token: 0x06002475 RID: 9333 RVA: 0x001E8EFE File Offset: 0x001E70FE
		[DataMember(EmitDefaultValue = false)]
		public int? UniqueCount { get; set; }

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x001E8F07 File Offset: 0x001E7107
		// (set) Token: 0x06002477 RID: 9335 RVA: 0x001E8F0F File Offset: 0x001E710F
		[DataMember(EmitDefaultValue = false)]
		public int? Confidence { get; set; }

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06002478 RID: 9336 RVA: 0x001E8F18 File Offset: 0x001E7118
		// (set) Token: 0x06002479 RID: 9337 RVA: 0x001E8F20 File Offset: 0x001E7120
		[DataMember(EmitDefaultValue = false)]
		public string Location { get; set; }

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x0600247A RID: 9338 RVA: 0x001E8F29 File Offset: 0x001E7129
		// (set) Token: 0x0600247B RID: 9339 RVA: 0x001E8F31 File Offset: 0x001E7131
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600247C RID: 9340 RVA: 0x001E8F3A File Offset: 0x001E713A
		public virtual void Initialize()
		{
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x001E8F3C File Offset: 0x001E713C
		public virtual void Validate()
		{
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x001E8F3E File Offset: 0x001E713E
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
