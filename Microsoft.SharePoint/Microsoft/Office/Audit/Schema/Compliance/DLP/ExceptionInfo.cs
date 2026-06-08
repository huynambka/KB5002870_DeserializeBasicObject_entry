using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E6 RID: 742
	[DataContract]
	public class ExceptionInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600241F RID: 9247 RVA: 0x001E8C20 File Offset: 0x001E6E20
		// (set) Token: 0x06002420 RID: 9248 RVA: 0x001E8C28 File Offset: 0x001E6E28
		[DataMember(EmitDefaultValue = false)]
		public string Reason { get; set; }

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x001E8C31 File Offset: 0x001E6E31
		// (set) Token: 0x06002422 RID: 9250 RVA: 0x001E8C39 File Offset: 0x001E6E39
		[DataMember(EmitDefaultValue = false)]
		public bool? FalsePositive { get; set; }

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06002423 RID: 9251 RVA: 0x001E8C42 File Offset: 0x001E6E42
		// (set) Token: 0x06002424 RID: 9252 RVA: 0x001E8C4A File Offset: 0x001E6E4A
		[DataMember(EmitDefaultValue = false)]
		public string Justification { get; set; }

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002425 RID: 9253 RVA: 0x001E8C53 File Offset: 0x001E6E53
		// (set) Token: 0x06002426 RID: 9254 RVA: 0x001E8C5B File Offset: 0x001E6E5B
		[DataMember(EmitDefaultValue = false)]
		public List<Guid?> Rules { get; set; }

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x001E8C64 File Offset: 0x001E6E64
		// (set) Token: 0x06002428 RID: 9256 RVA: 0x001E8C6C File Offset: 0x001E6E6C
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002429 RID: 9257 RVA: 0x001E8C75 File Offset: 0x001E6E75
		public virtual void Initialize()
		{
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x001E8C77 File Offset: 0x001E6E77
		public virtual void Validate()
		{
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x001E8C79 File Offset: 0x001E6E79
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
