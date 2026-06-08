using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x02000325 RID: 805
	[DataContract]
	public class SensitiveInformation : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x060026A8 RID: 9896 RVA: 0x001EA391 File Offset: 0x001E8591
		// (set) Token: 0x060026A9 RID: 9897 RVA: 0x001EA399 File Offset: 0x001E8599
		[DataMember(EmitDefaultValue = false)]
		public Guid? SensitiveType { get; set; }

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x060026AA RID: 9898 RVA: 0x001EA3A2 File Offset: 0x001E85A2
		// (set) Token: 0x060026AB RID: 9899 RVA: 0x001EA3AA File Offset: 0x001E85AA
		[DataMember(EmitDefaultValue = false)]
		public int? Count { get; set; }

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x060026AC RID: 9900 RVA: 0x001EA3B3 File Offset: 0x001E85B3
		// (set) Token: 0x060026AD RID: 9901 RVA: 0x001EA3BB File Offset: 0x001E85BB
		[DataMember(EmitDefaultValue = false)]
		public int? UniqueCount { get; set; }

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x060026AE RID: 9902 RVA: 0x001EA3C4 File Offset: 0x001E85C4
		// (set) Token: 0x060026AF RID: 9903 RVA: 0x001EA3CC File Offset: 0x001E85CC
		[DataMember(EmitDefaultValue = false)]
		public int? Confidence { get; set; }

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x060026B0 RID: 9904 RVA: 0x001EA3D5 File Offset: 0x001E85D5
		// (set) Token: 0x060026B1 RID: 9905 RVA: 0x001EA3DD File Offset: 0x001E85DD
		[DataMember(EmitDefaultValue = false)]
		public string Location { get; set; }

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x060026B2 RID: 9906 RVA: 0x001EA3E6 File Offset: 0x001E85E6
		// (set) Token: 0x060026B3 RID: 9907 RVA: 0x001EA3EE File Offset: 0x001E85EE
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060026B4 RID: 9908 RVA: 0x001EA3F7 File Offset: 0x001E85F7
		public virtual void Initialize()
		{
		}

		// Token: 0x060026B5 RID: 9909 RVA: 0x001EA3F9 File Offset: 0x001E85F9
		public virtual void Validate()
		{
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x001EA3FB File Offset: 0x001E85FB
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
