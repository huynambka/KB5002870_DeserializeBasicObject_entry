using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x02000328 RID: 808
	[DataContract]
	public class SharePointDocumentMetaDataInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x060026CA RID: 9930 RVA: 0x001EA4AD File Offset: 0x001E86AD
		// (set) Token: 0x060026CB RID: 9931 RVA: 0x001EA4B5 File Offset: 0x001E86B5
		[DataMember(EmitDefaultValue = false, Name = "<DocumentLastModifier>")]
		public string DocumentLastModifier { get; set; }

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x060026CC RID: 9932 RVA: 0x001EA4BE File Offset: 0x001E86BE
		// (set) Token: 0x060026CD RID: 9933 RVA: 0x001EA4C6 File Offset: 0x001E86C6
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ItemCreationTime { get; set; }

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x060026CE RID: 9934 RVA: 0x001EA4CF File Offset: 0x001E86CF
		// (set) Token: 0x060026CF RID: 9935 RVA: 0x001EA4D7 File Offset: 0x001E86D7
		[DataMember(EmitDefaultValue = false)]
		public Guid? SiteCollectionGuid { get; set; }

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x001EA4E0 File Offset: 0x001E86E0
		// (set) Token: 0x060026D1 RID: 9937 RVA: 0x001EA4E8 File Offset: 0x001E86E8
		[DataMember(EmitDefaultValue = false, Name = "<SiteCollectionUrl>")]
		public string SiteCollectionUrl { get; set; }

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x060026D2 RID: 9938 RVA: 0x001EA4F1 File Offset: 0x001E86F1
		// (set) Token: 0x060026D3 RID: 9939 RVA: 0x001EA4F9 File Offset: 0x001E86F9
		[DataMember(EmitDefaultValue = false, Name = "<FileName>")]
		public string FileName { get; set; }

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x060026D4 RID: 9940 RVA: 0x001EA502 File Offset: 0x001E8702
		// (set) Token: 0x060026D5 RID: 9941 RVA: 0x001EA50A File Offset: 0x001E870A
		[DataMember(EmitDefaultValue = false, Name = "<FileOwner>")]
		public string FileOwner { get; set; }

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x001EA513 File Offset: 0x001E8713
		// (set) Token: 0x060026D7 RID: 9943 RVA: 0x001EA51B File Offset: 0x001E871B
		[DataMember(EmitDefaultValue = false, Name = "<FilePathUrl>")]
		public string FilePathUrl { get; set; }

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x060026D8 RID: 9944 RVA: 0x001EA524 File Offset: 0x001E8724
		// (set) Token: 0x060026D9 RID: 9945 RVA: 0x001EA52C File Offset: 0x001E872C
		[DataMember(EmitDefaultValue = false)]
		public Guid? UniqueID { get; set; }

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x001EA535 File Offset: 0x001E8735
		// (set) Token: 0x060026DB RID: 9947 RVA: 0x001EA53D File Offset: 0x001E873D
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ItemLastModifiedTime { get; set; }

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x060026DC RID: 9948 RVA: 0x001EA546 File Offset: 0x001E8746
		// (set) Token: 0x060026DD RID: 9949 RVA: 0x001EA54E File Offset: 0x001E874E
		[DataMember(EmitDefaultValue = false)]
		public List<string> SharedWith { get; set; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x001EA557 File Offset: 0x001E8757
		// (set) Token: 0x060026DF RID: 9951 RVA: 0x001EA55F File Offset: 0x001E875F
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060026E0 RID: 9952 RVA: 0x001EA568 File Offset: 0x001E8768
		public virtual void Initialize()
		{
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x001EA56A File Offset: 0x001E876A
		public virtual void Validate()
		{
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x001EA56C File Offset: 0x001E876C
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
