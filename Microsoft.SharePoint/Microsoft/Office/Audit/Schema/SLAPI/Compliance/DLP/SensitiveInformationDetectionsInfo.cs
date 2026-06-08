using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x0200031E RID: 798
	[DataContract]
	public class SensitiveInformationDetectionsInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06002643 RID: 9795 RVA: 0x001EA08C File Offset: 0x001E828C
		// (set) Token: 0x06002644 RID: 9796 RVA: 0x001EA094 File Offset: 0x001E8294
		[DataMember(EmitDefaultValue = false)]
		public bool? ResultsTruncated { get; set; }

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06002645 RID: 9797 RVA: 0x001EA09D File Offset: 0x001E829D
		// (set) Token: 0x06002646 RID: 9798 RVA: 0x001EA0A5 File Offset: 0x001E82A5
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> DetectedValues { get; set; }

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06002647 RID: 9799 RVA: 0x001EA0AE File Offset: 0x001E82AE
		// (set) Token: 0x06002648 RID: 9800 RVA: 0x001EA0B6 File Offset: 0x001E82B6
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002649 RID: 9801 RVA: 0x001EA0BF File Offset: 0x001E82BF
		public virtual void Initialize()
		{
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x001EA0C1 File Offset: 0x001E82C1
		public virtual void Validate()
		{
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x001EA0C3 File Offset: 0x001E82C3
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
