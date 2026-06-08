using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F7 RID: 8695
	[ClientCallableType(Name = "SiteScriptUpdateInfo", ServerTypeId = "79576061-73e2-4784-b714-bf5f33274c41", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SiteScriptUpdateInfo : SiteScriptCreationInfo
	{
		// Token: 0x17006556 RID: 25942
		// (get) Token: 0x06015542 RID: 87362 RVA: 0x00835CD9 File Offset: 0x00833ED9
		// (set) Token: 0x06015543 RID: 87363 RVA: 0x00835CE1 File Offset: 0x00833EE1
		[ClientCallable]
		public int Version { get; set; }

		// Token: 0x17006557 RID: 25943
		// (get) Token: 0x06015544 RID: 87364 RVA: 0x00835CEA File Offset: 0x00833EEA
		// (set) Token: 0x06015545 RID: 87365 RVA: 0x00835CF2 File Offset: 0x00833EF2
		[ClientCallable]
		public Guid Id { get; set; }
	}
}
