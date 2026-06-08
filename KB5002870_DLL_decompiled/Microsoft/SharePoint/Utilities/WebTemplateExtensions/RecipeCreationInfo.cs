using System.IO;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "RecipeCreationInfo", ServerTypeId = "{7fac39be-2f0a-44cc-9fab-0d5c98d34f59}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
internal class RecipeCreationInfo
{
	[ClientCallable]
	internal string Title { get; set; }

	[ClientCallable]
	internal string Content { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonJavaScript)]
	internal Stream ContentStream { get; set; }

	[ClientCallable]
	internal string Description { get; set; }
}
