using Microsoft.OneDrive.ServiceLocation.Attributes;

namespace Microsoft.Vroom.Wrappers;

[DynamicServiceNames]
internal interface ISPUser
{
	string DirectoryObjectId { get; set; }

	string Email { get; }

	int Id { get; }

	bool IsDomainGroup { get; }

	string LoginName { get; }

	string Name { get; }
}
