using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteScriptMetadata", ServerTypeId = "049f0e6f-485b-485b-bda9-674be78a48f0", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SiteScriptMetadata
{
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public int Version { get; set; }

	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable]
	public Guid Id { get; set; }

	[ClientCallable]
	public string Content { get; set; }

	public SiteScriptMetadata()
	{
	}

	public SiteScriptMetadata(string title, int version, string description, Guid id, string content = null)
	{
		Title = title;
		Version = version;
		Description = description;
		Id = id;
		Content = content;
	}
}
