using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001668 RID: 5736
	[Serializable]
	public class SPImportIngestionMigrationParameters : SPImportMigrationParameters
	{
		// Token: 0x17004724 RID: 18212
		// (get) Token: 0x0600E8E4 RID: 59620 RVA: 0x005B1FFB File Offset: 0x005B01FB
		// (set) Token: 0x0600E8E5 RID: 59621 RVA: 0x005B2003 File Offset: 0x005B0203
		public IngestionTaskKey IngestionTaskKey { get; set; }
	}
}
