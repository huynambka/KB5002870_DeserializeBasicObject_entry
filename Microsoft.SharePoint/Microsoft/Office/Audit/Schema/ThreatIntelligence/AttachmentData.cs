using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ThreatIntelligence
{
	// Token: 0x02000373 RID: 883
	[DataContract]
	public class AttachmentData : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x060029CC RID: 10700 RVA: 0x001EC1C2 File Offset: 0x001EA3C2
		// (set) Token: 0x060029CD RID: 10701 RVA: 0x001EC1CA File Offset: 0x001EA3CA
		[DataMember(EmitDefaultValue = false)]
		public string FileName { get; set; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x060029CE RID: 10702 RVA: 0x001EC1D3 File Offset: 0x001EA3D3
		// (set) Token: 0x060029CF RID: 10703 RVA: 0x001EC1DB File Offset: 0x001EA3DB
		[DataMember(EmitDefaultValue = false)]
		public string FileType { get; set; }

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x060029D0 RID: 10704 RVA: 0x001EC1E4 File Offset: 0x001EA3E4
		// (set) Token: 0x060029D1 RID: 10705 RVA: 0x001EC1EC File Offset: 0x001EA3EC
		[DataMember(EmitDefaultValue = false)]
		public string SHA256 { get; set; }

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x060029D2 RID: 10706 RVA: 0x001EC1F5 File Offset: 0x001EA3F5
		// (set) Token: 0x060029D3 RID: 10707 RVA: 0x001EC1FD File Offset: 0x001EA3FD
		[DataMember(EmitDefaultValue = false)]
		public string MalwareFamily { get; set; }

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x060029D4 RID: 10708 RVA: 0x001EC206 File Offset: 0x001EA406
		// (set) Token: 0x060029D5 RID: 10709 RVA: 0x001EC20E File Offset: 0x001EA40E
		[DataMember(EmitDefaultValue = false)]
		public int? FileVerdict { get; set; }

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x001EC217 File Offset: 0x001EA417
		// (set) Token: 0x060029D7 RID: 10711 RVA: 0x001EC21F File Offset: 0x001EA41F
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060029D8 RID: 10712 RVA: 0x001EC228 File Offset: 0x001EA428
		public virtual void Initialize()
		{
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x001EC22A File Offset: 0x001EA42A
		public virtual void Validate()
		{
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x001EC22C File Offset: 0x001EA42C
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
