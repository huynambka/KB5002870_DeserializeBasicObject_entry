namespace Microsoft.BusinessData.Infrastructure;

public interface IAccessControlEntry
{
	string IdentityName { get; }

	string DisplayName { get; }

	BdcRights Rights { get; }
}
