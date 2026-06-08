using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.ThreatIntelligence
{
	// Token: 0x02000375 RID: 885
	[DataContract]
	public class AttachmentData : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x060029F4 RID: 10740 RVA: 0x001EC320 File Offset: 0x001EA520
		// (set) Token: 0x060029F5 RID: 10741 RVA: 0x001EC328 File Offset: 0x001EA528
		[DataMember(EmitDefaultValue = false)]
		public string FileName { get; set; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x060029F6 RID: 10742 RVA: 0x001EC331 File Offset: 0x001EA531
		// (set) Token: 0x060029F7 RID: 10743 RVA: 0x001EC339 File Offset: 0x001EA539
		[DataMember(EmitDefaultValue = false)]
		public string FileType { get; set; }

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x060029F8 RID: 10744 RVA: 0x001EC342 File Offset: 0x001EA542
		// (set) Token: 0x060029F9 RID: 10745 RVA: 0x001EC34A File Offset: 0x001EA54A
		[DataMember(EmitDefaultValue = false)]
		public string SHA256 { get; set; }

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x060029FA RID: 10746 RVA: 0x001EC353 File Offset: 0x001EA553
		// (set) Token: 0x060029FB RID: 10747 RVA: 0x001EC35B File Offset: 0x001EA55B
		[DataMember(EmitDefaultValue = false)]
		public string MalwareFamily { get; set; }

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x060029FC RID: 10748 RVA: 0x001EC364 File Offset: 0x001EA564
		// (set) Token: 0x060029FD RID: 10749 RVA: 0x001EC36C File Offset: 0x001EA56C
		[DataMember(EmitDefaultValue = false)]
		public int? FileVerdict { get; set; }

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x060029FE RID: 10750 RVA: 0x001EC375 File Offset: 0x001EA575
		// (set) Token: 0x060029FF RID: 10751 RVA: 0x001EC37D File Offset: 0x001EA57D
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002A00 RID: 10752 RVA: 0x001EC386 File Offset: 0x001EA586
		public virtual void Initialize()
		{
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x001EC388 File Offset: 0x001EA588
		public virtual void Validate()
		{
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x001EC38A File Offset: 0x001EA58A
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
