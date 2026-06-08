using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FFF RID: 8191
	[ClientCallableType(ServerTypeId = "{7D40E829-711F-4672-9A7C-4098782BFA58}", Name = "ShortcutTargetInfo", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal class ShortcutTargetInfo
	{
		// Token: 0x17006132 RID: 24882
		// (get) Token: 0x0601433E RID: 82750 RVA: 0x007D09A7 File Offset: 0x007CEBA7
		// (set) Token: 0x0601433F RID: 82751 RVA: 0x007D09AF File Offset: 0x007CEBAF
		[ClientCallable]
		internal string url { get; set; }

		// Token: 0x17006133 RID: 24883
		// (get) Token: 0x06014340 RID: 82752 RVA: 0x007D09B8 File Offset: 0x007CEBB8
		// (set) Token: 0x06014341 RID: 82753 RVA: 0x007D09C0 File Offset: 0x007CEBC0
		[ClientCallable]
		internal Guid siteId { get; set; }

		// Token: 0x17006134 RID: 24884
		// (get) Token: 0x06014342 RID: 82754 RVA: 0x007D09C9 File Offset: 0x007CEBC9
		// (set) Token: 0x06014343 RID: 82755 RVA: 0x007D09D1 File Offset: 0x007CEBD1
		[ClientCallable]
		internal Guid webId { get; set; }

		// Token: 0x17006135 RID: 24885
		// (get) Token: 0x06014344 RID: 82756 RVA: 0x007D09DA File Offset: 0x007CEBDA
		// (set) Token: 0x06014345 RID: 82757 RVA: 0x007D09E2 File Offset: 0x007CEBE2
		[ClientCallable]
		internal Guid uniqueId { get; set; }
	}
}
