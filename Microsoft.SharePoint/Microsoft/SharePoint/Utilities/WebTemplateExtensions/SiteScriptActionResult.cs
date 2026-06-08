using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F3 RID: 8691
	[ClientCallableType(Name = "SiteScriptActionResult", ServerTypeId = "{fc273c76-9a34-4ad6-bffe-cf349c49ac9d}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
	internal class SiteScriptActionResult
	{
		// Token: 0x06015527 RID: 87335 RVA: 0x00835B9E File Offset: 0x00833D9E
		internal SiteScriptActionResult()
		{
		}

		// Token: 0x06015528 RID: 87336 RVA: 0x00835BA6 File Offset: 0x00833DA6
		internal SiteScriptActionResult(string title, string outcomeText, SiteScriptActionOutcome outcome)
		{
			this.Title = title;
			this.OutcomeText = outcomeText;
			this.Outcome = outcome;
		}

		// Token: 0x1700654B RID: 25931
		// (get) Token: 0x06015529 RID: 87337 RVA: 0x00835BC3 File Offset: 0x00833DC3
		// (set) Token: 0x0601552A RID: 87338 RVA: 0x00835BCB File Offset: 0x00833DCB
		[ClientCallable]
		internal string Title { get; set; }

		// Token: 0x1700654C RID: 25932
		// (get) Token: 0x0601552B RID: 87339 RVA: 0x00835BD4 File Offset: 0x00833DD4
		// (set) Token: 0x0601552C RID: 87340 RVA: 0x00835BDC File Offset: 0x00833DDC
		[ClientCallable]
		internal string OutcomeText { get; set; }

		// Token: 0x1700654D RID: 25933
		// (get) Token: 0x0601552D RID: 87341 RVA: 0x00835BE5 File Offset: 0x00833DE5
		// (set) Token: 0x0601552E RID: 87342 RVA: 0x00835BED File Offset: 0x00833DED
		[ClientCallable]
		internal SiteScriptActionOutcome Outcome { get; set; }
	}
}
