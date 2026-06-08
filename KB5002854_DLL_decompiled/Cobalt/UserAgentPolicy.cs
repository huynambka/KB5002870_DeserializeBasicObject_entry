namespace Cobalt;

public abstract class UserAgentPolicy
{
	public abstract bool IsUserAgentAllowed(UserAgent userAgent);
}
