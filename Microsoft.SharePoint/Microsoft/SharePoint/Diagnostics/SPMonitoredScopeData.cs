using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200272B RID: 10027
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMonitoredScopeData
	{
		// Token: 0x1700747D RID: 29821
		// (get) Token: 0x060182C7 RID: 99015 RVA: 0x0092060B File Offset: 0x0091E80B
		// (set) Token: 0x060182C8 RID: 99016 RVA: 0x00920613 File Offset: 0x0091E813
		public DateTime PutTimeUtc { get; set; }

		// Token: 0x1700747E RID: 29822
		// (get) Token: 0x060182C9 RID: 99017 RVA: 0x0092061C File Offset: 0x0091E81C
		// (set) Token: 0x060182CA RID: 99018 RVA: 0x00920624 File Offset: 0x0091E824
		[DataMember(IsRequired = true)]
		public Guid CorrelationId { get; set; }

		// Token: 0x1700747F RID: 29823
		// (get) Token: 0x060182CB RID: 99019 RVA: 0x0092062D File Offset: 0x0091E82D
		// (set) Token: 0x060182CC RID: 99020 RVA: 0x00920635 File Offset: 0x0091E835
		[DataMember(IsRequired = false)]
		public long Id { get; set; }

		// Token: 0x17007480 RID: 29824
		// (get) Token: 0x060182CD RID: 99021 RVA: 0x0092063E File Offset: 0x0091E83E
		// (set) Token: 0x060182CE RID: 99022 RVA: 0x00920646 File Offset: 0x0091E846
		[DataMember(IsRequired = false)]
		public long ParentId { get; set; }

		// Token: 0x17007481 RID: 29825
		// (get) Token: 0x060182CF RID: 99023 RVA: 0x0092064F File Offset: 0x0091E84F
		// (set) Token: 0x060182D0 RID: 99024 RVA: 0x00920657 File Offset: 0x0091E857
		[DataMember(IsRequired = true)]
		public string Name { get; set; }

		// Token: 0x17007482 RID: 29826
		// (get) Token: 0x060182D1 RID: 99025 RVA: 0x00920660 File Offset: 0x0091E860
		// (set) Token: 0x060182D2 RID: 99026 RVA: 0x00920668 File Offset: 0x0091E868
		[DataMember(IsRequired = false)]
		public string Machine { get; set; }

		// Token: 0x17007483 RID: 29827
		// (get) Token: 0x060182D3 RID: 99027 RVA: 0x00920671 File Offset: 0x0091E871
		// (set) Token: 0x060182D4 RID: 99028 RVA: 0x00920679 File Offset: 0x0091E879
		[DataMember(IsRequired = true)]
		public DateTime StartTimeUtc { get; set; }

		// Token: 0x17007484 RID: 29828
		// (get) Token: 0x060182D5 RID: 99029 RVA: 0x00920682 File Offset: 0x0091E882
		// (set) Token: 0x060182D6 RID: 99030 RVA: 0x0092068A File Offset: 0x0091E88A
		[DataMember(IsRequired = true)]
		public DateTime EndTimeUtc { get; set; }

		// Token: 0x17007485 RID: 29829
		// (get) Token: 0x060182D7 RID: 99031 RVA: 0x00920693 File Offset: 0x0091E893
		// (set) Token: 0x060182D8 RID: 99032 RVA: 0x0092069B File Offset: 0x0091E89B
		[DataMember(IsRequired = false)]
		public DiagnosticsDataCategories AvailableDataCategory { get; set; }

		// Token: 0x17007486 RID: 29830
		// (get) Token: 0x060182D9 RID: 99033 RVA: 0x009206A4 File Offset: 0x0091E8A4
		// (set) Token: 0x060182DA RID: 99034 RVA: 0x009206AC File Offset: 0x0091E8AC
		[DataMember(IsRequired = false)]
		public List<SPDiagnosticsData> DiagnosticsData { get; set; }

		// Token: 0x17007487 RID: 29831
		// (get) Token: 0x060182DB RID: 99035 RVA: 0x009206B5 File Offset: 0x0091E8B5
		// (set) Token: 0x060182DC RID: 99036 RVA: 0x009206BD File Offset: 0x0091E8BD
		[DataMember(IsRequired = false)]
		public List<SPMonitoredScopeData> Children { get; set; }
	}
}
