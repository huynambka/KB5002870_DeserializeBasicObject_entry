using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E5 RID: 741
	[DataContract]
	public class PolicyMatchInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06002413 RID: 9235 RVA: 0x001E8BC8 File Offset: 0x001E6DC8
		// (set) Token: 0x06002414 RID: 9236 RVA: 0x001E8BD0 File Offset: 0x001E6DD0
		[DataMember(IsRequired = true)]
		public Guid PolicyId { get; set; }

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06002415 RID: 9237 RVA: 0x001E8BD9 File Offset: 0x001E6DD9
		// (set) Token: 0x06002416 RID: 9238 RVA: 0x001E8BE1 File Offset: 0x001E6DE1
		[DataMember(EmitDefaultValue = false)]
		public string PolicyName { get; set; }

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06002417 RID: 9239 RVA: 0x001E8BEA File Offset: 0x001E6DEA
		// (set) Token: 0x06002418 RID: 9240 RVA: 0x001E8BF2 File Offset: 0x001E6DF2
		[DataMember(EmitDefaultValue = false)]
		public List<RuleMatchInfo> Rules { get; set; }

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x001E8BFB File Offset: 0x001E6DFB
		// (set) Token: 0x0600241A RID: 9242 RVA: 0x001E8C03 File Offset: 0x001E6E03
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600241B RID: 9243 RVA: 0x001E8C0C File Offset: 0x001E6E0C
		public virtual void Initialize()
		{
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x001E8C0E File Offset: 0x001E6E0E
		public virtual void Validate()
		{
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x001E8C10 File Offset: 0x001E6E10
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
