using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002EA RID: 746
	[DataContract]
	public class SharePointMetaDataInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06002451 RID: 9297 RVA: 0x001E8DDC File Offset: 0x001E6FDC
		// (set) Token: 0x06002452 RID: 9298 RVA: 0x001E8DE4 File Offset: 0x001E6FE4
		[DataMember(EmitDefaultValue = false)]
		public string From { get; set; }

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06002453 RID: 9299 RVA: 0x001E8DED File Offset: 0x001E6FED
		// (set) Token: 0x06002454 RID: 9300 RVA: 0x001E8DF5 File Offset: 0x001E6FF5
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ItemCreationTime { get; set; }

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06002455 RID: 9301 RVA: 0x001E8DFE File Offset: 0x001E6FFE
		// (set) Token: 0x06002456 RID: 9302 RVA: 0x001E8E06 File Offset: 0x001E7006
		[DataMember(EmitDefaultValue = false)]
		public Guid? SiteCollectionGuid { get; set; }

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06002457 RID: 9303 RVA: 0x001E8E0F File Offset: 0x001E700F
		// (set) Token: 0x06002458 RID: 9304 RVA: 0x001E8E17 File Offset: 0x001E7017
		[DataMember(EmitDefaultValue = false)]
		public string SiteCollectionUrl { get; set; }

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06002459 RID: 9305 RVA: 0x001E8E20 File Offset: 0x001E7020
		// (set) Token: 0x0600245A RID: 9306 RVA: 0x001E8E28 File Offset: 0x001E7028
		[DataMember(EmitDefaultValue = false)]
		public string FileName { get; set; }

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x0600245B RID: 9307 RVA: 0x001E8E31 File Offset: 0x001E7031
		// (set) Token: 0x0600245C RID: 9308 RVA: 0x001E8E39 File Offset: 0x001E7039
		[DataMember(EmitDefaultValue = false)]
		public string FileOwner { get; set; }

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x0600245D RID: 9309 RVA: 0x001E8E42 File Offset: 0x001E7042
		// (set) Token: 0x0600245E RID: 9310 RVA: 0x001E8E4A File Offset: 0x001E704A
		[DataMember(EmitDefaultValue = false)]
		public string FilePathUrl { get; set; }

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x0600245F RID: 9311 RVA: 0x001E8E53 File Offset: 0x001E7053
		// (set) Token: 0x06002460 RID: 9312 RVA: 0x001E8E5B File Offset: 0x001E705B
		[DataMember(EmitDefaultValue = false)]
		public Guid? UniqueID { get; set; }

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x001E8E64 File Offset: 0x001E7064
		// (set) Token: 0x06002462 RID: 9314 RVA: 0x001E8E6C File Offset: 0x001E706C
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ItemLastModifiedTime { get; set; }

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x001E8E75 File Offset: 0x001E7075
		// (set) Token: 0x06002464 RID: 9316 RVA: 0x001E8E7D File Offset: 0x001E707D
		[DataMember(EmitDefaultValue = false)]
		public List<string> SharedWith { get; set; }

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x001E8E86 File Offset: 0x001E7086
		// (set) Token: 0x06002466 RID: 9318 RVA: 0x001E8E8E File Offset: 0x001E708E
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002467 RID: 9319 RVA: 0x001E8E97 File Offset: 0x001E7097
		public virtual void Initialize()
		{
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x001E8E99 File Offset: 0x001E7099
		public virtual void Validate()
		{
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x001E8E9B File Offset: 0x001E709B
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
