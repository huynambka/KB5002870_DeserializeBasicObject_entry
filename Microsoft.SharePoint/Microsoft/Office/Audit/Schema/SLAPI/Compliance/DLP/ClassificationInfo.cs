using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x02000326 RID: 806
	[DataContract]
	public class ClassificationInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x060026B8 RID: 9912 RVA: 0x001EA40B File Offset: 0x001E860B
		// (set) Token: 0x060026B9 RID: 9913 RVA: 0x001EA413 File Offset: 0x001E8613
		[DataMember(EmitDefaultValue = false)]
		public List<SensitiveInformationInfo> SensitiveInformation { get; set; }

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x001EA41C File Offset: 0x001E861C
		// (set) Token: 0x060026BB RID: 9915 RVA: 0x001EA424 File Offset: 0x001E8624
		[DataMember(EmitDefaultValue = false, Name = "<DocumentProperties>")]
		public List<NameValuePair> DocumentProperties { get; set; }

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x060026BC RID: 9916 RVA: 0x001EA42D File Offset: 0x001E862D
		// (set) Token: 0x060026BD RID: 9917 RVA: 0x001EA435 File Offset: 0x001E8635
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> OtherConditions { get; set; }

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x060026BE RID: 9918 RVA: 0x001EA43E File Offset: 0x001E863E
		// (set) Token: 0x060026BF RID: 9919 RVA: 0x001EA446 File Offset: 0x001E8646
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060026C0 RID: 9920 RVA: 0x001EA44F File Offset: 0x001E864F
		public virtual void Initialize()
		{
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x001EA451 File Offset: 0x001E8651
		public virtual void Validate()
		{
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x001EA453 File Offset: 0x001E8653
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
