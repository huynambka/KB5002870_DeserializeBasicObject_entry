using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E4 RID: 740
	[DataContract]
	public class RuleMatchInfo : IExtensibleDataObject, IVerifiable
	{
		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x060023FD RID: 9213 RVA: 0x001E8B1B File Offset: 0x001E6D1B
		// (set) Token: 0x060023FE RID: 9214 RVA: 0x001E8B23 File Offset: 0x001E6D23
		[DataMember(IsRequired = true)]
		public Guid RuleId { get; set; }

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x060023FF RID: 9215 RVA: 0x001E8B2C File Offset: 0x001E6D2C
		// (set) Token: 0x06002400 RID: 9216 RVA: 0x001E8B34 File Offset: 0x001E6D34
		[DataMember(EmitDefaultValue = false)]
		public string RuleName { get; set; }

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002401 RID: 9217 RVA: 0x001E8B3D File Offset: 0x001E6D3D
		// (set) Token: 0x06002402 RID: 9218 RVA: 0x001E8B45 File Offset: 0x001E6D45
		[DataMember(EmitDefaultValue = false)]
		public string RuleMode { get; set; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06002403 RID: 9219 RVA: 0x001E8B4E File Offset: 0x001E6D4E
		// (set) Token: 0x06002404 RID: 9220 RVA: 0x001E8B56 File Offset: 0x001E6D56
		[DataMember(EmitDefaultValue = false)]
		public List<string> Actions { get; set; }

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06002405 RID: 9221 RVA: 0x001E8B5F File Offset: 0x001E6D5F
		// (set) Token: 0x06002406 RID: 9222 RVA: 0x001E8B67 File Offset: 0x001E6D67
		[DataMember(EmitDefaultValue = false)]
		public List<string> ActionParameters { get; set; }

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x001E8B70 File Offset: 0x001E6D70
		// (set) Token: 0x06002408 RID: 9224 RVA: 0x001E8B78 File Offset: 0x001E6D78
		[DataMember(EmitDefaultValue = false)]
		public List<string> OverriddenActions { get; set; }

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06002409 RID: 9225 RVA: 0x001E8B81 File Offset: 0x001E6D81
		// (set) Token: 0x0600240A RID: 9226 RVA: 0x001E8B89 File Offset: 0x001E6D89
		[DataMember(EmitDefaultValue = false)]
		public string Severity { get; set; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x0600240B RID: 9227 RVA: 0x001E8B92 File Offset: 0x001E6D92
		// (set) Token: 0x0600240C RID: 9228 RVA: 0x001E8B9A File Offset: 0x001E6D9A
		[DataMember(EmitDefaultValue = false)]
		public ConditionMatchInfo ConditionsMatched { get; set; }

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x0600240D RID: 9229 RVA: 0x001E8BA3 File Offset: 0x001E6DA3
		// (set) Token: 0x0600240E RID: 9230 RVA: 0x001E8BAB File Offset: 0x001E6DAB
		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		// Token: 0x0600240F RID: 9231 RVA: 0x001E8BB4 File Offset: 0x001E6DB4
		public virtual void Initialize()
		{
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x001E8BB6 File Offset: 0x001E6DB6
		public virtual void Validate()
		{
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x001E8BB8 File Offset: 0x001E6DB8
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
