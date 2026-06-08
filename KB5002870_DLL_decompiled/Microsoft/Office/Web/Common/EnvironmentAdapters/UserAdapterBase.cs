using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.Office.ConnectedServices.Identity;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class UserAdapterBase : IUserAdapter
{
	public virtual BaseUser GetBaseUser(HttpContext context)
	{
		throw new NotImplementedException();
	}

	public virtual BaseUser GetAnonymousBaseUser(HttpContext context)
	{
		throw new NotImplementedException();
	}

	public virtual BaseUser GetBaseUser()
	{
		throw new NotImplementedException();
	}

	public virtual BaseUser GetUserFromContext(HttpContext context)
	{
		throw new NotImplementedException();
	}

	public virtual BaseUser GetUserFromToken(string configIdentifier, string userToken)
	{
		throw new NotImplementedException();
	}

	public BaseUser GetUserFromToken(string userToken, IEnumerable<ITokenAuthenticator> options)
	{
		throw new NotImplementedException();
	}

	public BaseUser GetUserFromToken(string userToken, string actorToken, byte[] actorCertificate, IEnumerable<ITokenAuthenticator> options)
	{
		throw new NotImplementedException();
	}

	public virtual BaseUser DeserializeBaseUser(byte[] serializedBaseUser)
	{
		throw new NotImplementedException();
	}

	public virtual IProfileGetUserResponse GetUserProfile(ulong puid)
	{
		throw new NotImplementedException();
	}
}
