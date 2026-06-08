using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "recipients", RequiredRight = ResourceRight.None, ServerTypeId = "CD641D49-EC4E-445D-BC38-E15D7BAA7310", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Recipients
{
	public enum PermissionIdentityType
	{
		None,
		User,
		Group
	}

	[ClientCallableProperty(Name = "email", RequiredRight = ResourceRight.None)]
	public string Email { get; set; }

	[ClientCallableProperty(Name = "alias", RequiredRight = ResourceRight.None)]
	public string Alias { get; set; }

	[ClientCallableProperty(Name = "objectId", RequiredRight = ResourceRight.None)]
	public string ObjectId { get; set; }

	[ClientCallableProperty(Name = "permissionIdentityType", RequiredRight = ResourceRight.None)]
	public string Type { get; set; }
}
