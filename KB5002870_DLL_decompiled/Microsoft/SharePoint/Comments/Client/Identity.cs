using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Comments.Client;

[ClientCallableType(ValueObject = true, ServerTypeId = "26D30E72-43EA-41C4-A793-3634AE9687B7", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class Identity
{
	[ClientCallableProperty(Name = "loginName")]
	internal string LoginName { get; set; }

	[ClientCallableProperty(Name = "email")]
	internal string Email { get; set; }

	[ClientCallableProperty(Name = "name")]
	internal string Name { get; set; }
}
