using System.Security;

namespace Microsoft.PerformancePoint.Scorecards;

public interface ICredentialProvider
{
	string Username { get; }

	string Domain { get; }

	SecureString Password { get; }
}
