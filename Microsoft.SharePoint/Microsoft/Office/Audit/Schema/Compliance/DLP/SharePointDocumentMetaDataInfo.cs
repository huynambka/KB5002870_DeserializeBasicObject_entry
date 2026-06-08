using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002EF RID: 751
	[DataContract]
	public class SharePointDocumentMetaDataInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06002493 RID: 9363 RVA: 0x001E8FF9 File Offset: 0x001E71F9
		// (set) Token: 0x06002494 RID: 9364 RVA: 0x001E9001 File Offset: 0x001E7201
		[DataMember(EmitDefaultValue = false)]
		public string DocumentLastModifier { get; set; }

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06002495 RID: 9365 RVA: 0x001E900A File Offset: 0x001E720A
		// (set) Token: 0x06002496 RID: 9366 RVA: 0x001E9012 File Offset: 0x001E7212
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ItemCreationTime { get; set; }

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x001E901B File Offset: 0x001E721B
		// (set) Token: 0x06002498 RID: 9368 RVA: 0x001E9023 File Offset: 0x001E7223
		[DataMember(EmitDefaultValue = false)]
		public Guid? SiteCollectionGuid { get; set; }

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06002499 RID: 9369 RVA: 0x001E902C File Offset: 0x001E722C
		// (set) Token: 0x0600249A RID: 9370 RVA: 0x001E9034 File Offset: 0x001E7234
		[DataMember(EmitDefaultValue = false)]
		public string SiteCollectionUrl { get; set; }

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x0600249B RID: 9371 RVA: 0x001E903D File Offset: 0x001E723D
		// (set) Token: 0x0600249C RID: 9372 RVA: 0x001E9045 File Offset: 0x001E7245
		[DataMember(EmitDefaultValue = false)]
		public string FileName { get; set; }

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x0600249D RID: 9373 RVA: 0x001E904E File Offset: 0x001E724E
		// (set) Token: 0x0600249E RID: 9374 RVA: 0x001E9056 File Offset: 0x001E7256
		[DataMember(EmitDefaultValue = false)]
		public string FileOwner { get; set; }

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x0600249F RID: 9375 RVA: 0x001E905F File Offset: 0x001E725F
		// (set) Token: 0x060024A0 RID: 9376 RVA: 0x001E9067 File Offset: 0x001E7267
		[DataMember(EmitDefaultValue = false)]
		public string FilePathUrl { get; set; }

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060024A1 RID: 9377 RVA: 0x001E9070 File Offset: 0x001E7270
		// (set) Token: 0x060024A2 RID: 9378 RVA: 0x001E9078 File Offset: 0x001E7278
		[DataMember(EmitDefaultValue = false)]
		public Guid? UniqueID { get; set; }

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x060024A3 RID: 9379 RVA: 0x001E9081 File Offset: 0x001E7281
		// (set) Token: 0x060024A4 RID: 9380 RVA: 0x001E9089 File Offset: 0x001E7289
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ItemLastModifiedTime { get; set; }

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x001E9092 File Offset: 0x001E7292
		// (set) Token: 0x060024A6 RID: 9382 RVA: 0x001E909A File Offset: 0x001E729A
		[DataMember(EmitDefaultValue = false)]
		public List<string> SharedWith { get; set; }

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x060024A7 RID: 9383 RVA: 0x001E90A3 File Offset: 0x001E72A3
		// (set) Token: 0x060024A8 RID: 9384 RVA: 0x001E90AB File Offset: 0x001E72AB
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060024A9 RID: 9385 RVA: 0x001E90B4 File Offset: 0x001E72B4
		public virtual void Initialize()
		{
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x001E90B6 File Offset: 0x001E72B6
		public virtual void Validate()
		{
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x001E90B8 File Offset: 0x001E72B8
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
