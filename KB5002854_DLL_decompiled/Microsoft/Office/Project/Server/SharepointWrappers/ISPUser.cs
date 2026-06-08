namespace Microsoft.Office.Project.Server.SharepointWrappers;

public interface ISPUser
{
	string LoginName { get; }

	string Name { get; }

	string Email { get; }

	string Sid { get; }

	bool IsDomainGroup { get; }

	string ToEncodedClaim();
}
