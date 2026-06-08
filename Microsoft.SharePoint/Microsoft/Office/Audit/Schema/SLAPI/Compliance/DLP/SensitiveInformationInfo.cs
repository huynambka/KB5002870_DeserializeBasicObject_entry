using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x0200031D RID: 797
	[DataContract]
	public class SensitiveInformationInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x001EA001 File Offset: 0x001E8201
		// (set) Token: 0x06002632 RID: 9778 RVA: 0x001EA009 File Offset: 0x001E8209
		[DataMember(EmitDefaultValue = false)]
		public Guid? SensitiveType { get; set; }

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x001EA012 File Offset: 0x001E8212
		// (set) Token: 0x06002634 RID: 9780 RVA: 0x001EA01A File Offset: 0x001E821A
		[DataMember(EmitDefaultValue = false)]
		public int? Count { get; set; }

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x001EA023 File Offset: 0x001E8223
		// (set) Token: 0x06002636 RID: 9782 RVA: 0x001EA02B File Offset: 0x001E822B
		[DataMember(EmitDefaultValue = false)]
		public int? UniqueCount { get; set; }

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06002637 RID: 9783 RVA: 0x001EA034 File Offset: 0x001E8234
		// (set) Token: 0x06002638 RID: 9784 RVA: 0x001EA03C File Offset: 0x001E823C
		[DataMember(EmitDefaultValue = false)]
		public int? Confidence { get; set; }

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06002639 RID: 9785 RVA: 0x001EA045 File Offset: 0x001E8245
		// (set) Token: 0x0600263A RID: 9786 RVA: 0x001EA04D File Offset: 0x001E824D
		[DataMember(EmitDefaultValue = false)]
		public string Location { get; set; }

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x0600263B RID: 9787 RVA: 0x001EA056 File Offset: 0x001E8256
		// (set) Token: 0x0600263C RID: 9788 RVA: 0x001EA05E File Offset: 0x001E825E
		[DataMember(EmitDefaultValue = false, Name = "<SensitiveInformationDetections>")]
		public SensitiveInformationDetectionsInfo SensitiveInformationDetections { get; set; }

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x0600263D RID: 9789 RVA: 0x001EA067 File Offset: 0x001E8267
		// (set) Token: 0x0600263E RID: 9790 RVA: 0x001EA06F File Offset: 0x001E826F
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600263F RID: 9791 RVA: 0x001EA078 File Offset: 0x001E8278
		public virtual void Initialize()
		{
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x001EA07A File Offset: 0x001E827A
		public virtual void Validate()
		{
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x001EA07C File Offset: 0x001E827C
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
