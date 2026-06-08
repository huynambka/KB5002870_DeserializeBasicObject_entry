namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPUserWrapper
{
	string DirectoryObjectId { get; }

	string Email { get; }

	string Id { get; }

	bool IsDomainGroup { get; }

	string LoginName { get; }

	string Name { get; }
}
