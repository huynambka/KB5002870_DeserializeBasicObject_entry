using System;
using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F6 RID: 8694
	[ClientCallableType(Name = "SiteScriptCreationInfo", ServerTypeId = "{7b6564f3-6adc-4b51-b0ba-13c7697fdf72}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
	internal class SiteScriptCreationInfo
	{
		// Token: 0x17006552 RID: 25938
		// (get) Token: 0x06015538 RID: 87352 RVA: 0x00835C42 File Offset: 0x00833E42
		// (set) Token: 0x06015539 RID: 87353 RVA: 0x00835C4A File Offset: 0x00833E4A
		[ClientCallable]
		internal string Title { get; set; }

		// Token: 0x17006553 RID: 25939
		// (get) Token: 0x0601553A RID: 87354 RVA: 0x00835C53 File Offset: 0x00833E53
		// (set) Token: 0x0601553B RID: 87355 RVA: 0x00835C5B File Offset: 0x00833E5B
		[ClientCallable]
		internal string Content { get; set; }

		// Token: 0x17006554 RID: 25940
		// (get) Token: 0x0601553C RID: 87356 RVA: 0x00835C64 File Offset: 0x00833E64
		// (set) Token: 0x0601553D RID: 87357 RVA: 0x00835C6C File Offset: 0x00833E6C
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonJavaScript)]
		internal Stream ContentStream { get; set; }

		// Token: 0x17006555 RID: 25941
		// (get) Token: 0x0601553E RID: 87358 RVA: 0x00835C75 File Offset: 0x00833E75
		// (set) Token: 0x0601553F RID: 87359 RVA: 0x00835C7D File Offset: 0x00833E7D
		[ClientCallable]
		internal string Description { get; set; }

		// Token: 0x06015540 RID: 87360 RVA: 0x00835C88 File Offset: 0x00833E88
		internal static SiteScriptCreationInfo CreateFromRecipeCreationInfo(RecipeCreationInfo recipeCreationInfo)
		{
			if (recipeCreationInfo == null)
			{
				return null;
			}
			return new SiteScriptCreationInfo
			{
				Title = recipeCreationInfo.Title,
				Content = recipeCreationInfo.Content,
				ContentStream = recipeCreationInfo.ContentStream,
				Description = recipeCreationInfo.Description
			};
		}
	}
}
