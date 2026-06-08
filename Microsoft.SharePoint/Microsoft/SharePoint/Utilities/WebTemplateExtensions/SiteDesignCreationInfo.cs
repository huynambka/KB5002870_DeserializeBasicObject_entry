using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021EE RID: 8686
	[ClientCallableType(Name = "SiteDesignCreationInfo", ServerTypeId = "{630f7da6-399a-4067-a574-251ea3a5c105}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
	internal class SiteDesignCreationInfo
	{
		// Token: 0x1700653E RID: 25918
		// (get) Token: 0x06015507 RID: 87303 RVA: 0x0083598B File Offset: 0x00833B8B
		// (set) Token: 0x06015508 RID: 87304 RVA: 0x00835993 File Offset: 0x00833B93
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x1700653F RID: 25919
		// (get) Token: 0x06015509 RID: 87305 RVA: 0x0083599C File Offset: 0x00833B9C
		// (set) Token: 0x0601550A RID: 87306 RVA: 0x008359A4 File Offset: 0x00833BA4
		[ClientCallable]
		public string WebTemplate { get; set; }

		// Token: 0x17006540 RID: 25920
		// (get) Token: 0x0601550B RID: 87307 RVA: 0x008359AD File Offset: 0x00833BAD
		// (set) Token: 0x0601550C RID: 87308 RVA: 0x008359B5 File Offset: 0x00833BB5
		[ClientCallable]
		public Guid[] SiteScriptIds { get; set; }

		// Token: 0x17006541 RID: 25921
		// (get) Token: 0x0601550D RID: 87309 RVA: 0x008359BE File Offset: 0x00833BBE
		// (set) Token: 0x0601550E RID: 87310 RVA: 0x008359C6 File Offset: 0x00833BC6
		[ClientCallable]
		public string Description { get; set; }

		// Token: 0x17006542 RID: 25922
		// (get) Token: 0x0601550F RID: 87311 RVA: 0x008359CF File Offset: 0x00833BCF
		// (set) Token: 0x06015510 RID: 87312 RVA: 0x008359D7 File Offset: 0x00833BD7
		[ClientCallable]
		public string PreviewImageUrl { get; set; }

		// Token: 0x17006543 RID: 25923
		// (get) Token: 0x06015511 RID: 87313 RVA: 0x008359E0 File Offset: 0x00833BE0
		// (set) Token: 0x06015512 RID: 87314 RVA: 0x008359E8 File Offset: 0x00833BE8
		[ClientCallable]
		public string PreviewImageAltText { get; set; }

		// Token: 0x17006544 RID: 25924
		// (get) Token: 0x06015513 RID: 87315 RVA: 0x008359F1 File Offset: 0x00833BF1
		// (set) Token: 0x06015514 RID: 87316 RVA: 0x008359F9 File Offset: 0x00833BF9
		[ClientCallable]
		public bool IsDefault { get; set; }

		// Token: 0x06015515 RID: 87317 RVA: 0x00835A04 File Offset: 0x00833C04
		internal static SiteDesignCreationInfo CreateFromFormulaCreationInfo(FormulaCreationInfo formulaCreationInfo)
		{
			if (formulaCreationInfo == null)
			{
				return null;
			}
			return new SiteDesignCreationInfo
			{
				Title = formulaCreationInfo.Title,
				WebTemplate = formulaCreationInfo.WebTemplate,
				SiteScriptIds = formulaCreationInfo.RecipeGuids,
				Description = formulaCreationInfo.Description,
				PreviewImageUrl = formulaCreationInfo.PreviewImageUrl,
				PreviewImageAltText = formulaCreationInfo.PreviewImageAltText,
				IsDefault = formulaCreationInfo.IsDefault
			};
		}
	}
}
