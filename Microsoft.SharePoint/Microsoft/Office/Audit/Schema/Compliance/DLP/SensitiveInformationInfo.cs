using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E1 RID: 737
	[DataContract]
	public class SensitiveInformationInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x060023D5 RID: 9173 RVA: 0x001E89F1 File Offset: 0x001E6BF1
		// (set) Token: 0x060023D6 RID: 9174 RVA: 0x001E89F9 File Offset: 0x001E6BF9
		[DataMember(EmitDefaultValue = false)]
		public Guid? SensitiveType { get; set; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x060023D7 RID: 9175 RVA: 0x001E8A02 File Offset: 0x001E6C02
		// (set) Token: 0x060023D8 RID: 9176 RVA: 0x001E8A0A File Offset: 0x001E6C0A
		[DataMember(EmitDefaultValue = false)]
		public int? Count { get; set; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x060023D9 RID: 9177 RVA: 0x001E8A13 File Offset: 0x001E6C13
		// (set) Token: 0x060023DA RID: 9178 RVA: 0x001E8A1B File Offset: 0x001E6C1B
		[DataMember(EmitDefaultValue = false)]
		public int? UniqueCount { get; set; }

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x060023DB RID: 9179 RVA: 0x001E8A24 File Offset: 0x001E6C24
		// (set) Token: 0x060023DC RID: 9180 RVA: 0x001E8A2C File Offset: 0x001E6C2C
		[DataMember(EmitDefaultValue = false)]
		public int? Confidence { get; set; }

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x060023DD RID: 9181 RVA: 0x001E8A35 File Offset: 0x001E6C35
		// (set) Token: 0x060023DE RID: 9182 RVA: 0x001E8A3D File Offset: 0x001E6C3D
		[DataMember(EmitDefaultValue = false)]
		public string Location { get; set; }

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x060023DF RID: 9183 RVA: 0x001E8A46 File Offset: 0x001E6C46
		// (set) Token: 0x060023E0 RID: 9184 RVA: 0x001E8A4E File Offset: 0x001E6C4E
		[DataMember(EmitDefaultValue = false)]
		public SensitiveInformationDetectionsInfo SensitiveInformationDetections { get; set; }

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x060023E1 RID: 9185 RVA: 0x001E8A57 File Offset: 0x001E6C57
		// (set) Token: 0x060023E2 RID: 9186 RVA: 0x001E8A5F File Offset: 0x001E6C5F
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060023E3 RID: 9187 RVA: 0x001E8A68 File Offset: 0x001E6C68
		public virtual void Initialize()
		{
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x001E8A6A File Offset: 0x001E6C6A
		public virtual void Validate()
		{
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x001E8A6C File Offset: 0x001E6C6C
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
