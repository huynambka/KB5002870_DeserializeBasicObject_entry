using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E3 RID: 739
	[DataContract]
	public class ConditionMatchInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x060023F1 RID: 9201 RVA: 0x001E8AC3 File Offset: 0x001E6CC3
		// (set) Token: 0x060023F2 RID: 9202 RVA: 0x001E8ACB File Offset: 0x001E6CCB
		[DataMember(EmitDefaultValue = false)]
		public List<SensitiveInformationInfo> SensitiveInformation { get; set; }

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x060023F3 RID: 9203 RVA: 0x001E8AD4 File Offset: 0x001E6CD4
		// (set) Token: 0x060023F4 RID: 9204 RVA: 0x001E8ADC File Offset: 0x001E6CDC
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> DocumentProperties { get; set; }

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x001E8AE5 File Offset: 0x001E6CE5
		// (set) Token: 0x060023F6 RID: 9206 RVA: 0x001E8AED File Offset: 0x001E6CED
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> OtherConditions { get; set; }

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x060023F7 RID: 9207 RVA: 0x001E8AF6 File Offset: 0x001E6CF6
		// (set) Token: 0x060023F8 RID: 9208 RVA: 0x001E8AFE File Offset: 0x001E6CFE
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x060023F9 RID: 9209 RVA: 0x001E8B07 File Offset: 0x001E6D07
		public virtual void Initialize()
		{
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x001E8B09 File Offset: 0x001E6D09
		public virtual void Validate()
		{
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x001E8B0B File Offset: 0x001E6D0B
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
