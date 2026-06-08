namespace Cobalt;

public abstract class CobaltUser
{
	public abstract string Department { get; }

	public abstract string Title { get; }

	public abstract string SamAccountName { get; }

	public abstract string DisplayName { get; }

	public abstract string Email { get; }

	public abstract string Login { get; }

	public abstract string SipAddress { get; }
}
