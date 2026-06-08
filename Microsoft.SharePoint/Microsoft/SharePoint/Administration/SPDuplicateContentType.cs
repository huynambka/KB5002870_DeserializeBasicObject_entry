using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007A2 RID: 1954
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDuplicateContentType
	{
		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x06004BE9 RID: 19433 RVA: 0x0024DB0D File Offset: 0x0024BD0D
		// (set) Token: 0x06004BEA RID: 19434 RVA: 0x0024DB15 File Offset: 0x0024BD15
		public Guid SiteId { get; internal set; }

		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x06004BEB RID: 19435 RVA: 0x0024DB1E File Offset: 0x0024BD1E
		// (set) Token: 0x06004BEC RID: 19436 RVA: 0x0024DB26 File Offset: 0x0024BD26
		public int Class { get; internal set; }

		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x06004BED RID: 19437 RVA: 0x0024DB2F File Offset: 0x0024BD2F
		// (set) Token: 0x06004BEE RID: 19438 RVA: 0x0024DB37 File Offset: 0x0024BD37
		public SPContentTypeId ContentTypeId { get; internal set; }

		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x06004BEF RID: 19439 RVA: 0x0024DB40 File Offset: 0x0024BD40
		// (set) Token: 0x06004BF0 RID: 19440 RVA: 0x0024DB48 File Offset: 0x0024BD48
		public bool Fixed { get; internal set; }

		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x06004BF1 RID: 19441 RVA: 0x0024DB51 File Offset: 0x0024BD51
		// (set) Token: 0x06004BF2 RID: 19442 RVA: 0x0024DB59 File Offset: 0x0024BD59
		internal string Scope { get; set; }

		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x06004BF3 RID: 19443 RVA: 0x0024DB64 File Offset: 0x0024BD64
		internal string Key
		{
			get
			{
				return string.Concat(new string[]
				{
					this.Class.ToString(),
					" - ",
					this.ContentTypeId.ToString(),
					" - ",
					this.Scope
				});
			}
		}
	}
}
