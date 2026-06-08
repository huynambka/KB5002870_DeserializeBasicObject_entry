using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "C4704EBB-5C92-4716-A5E2-06CD122B9162", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class EmailData
{
	[ClientCallableProperty(Name = "subject")]
	public string Subject { get; set; }

	[ClientCallableProperty(Name = "body")]
	public string Body { get; set; }
}
