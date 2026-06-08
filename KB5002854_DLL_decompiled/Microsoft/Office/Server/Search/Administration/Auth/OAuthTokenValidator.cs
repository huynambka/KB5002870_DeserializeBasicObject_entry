using System;
using System.Collections.Specialized;
using System.IdentityModel;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Reflection;
using Microsoft.Exchange.OAuth.Core;
using Microsoft.Exchange.OAuth.Core.Common;
using Microsoft.Exchange.OAuth.Core.Common.Output;
using Microsoft.Exchange.OAuth.UserMode;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Auth;

public class OAuthTokenValidator : IOAuthTokenValidator
{
	public static void InitializeOAuthModuleSti(string settingsFilePath)
	{
		InitializeOAuthModule(settingsFilePath, (IProcessSettings)(object)new ProcessSettings());
	}

	public static void InitializeOAuthModuleSp(string settingsFilePath)
	{
		ULS.SendTraceTag(25186884u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SettingsFilePath:{0}", settingsFilePath);
		UserModeOAuthSettings.SettingsFilePath = settingsFilePath;
		UserModeOAuthSettings.InitializeOffBox((IProcessSettings)(object)new ChameleonProcessSettings(), (IOAuthTracer)null, (IEventLogger)null);
	}

	public static void InitializeOAuthModule(string settingsFilePath, IProcessSettings processSettings)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		IEventLogger val = (IEventLogger)(object)new EventLogger();
		IOAuthTracer val2 = (IOAuthTracer)new UserModeOAuthTracer();
		UserModeOAuthSettings.SettingsFilePath = settingsFilePath;
		UserModeOAuthSettings.InitializeOffBox(processSettings, val2, val);
	}

	public AuthenticatedUser Authenticate(NameValueCollection headers, Uri requestUrl)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		try
		{
			headers.Remove("msExchProxyUri");
			OAuthAuthenticator val = new OAuthAuthenticator();
			OAuthAuthenticatorInput val2 = new OAuthAuthenticatorInput(headers, requestUrl);
			LoggingProperties val4 = default(LoggingProperties);
			OAuthIdentity val3 = val.Authenticate(val2, ref val4);
			ValidateIdentity(val3);
			return new AuthenticatedUser(((UserBase)val3.User).NetId, ((OutputTenantBase)val3.Tenant).Guid);
		}
		catch (SecurityTokenValidationException ex)
		{
			if (IsInvalidLifetime(ex))
			{
				throw AuthException.WithLoggableMessage(AuthException.AuthenticationFailureReason.InvalidLifetime, ex.Message, ex);
			}
			throw AuthException.Create(AuthException.AuthenticationFailureReason.InvalidToken, ex);
		}
		catch (SignatureVerificationFailedException ex2)
		{
			throw AuthException.WithLoggableMessage(AuthException.AuthenticationFailureReason.InvalidSignature, ex2.Message, ex2);
		}
		catch (SecurityTokenException originalException)
		{
			throw AuthException.Create(AuthException.AuthenticationFailureReason.InvalidToken, originalException);
		}
		catch (Exception ex3)
		{
			if (ex3.GetType().FullName == "Microsoft.Exchange.OAuth.Core.InvalidOAuthTokenException")
			{
				throw ConvertOAuthTokenException(ex3);
			}
			ULS.SendTraceTag(25186885u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to validate the token. Exception: {0}", ex3);
			throw AuthException.Create(AuthException.AuthenticationFailureReason.UnknownFailure, ex3);
		}
	}

	private static Exception ConvertOAuthTokenException(Exception ex)
	{
		Type type = ex.GetType();
		PropertyInfo property = type.GetProperty("ErrorCode");
		object arg = ((property == null) ? "[Missing ErrorCode field]" : property.GetValue(ex));
		PropertyInfo property2 = type.GetProperty("ErrorCategory");
		object arg2 = ((property2 == null) ? "[Missing ErrorCategory field]" : property2.GetValue(ex));
		return AuthException.WithLoggableMessage(AuthException.AuthenticationFailureReason.InvalidOAuthTokenException, $"{arg}: {arg2}", ex);
	}

	private static bool IsInvalidLifetime(SecurityTokenValidationException exception)
	{
		string message = exception.Message;
		if (!message.StartsWith("Jwt10305", StringComparison.OrdinalIgnoreCase))
		{
			return message.StartsWith("Jwt10306", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static void ValidateIdentity(OAuthIdentity identity)
	{
		if (!((OAuthIdentityBase)identity).IsAuthenticated)
		{
			throw AuthException.WithLoggableMessage(AuthException.AuthenticationFailureReason.InvalidIdentity, "User is not authenticated");
		}
		Guid guid = ((OutputTenantBase)identity.Tenant).Guid;
		if (guid == Guid.Empty)
		{
			throw AuthException.WithLoggableMessage(AuthException.AuthenticationFailureReason.InvalidIdentity, "Tenant Guid is required");
		}
		string netId = ((UserBase)identity.User).NetId;
		if (string.IsNullOrEmpty(netId))
		{
			throw AuthException.WithLoggableMessage(AuthException.AuthenticationFailureReason.InvalidIdentity, "PUID is required");
		}
		string[] array = identity.Application.DelegatedPermissions.Split(' ');
		if (!array.Contains("sites.search.all"))
		{
			throw AuthException.WithLoggableMessage(AuthException.AuthenticationFailureReason.InvalidIdentity, "Required scope is missing, got " + array);
		}
	}
}
