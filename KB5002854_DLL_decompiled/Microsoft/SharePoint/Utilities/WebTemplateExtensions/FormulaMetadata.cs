using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "FormulaMetadata", ServerTypeId = "a04a8e6c-843d-40a2-94a4-e68079cf29c6", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class FormulaMetadata : FormulaCreationInfo
{
	[ClientCallable]
	public Guid FormulaGuid { get; set; }

	internal static FormulaMetadata CreateFromSiteDesignMetadata(SiteDesignMetadata siteDesignMetadata)
	{
		if (siteDesignMetadata == null)
		{
			return null;
		}
		FormulaMetadata formulaMetadata = new FormulaMetadata();
		formulaMetadata.FormulaGuid = siteDesignMetadata.Id;
		formulaMetadata.Title = siteDesignMetadata.Title;
		formulaMetadata.WebTemplate = siteDesignMetadata.WebTemplate;
		formulaMetadata.RecipeGuids = siteDesignMetadata.SiteScriptIds;
		formulaMetadata.DesignPackageGuid = Guid.Empty;
		formulaMetadata.Description = siteDesignMetadata.Description;
		formulaMetadata.PreviewImageUrl = siteDesignMetadata.PreviewImageUrl;
		formulaMetadata.PreviewImageAltText = siteDesignMetadata.PreviewImageAltText;
		formulaMetadata.Version = siteDesignMetadata.Version;
		formulaMetadata.IsDefault = siteDesignMetadata.IsDefault;
		return formulaMetadata;
	}
}
