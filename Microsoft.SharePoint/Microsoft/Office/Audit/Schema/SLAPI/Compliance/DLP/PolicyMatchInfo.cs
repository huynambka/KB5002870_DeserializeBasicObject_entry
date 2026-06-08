using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x02000321 RID: 801
	[DataContract]
	public class PolicyMatchInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x0600266F RID: 9839 RVA: 0x001EA1D8 File Offset: 0x001E83D8
		// (set) Token: 0x06002670 RID: 9840 RVA: 0x001EA1E0 File Offset: 0x001E83E0
		[DataMember(IsRequired = true)]
		public Guid PolicyId { get; set; }

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06002671 RID: 9841 RVA: 0x001EA1E9 File Offset: 0x001E83E9
		// (set) Token: 0x06002672 RID: 9842 RVA: 0x001EA1F1 File Offset: 0x001E83F1
		[DataMember(EmitDefaultValue = false, Name = "<PolicyName>")]
		public string PolicyName { get; set; }

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06002673 RID: 9843 RVA: 0x001EA1FA File Offset: 0x001E83FA
		// (set) Token: 0x06002674 RID: 9844 RVA: 0x001EA202 File Offset: 0x001E8402
		[DataMember(EmitDefaultValue = false)]
		public List<RuleMatchInfo> Rules { get; set; }

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06002675 RID: 9845 RVA: 0x001EA20B File Offset: 0x001E840B
		// (set) Token: 0x06002676 RID: 9846 RVA: 0x001EA213 File Offset: 0x001E8413
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x06002677 RID: 9847 RVA: 0x001EA21C File Offset: 0x001E841C
		public virtual void Initialize()
		{
		}

		// Token: 0x06002678 RID: 9848 RVA: 0x001EA21E File Offset: 0x001E841E
		public virtual void Validate()
		{
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x001EA220 File Offset: 0x001E8420
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
