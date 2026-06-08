using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F8 RID: 8696
	[ClientCallableType(Name = "RecipeMetadata", ServerTypeId = "77124961-7497-41fd-a2bb-4c8037318330", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class RecipeMetadata
	{
		// Token: 0x17006558 RID: 25944
		// (get) Token: 0x06015547 RID: 87367 RVA: 0x00835D03 File Offset: 0x00833F03
		// (set) Token: 0x06015548 RID: 87368 RVA: 0x00835D0B File Offset: 0x00833F0B
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x17006559 RID: 25945
		// (get) Token: 0x06015549 RID: 87369 RVA: 0x00835D14 File Offset: 0x00833F14
		// (set) Token: 0x0601554A RID: 87370 RVA: 0x00835D1C File Offset: 0x00833F1C
		[ClientCallable]
		public int Version { get; set; }

		// Token: 0x1700655A RID: 25946
		// (get) Token: 0x0601554B RID: 87371 RVA: 0x00835D25 File Offset: 0x00833F25
		// (set) Token: 0x0601554C RID: 87372 RVA: 0x00835D2D File Offset: 0x00833F2D
		[ClientCallable]
		public string Description { get; set; }

		// Token: 0x1700655B RID: 25947
		// (get) Token: 0x0601554D RID: 87373 RVA: 0x00835D36 File Offset: 0x00833F36
		// (set) Token: 0x0601554E RID: 87374 RVA: 0x00835D3E File Offset: 0x00833F3E
		[ClientCallable]
		public Guid RecipeGuid { get; set; }

		// Token: 0x0601554F RID: 87375 RVA: 0x00835D47 File Offset: 0x00833F47
		public RecipeMetadata(string title, int version, string description, Guid recipeGuid)
		{
			this.Title = title;
			this.Version = version;
			this.Description = description;
			this.RecipeGuid = recipeGuid;
		}

		// Token: 0x06015550 RID: 87376 RVA: 0x00835D6C File Offset: 0x00833F6C
		internal static RecipeMetadata CreateFromSiteScriptMetadata(SiteScriptMetadata siteScriptMetadata)
		{
			if (siteScriptMetadata != null)
			{
				return new RecipeMetadata(siteScriptMetadata.Title, siteScriptMetadata.Version, siteScriptMetadata.Description, siteScriptMetadata.Id);
			}
			return null;
		}
	}
}
