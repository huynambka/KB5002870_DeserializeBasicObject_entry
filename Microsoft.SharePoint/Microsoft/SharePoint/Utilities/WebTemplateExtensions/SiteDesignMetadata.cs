using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F0 RID: 8688
	[ClientCallableType(Name = "SiteDesignMetadata", ServerTypeId = "ed4b73e5-ae18-4d8f-a564-1dcdc57f82ad", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SiteDesignMetadata : SiteDesignCreationInfo
	{
		// Token: 0x17006546 RID: 25926
		// (get) Token: 0x0601551B RID: 87323 RVA: 0x00835B24 File Offset: 0x00833D24
		// (set) Token: 0x0601551C RID: 87324 RVA: 0x00835B2C File Offset: 0x00833D2C
		[ClientCallable]
		public Guid Id { get; set; }

		// Token: 0x17006547 RID: 25927
		// (get) Token: 0x0601551D RID: 87325 RVA: 0x00835B35 File Offset: 0x00833D35
		// (set) Token: 0x0601551E RID: 87326 RVA: 0x00835B3D File Offset: 0x00833D3D
		[ClientCallable]
		public int Version { get; set; }
	}
}
