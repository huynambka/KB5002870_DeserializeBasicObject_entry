using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Activities;

[ClientCallableType(Name = "ActivityClientRequest", ServerTypeId = "65927107-94A9-49B6-AD5C-ED3661B580EB", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class SPActivityRequest
{
	[ClientCallableProperty(Name = "id")]
	public Guid Id { get; set; }

	[ClientCallableProperty(Name = "created")]
	public string Created { get; set; }

	[ClientCallableProperty(Name = "contentId")]
	public string ContentId { get; set; }

	[ClientCallableProperty(Name = "navigationId")]
	public string NavigationId { get; set; }

	[ClientCallableProperty(Name = "contentOrigin")]
	public string ContentOrigin { get; set; }

	[ClientCallableProperty(Name = "comment")]
	public CommentFacet Comment { get; set; }

	[ClientCallableProperty(Name = "contentAction")]
	public string ContentAction { get; set; }

	[ClientCallableProperty(Name = "mention")]
	public MentionFacet Mention { get; set; }

	[ClientCallableProperty(Name = "revisionSet")]
	public RevisionSetFacet RevisionSet { get; set; }
}
