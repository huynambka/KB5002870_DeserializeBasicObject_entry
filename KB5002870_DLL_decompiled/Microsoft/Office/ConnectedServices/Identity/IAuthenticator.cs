using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConnectedServices.Identity;

public interface IAuthenticator<T> where T : AuthResult
{
	T AuthResults { get; }

	BaseUser GetBaseUser();
}
