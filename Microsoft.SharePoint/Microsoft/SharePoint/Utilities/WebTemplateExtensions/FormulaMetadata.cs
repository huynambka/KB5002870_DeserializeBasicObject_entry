using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions
{
	// Token: 0x020021EF RID: 8687
	[ClientCallableType(Name = "FormulaMetadata", ServerTypeId = "a04a8e6c-843d-40a2-94a4-e68079cf29c6", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class FormulaMetadata : FormulaCreationInfo
	{
		// Token: 0x17006545 RID: 25925
		// (get) Token: 0x06015517 RID: 87319 RVA: 0x00835A79 File Offset: 0x00833C79
		// (set) Token: 0x06015518 RID: 87320 RVA: 0x00835A81 File Offset: 0x00833C81
		[ClientCallable]
		public Guid FormulaGuid { get; set; }

		// Token: 0x06015519 RID: 87321 RVA: 0x00835A8C File Offset: 0x00833C8C
		internal static FormulaMetadata CreateFromSiteDesignMetadata(SiteDesignMetadata siteDesignMetadata)
		{
			if (siteDesignMetadata == null)
			{
				return null;
			}
			return new FormulaMetadata
			{
				FormulaGuid = siteDesignMetadata.Id,
				Title = siteDesignMetadata.Title,
				WebTemplate = siteDesignMetadata.WebTemplate,
				RecipeGuids = siteDesignMetadata.SiteScriptIds,
				DesignPackageGuid = Guid.Empty,
				Description = siteDesignMetadata.Description,
				PreviewImageUrl = siteDesignMetadata.PreviewImageUrl,
				PreviewImageAltText = siteDesignMetadata.PreviewImageAltText,
				Version = siteDesignMetadata.Version,
				IsDefault = siteDesignMetadata.IsDefault
			};
		}
	}
}
