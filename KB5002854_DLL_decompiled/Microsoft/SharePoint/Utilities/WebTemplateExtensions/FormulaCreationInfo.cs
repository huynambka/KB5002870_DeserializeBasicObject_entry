using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "FormulaCreationInfo", ServerTypeId = "{d97dd569-2c72-4108-8d9d-5c5b7c8a842f}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ValueObject = true, IsBeta = true)]
internal class FormulaCreationInfo
{
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public string WebTemplate { get; set; }

	[ClientCallable]
	public Guid[] RecipeGuids { get; set; }

	[ClientCallable]
	public Guid DesignPackageGuid { get; set; }

	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable]
	public string PreviewImageUrl { get; set; }

	[ClientCallable]
	public string PreviewImageAltText { get; set; }

	[ClientCallable]
	public int Version { get; set; }

	[ClientCallable]
	public bool IsDefault { get; set; }
}
