using System;
using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021F5 RID: 8693
	[ClientCallableType(Name = "RecipeCreationInfo", ServerTypeId = "{7fac39be-2f0a-44cc-9fab-0d5c98d34f59}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
	internal class RecipeCreationInfo
	{
		// Token: 0x1700654E RID: 25934
		// (get) Token: 0x0601552F RID: 87343 RVA: 0x00835BF6 File Offset: 0x00833DF6
		// (set) Token: 0x06015530 RID: 87344 RVA: 0x00835BFE File Offset: 0x00833DFE
		[ClientCallable]
		internal string Title { get; set; }

		// Token: 0x1700654F RID: 25935
		// (get) Token: 0x06015531 RID: 87345 RVA: 0x00835C07 File Offset: 0x00833E07
		// (set) Token: 0x06015532 RID: 87346 RVA: 0x00835C0F File Offset: 0x00833E0F
		[ClientCallable]
		internal string Content { get; set; }

		// Token: 0x17006550 RID: 25936
		// (get) Token: 0x06015533 RID: 87347 RVA: 0x00835C18 File Offset: 0x00833E18
		// (set) Token: 0x06015534 RID: 87348 RVA: 0x00835C20 File Offset: 0x00833E20
		[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonJavaScript)]
		internal Stream ContentStream { get; set; }

		// Token: 0x17006551 RID: 25937
		// (get) Token: 0x06015535 RID: 87349 RVA: 0x00835C29 File Offset: 0x00833E29
		// (set) Token: 0x06015536 RID: 87350 RVA: 0x00835C31 File Offset: 0x00833E31
		[ClientCallable]
		internal string Description { get; set; }
	}
}
