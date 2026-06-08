using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class AuthProviderFactory
{
	internal static IAuthProvider GetAuthProvider(AuthMode authMode)
	{
		return GetAuthProvider(authMode, string.Empty);
	}

	internal static IAuthProvider GetAuthProvider(AuthMode authMode, string scopes)
	{
		return authMode switch
		{
			AuthMode.SubstrateESTSDefault => new EstsAuthProvider(scopes), 
			AuthMode.DevboxTesting => new LocalClientTokenProvider(), 
			AuthMode.TDSTesting => new TestAuthProvider(), 
			_ => throw new NotSupportedException(authMode.ToString()), 
		};
	}
}
