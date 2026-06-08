using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteDesignCreationInfo", ServerTypeId = "{630f7da6-399a-4067-a574-251ea3a5c105}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
internal class SiteDesignCreationInfo
{
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public string WebTemplate { get; set; }

	[ClientCallable]
	public Guid[] SiteScriptIds { get; set; }

	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable]
	public string PreviewImageUrl { get; set; }

	[ClientCallable]
	public string PreviewImageAltText { get; set; }

	[ClientCallable]
	public bool IsDefault { get; set; }

	internal static SiteDesignCreationInfo CreateFromFormulaCreationInfo(FormulaCreationInfo formulaCreationInfo)
	{
		if (formulaCreationInfo == null)
		{
			return null;
		}
		SiteDesignCreationInfo siteDesignCreationInfo = new SiteDesignCreationInfo();
		siteDesignCreationInfo.Title = formulaCreationInfo.Title;
		siteDesignCreationInfo.WebTemplate = formulaCreationInfo.WebTemplate;
		siteDesignCreationInfo.SiteScriptIds = formulaCreationInfo.RecipeGuids;
		siteDesignCreationInfo.Description = formulaCreationInfo.Description;
		siteDesignCreationInfo.PreviewImageUrl = formulaCreationInfo.PreviewImageUrl;
		siteDesignCreationInfo.PreviewImageAltText = formulaCreationInfo.PreviewImageAltText;
		siteDesignCreationInfo.IsDefault = formulaCreationInfo.IsDefault;
		return siteDesignCreationInfo;
	}
}
