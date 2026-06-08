using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200272A RID: 10026
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDiagnosticsData
	{
		// Token: 0x17007476 RID: 29814
		// (get) Token: 0x060182B8 RID: 99000 RVA: 0x0092058C File Offset: 0x0091E78C
		// (set) Token: 0x060182B9 RID: 99001 RVA: 0x00920594 File Offset: 0x0091E794
		[DataMember(IsRequired = true)]
		public Guid CorrelationId { get; set; }

		// Token: 0x17007477 RID: 29815
		// (get) Token: 0x060182BA RID: 99002 RVA: 0x0092059D File Offset: 0x0091E79D
		// (set) Token: 0x060182BB RID: 99003 RVA: 0x009205A5 File Offset: 0x0091E7A5
		[DataMember(IsRequired = false)]
		public long ScopeId { get; set; }

		// Token: 0x17007478 RID: 29816
		// (get) Token: 0x060182BC RID: 99004 RVA: 0x009205AE File Offset: 0x0091E7AE
		// (set) Token: 0x060182BD RID: 99005 RVA: 0x009205B6 File Offset: 0x0091E7B6
		[DataMember(IsRequired = false)]
		public DiagnosticsDataCategories Flag { get; set; }

		// Token: 0x17007479 RID: 29817
		// (get) Token: 0x060182BE RID: 99006 RVA: 0x009205BF File Offset: 0x0091E7BF
		// (set) Token: 0x060182BF RID: 99007 RVA: 0x009205C7 File Offset: 0x0091E7C7
		[DataMember(IsRequired = true)]
		public string Name { get; set; }

		// Token: 0x1700747A RID: 29818
		// (get) Token: 0x060182C0 RID: 99008 RVA: 0x009205D0 File Offset: 0x0091E7D0
		// (set) Token: 0x060182C1 RID: 99009 RVA: 0x009205D8 File Offset: 0x0091E7D8
		[DataMember(IsRequired = true)]
		public object Value { get; set; }

		// Token: 0x1700747B RID: 29819
		// (get) Token: 0x060182C2 RID: 99010 RVA: 0x009205E1 File Offset: 0x0091E7E1
		// (set) Token: 0x060182C3 RID: 99011 RVA: 0x009205E9 File Offset: 0x0091E7E9
		[DataMember(IsRequired = false)]
		public DateTime TimeStampUtc { get; set; }

		// Token: 0x1700747C RID: 29820
		// (get) Token: 0x060182C4 RID: 99012 RVA: 0x009205F2 File Offset: 0x0091E7F2
		// (set) Token: 0x060182C5 RID: 99013 RVA: 0x009205FA File Offset: 0x0091E7FA
		[DataMember(IsRequired = false)]
		public DateTime PutTimeUtc { get; set; }
	}
}
