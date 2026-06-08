using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E2 RID: 738
	[DataContract]
	public class SensitiveInformationDetectionsInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x060023E7 RID: 9191 RVA: 0x001E8A7C File Offset: 0x001E6C7C
		// (set) Token: 0x060023E8 RID: 9192 RVA: 0x001E8A84 File Offset: 0x001E6C84
		[DataMember(EmitDefaultValue = false)]
		public bool? ResultsTruncated { get; set; }

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x060023E9 RID: 9193 RVA: 0x001E8A8D File Offset: 0x001E6C8D
		// (set) Token: 0x060023EA RID: 9194 RVA: 0x001E8A95 File Offset: 0x001E6C95
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> DetectedValues { get; set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x060023EB RID: 9195 RVA: 0x001E8A9E File Offset: 0x001E6C9E
		// (set) Token: 0x060023EC RID: 9196 RVA: 0x001E8AA6 File Offset: 0x001E6CA6
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060023ED RID: 9197 RVA: 0x001E8AAF File Offset: 0x001E6CAF
		public virtual void Initialize()
		{
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x001E8AB1 File Offset: 0x001E6CB1
		public virtual void Validate()
		{
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x001E8AB3 File Offset: 0x001E6CB3
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
