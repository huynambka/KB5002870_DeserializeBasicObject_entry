using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteScriptCreationInfo", ServerTypeId = "{7b6564f3-6adc-4b51-b0ba-13c7697fdf72}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
internal class SiteScriptCreationInfo
{
	[ClientCallable]
	internal string Title { get; set; }

	[ClientCallable]
	internal string Content { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonJavaScript)]
	internal Stream ContentStream { get; set; }

	[ClientCallable]
	internal string Description { get; set; }

	internal static SiteScriptCreationInfo CreateFromRecipeCreationInfo(RecipeCreationInfo recipeCreationInfo)
	{
		if (recipeCreationInfo == null)
		{
			return null;
		}
		SiteScriptCreationInfo siteScriptCreationInfo = new SiteScriptCreationInfo();
		siteScriptCreationInfo.Title = recipeCreationInfo.Title;
		siteScriptCreationInfo.Content = recipeCreationInfo.Content;
		siteScriptCreationInfo.ContentStream = recipeCreationInfo.ContentStream;
		siteScriptCreationInfo.Description = recipeCreationInfo.Description;
		return siteScriptCreationInfo;
	}
}
