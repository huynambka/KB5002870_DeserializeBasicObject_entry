using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x02000322 RID: 802
	[DataContract]
	public class ExceptionInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x0600267B RID: 9851 RVA: 0x001EA230 File Offset: 0x001E8430
		// (set) Token: 0x0600267C RID: 9852 RVA: 0x001EA238 File Offset: 0x001E8438
		[DataMember(EmitDefaultValue = false)]
		public string Reason { get; set; }

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x0600267D RID: 9853 RVA: 0x001EA241 File Offset: 0x001E8441
		// (set) Token: 0x0600267E RID: 9854 RVA: 0x001EA249 File Offset: 0x001E8449
		[DataMember(EmitDefaultValue = false)]
		public bool? FalsePositive { get; set; }

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x0600267F RID: 9855 RVA: 0x001EA252 File Offset: 0x001E8452
		// (set) Token: 0x06002680 RID: 9856 RVA: 0x001EA25A File Offset: 0x001E845A
		[DataMember(EmitDefaultValue = false, Name = "<Justification>")]
		public string Justification { get; set; }

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06002681 RID: 9857 RVA: 0x001EA263 File Offset: 0x001E8463
		// (set) Token: 0x06002682 RID: 9858 RVA: 0x001EA26B File Offset: 0x001E846B
		[DataMember(EmitDefaultValue = false)]
		public List<Guid?> Rules { get; set; }

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06002683 RID: 9859 RVA: 0x001EA274 File Offset: 0x001E8474
		// (set) Token: 0x06002684 RID: 9860 RVA: 0x001EA27C File Offset: 0x001E847C
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002685 RID: 9861 RVA: 0x001EA285 File Offset: 0x001E8485
		public virtual void Initialize()
		{
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x001EA287 File Offset: 0x001E8487
		public virtual void Validate()
		{
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x001EA289 File Offset: 0x001E8489
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
