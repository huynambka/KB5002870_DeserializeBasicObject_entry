using System.Collections.Generic;
using System.Web;
using Microsoft.Office.ConnectedServices.Identity;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public interface IUserAdapter
{
	BaseUser GetBaseUser(HttpContext context);

	BaseUser GetAnonymousBaseUser(HttpContext context);

	BaseUser GetBaseUser();

	BaseUser GetUserFromContext(HttpContext context);

	BaseUser GetUserFromToken(string configIdentifier, string userToken);

	BaseUser GetUserFromToken(string userToken, IEnumerable<ITokenAuthenticator> authenticators);

	BaseUser GetUserFromToken(string userToken, string actorToken, byte[] actorCertificate, IEnumerable<ITokenAuthenticator> authenticators);

	BaseUser DeserializeBaseUser(byte[] serializedBaseUser);

	IProfileGetUserResponse GetUserProfile(ulong puid);
}
