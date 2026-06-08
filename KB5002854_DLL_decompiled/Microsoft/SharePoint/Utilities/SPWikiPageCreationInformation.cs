using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(ServerTypeId = "9e154aab-8847-4cf9-8bfa-eb8c1ec47926", Name = "WikiPageCreationInformation", ValueObject = true)]
internal class SPWikiPageCreationInformation
{
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
	[ClientCallableProperty]
	public string ServerRelativeUrl { get; set; }

	[ClientCallableProperty]
	public string WikiHtmlContent { get; set; }
}
