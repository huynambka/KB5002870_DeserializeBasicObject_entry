using System.Security;

namespace Microsoft.BusinessData.SystemSpecific;

public interface IUsernamePassword
{
	SecureString UserName { get; set; }

	SecureString Password { get; set; }
}
