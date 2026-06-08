namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal class SqmConstants
{
	internal enum SqmBcsCallScope
	{
		Unknown,
		AppScope,
		Tenant
	}

	internal enum SqmServerInstallationType
	{
		Unknown,
		Online,
		OnPremise
	}

	internal enum SqmLobAuthenticationMode
	{
		Unknown,
		PassThrough,
		RevertToSelf,
		Credentials,
		WindowsCredentials,
		DigestCredentials,
		ClientCertificate,
		Anonymous,
		RdbCredentials
	}

	internal enum SqmWebAppAuthMode
	{
		Unknown = 0,
		Windows = 1,
		FbaClaims = 2,
		TrustedProvider = 3,
		SecurityTokenService = 4,
		ClaimProvider = 5,
		WindowsClassic = 10
	}

	internal enum SqmCallerType
	{
		Unkonwn,
		CSOM,
		Server
	}

	internal enum LobHostLocationType
	{
		Intranet,
		Internet
	}

	internal enum SqmLobConnectionType
	{
		Unknown,
		NonHybrid,
		Hybrid
	}
}
