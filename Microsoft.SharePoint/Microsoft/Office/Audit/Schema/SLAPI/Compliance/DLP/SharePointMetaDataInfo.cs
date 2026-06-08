using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x02000323 RID: 803
	[DataContract]
	public class SharePointMetaDataInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06002689 RID: 9865 RVA: 0x001EA299 File Offset: 0x001E8499
		// (set) Token: 0x0600268A RID: 9866 RVA: 0x001EA2A1 File Offset: 0x001E84A1
		[DataMember(EmitDefaultValue = false, Name = "<From>")]
		public string From { get; set; }

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x0600268B RID: 9867 RVA: 0x001EA2AA File Offset: 0x001E84AA
		// (set) Token: 0x0600268C RID: 9868 RVA: 0x001EA2B2 File Offset: 0x001E84B2
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ItemCreationTime { get; set; }

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x0600268D RID: 9869 RVA: 0x001EA2BB File Offset: 0x001E84BB
		// (set) Token: 0x0600268E RID: 9870 RVA: 0x001EA2C3 File Offset: 0x001E84C3
		[DataMember(EmitDefaultValue = false)]
		public Guid? SiteCollectionGuid { get; set; }

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x0600268F RID: 9871 RVA: 0x001EA2CC File Offset: 0x001E84CC
		// (set) Token: 0x06002690 RID: 9872 RVA: 0x001EA2D4 File Offset: 0x001E84D4
		[DataMember(EmitDefaultValue = false, Name = "<SiteCollectionUrl>")]
		public string SiteCollectionUrl { get; set; }

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06002691 RID: 9873 RVA: 0x001EA2DD File Offset: 0x001E84DD
		// (set) Token: 0x06002692 RID: 9874 RVA: 0x001EA2E5 File Offset: 0x001E84E5
		[DataMember(EmitDefaultValue = false, Name = "<FileName>")]
		public string FileName { get; set; }

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06002693 RID: 9875 RVA: 0x001EA2EE File Offset: 0x001E84EE
		// (set) Token: 0x06002694 RID: 9876 RVA: 0x001EA2F6 File Offset: 0x001E84F6
		[DataMember(EmitDefaultValue = false, Name = "<FileOwner>")]
		public string FileOwner { get; set; }

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06002695 RID: 9877 RVA: 0x001EA2FF File Offset: 0x001E84FF
		// (set) Token: 0x06002696 RID: 9878 RVA: 0x001EA307 File Offset: 0x001E8507
		[DataMember(EmitDefaultValue = false, Name = "<FilePathUrl>")]
		public string FilePathUrl { get; set; }

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06002697 RID: 9879 RVA: 0x001EA310 File Offset: 0x001E8510
		// (set) Token: 0x06002698 RID: 9880 RVA: 0x001EA318 File Offset: 0x001E8518
		[DataMember(EmitDefaultValue = false)]
		public Guid? UniqueID { get; set; }

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002699 RID: 9881 RVA: 0x001EA321 File Offset: 0x001E8521
		// (set) Token: 0x0600269A RID: 9882 RVA: 0x001EA329 File Offset: 0x001E8529
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ItemLastModifiedTime { get; set; }

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x0600269B RID: 9883 RVA: 0x001EA332 File Offset: 0x001E8532
		// (set) Token: 0x0600269C RID: 9884 RVA: 0x001EA33A File Offset: 0x001E853A
		[DataMember(EmitDefaultValue = false)]
		public List<string> SharedWith { get; set; }

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x0600269D RID: 9885 RVA: 0x001EA343 File Offset: 0x001E8543
		// (set) Token: 0x0600269E RID: 9886 RVA: 0x001EA34B File Offset: 0x001E854B
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600269F RID: 9887 RVA: 0x001EA354 File Offset: 0x001E8554
		public virtual void Initialize()
		{
		}

		// Token: 0x060026A0 RID: 9888 RVA: 0x001EA356 File Offset: 0x001E8556
		public virtual void Validate()
		{
		}

		// Token: 0x060026A1 RID: 9889 RVA: 0x001EA358 File Offset: 0x001E8558
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
