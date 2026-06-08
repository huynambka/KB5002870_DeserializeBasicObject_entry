using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x02000320 RID: 800
	[DataContract]
	public class RuleMatchInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06002659 RID: 9817 RVA: 0x001EA12B File Offset: 0x001E832B
		// (set) Token: 0x0600265A RID: 9818 RVA: 0x001EA133 File Offset: 0x001E8333
		[DataMember(IsRequired = true)]
		public Guid RuleId { get; set; }

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x0600265B RID: 9819 RVA: 0x001EA13C File Offset: 0x001E833C
		// (set) Token: 0x0600265C RID: 9820 RVA: 0x001EA144 File Offset: 0x001E8344
		[DataMember(EmitDefaultValue = false, Name = "<RuleName>")]
		public string RuleName { get; set; }

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x0600265D RID: 9821 RVA: 0x001EA14D File Offset: 0x001E834D
		// (set) Token: 0x0600265E RID: 9822 RVA: 0x001EA155 File Offset: 0x001E8355
		[DataMember(EmitDefaultValue = false)]
		public string RuleMode { get; set; }

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x0600265F RID: 9823 RVA: 0x001EA15E File Offset: 0x001E835E
		// (set) Token: 0x06002660 RID: 9824 RVA: 0x001EA166 File Offset: 0x001E8366
		[DataMember(EmitDefaultValue = false)]
		public List<string> Actions { get; set; }

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06002661 RID: 9825 RVA: 0x001EA16F File Offset: 0x001E836F
		// (set) Token: 0x06002662 RID: 9826 RVA: 0x001EA177 File Offset: 0x001E8377
		[DataMember(EmitDefaultValue = false)]
		public List<string> ActionParameters { get; set; }

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06002663 RID: 9827 RVA: 0x001EA180 File Offset: 0x001E8380
		// (set) Token: 0x06002664 RID: 9828 RVA: 0x001EA188 File Offset: 0x001E8388
		[DataMember(EmitDefaultValue = false)]
		public List<string> OverriddenActions { get; set; }

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06002665 RID: 9829 RVA: 0x001EA191 File Offset: 0x001E8391
		// (set) Token: 0x06002666 RID: 9830 RVA: 0x001EA199 File Offset: 0x001E8399
		[DataMember(EmitDefaultValue = false)]
		public string Severity { get; set; }

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06002667 RID: 9831 RVA: 0x001EA1A2 File Offset: 0x001E83A2
		// (set) Token: 0x06002668 RID: 9832 RVA: 0x001EA1AA File Offset: 0x001E83AA
		[DataMember(EmitDefaultValue = false)]
		public ConditionMatchInfo ConditionsMatched { get; set; }

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06002669 RID: 9833 RVA: 0x001EA1B3 File Offset: 0x001E83B3
		// (set) Token: 0x0600266A RID: 9834 RVA: 0x001EA1BB File Offset: 0x001E83BB
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600266B RID: 9835 RVA: 0x001EA1C4 File Offset: 0x001E83C4
		public virtual void Initialize()
		{
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x001EA1C6 File Offset: 0x001E83C6
		public virtual void Validate()
		{
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x001EA1C8 File Offset: 0x001E83C8
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
