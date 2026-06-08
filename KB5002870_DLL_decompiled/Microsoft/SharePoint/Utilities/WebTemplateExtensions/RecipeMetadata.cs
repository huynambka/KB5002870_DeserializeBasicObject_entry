using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "RecipeMetadata", ServerTypeId = "77124961-7497-41fd-a2bb-4c8037318330", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class RecipeMetadata
{
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public int Version { get; set; }

	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable]
	public Guid RecipeGuid { get; set; }

	public RecipeMetadata(string title, int version, string description, Guid recipeGuid)
	{
		Title = title;
		Version = version;
		Description = description;
		RecipeGuid = recipeGuid;
	}

	internal static RecipeMetadata CreateFromSiteScriptMetadata(SiteScriptMetadata siteScriptMetadata)
	{
		if (siteScriptMetadata != null)
		{
			return new RecipeMetadata(siteScriptMetadata.Title, siteScriptMetadata.Version, siteScriptMetadata.Description, siteScriptMetadata.Id);
		}
		return null;
	}
}
