using System;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Exchange.OAuth.Core.Common;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Auth;

internal class EventLogger : IEventLogger
{
	private static readonly string LogPrefix = typeof(OAuthTokenValidator).Name;

	public void LogEventOAuthFailToLoadLocalConfiguration(string message, params object[] args)
	{
		LogInitializationProblem("FailToLoadLocalConfiguration", message, args);
	}

	public void LogEventOAuthFailToReadSigningCertificates(string message, params object[] args)
	{
		LogInitializationProblem("FailToReadSigningCertificates", message, args);
	}

	public void LogEventOAuthSigningCertificateNotFoundOrMissingPrivateKey(string message, params object[] args)
	{
		LogInitializationProblem("SigningCertificateNotFoundOrMissingPrivateKey", message, args);
	}

	public void LogEventOAuthMoreThanOneAuthServerWithAuthorizationEndpoint(string message, params object[] args)
	{
		LogInitializationProblem("MoreThanOneAuthServerWithAuthorizationEndpoint", message, args);
	}

	public void LogEventOAuthFailedToCreateAuthenticationHandler(string message, params object[] args)
	{
		LogInitializationProblem("FailedToCreateAuthenticationHandler", message, args);
	}

	public void LogEventStiFailToLoadSapInfo(string message, params object[] args)
	{
		LogInitializationProblem("StiFailToLoadSapInfo", message, args);
	}

	public void LogEventStiFailToDeserializeSapInfo(string message, params object[] args)
	{
		LogInitializationProblem("StiFailToDeserializeSapInfo", message, args);
	}

	public void LogEventStiFailToParseSapInfo(string message, params object[] args)
	{
		LogInitializationProblem("StiFailToParseSapInfo", message, args);
	}

	public void LogEventOAuthAuthServerMissingCertificates(string message, params object[] args)
	{
		LogInitializationProblem("OAuthAuthServerMissingCertificates", message, args);
	}

	public void LogEventOAuthPartnerApplicationMissingCertificates(string message, params object[] args)
	{
		LogInitializationProblem("OAuthPartnerApplicationMissingCertificates", message, args);
	}

	public void LogEventOAuthNewCertificatesFromMetadataUrl(string message, params object[] args)
	{
		LogInitializationProblem("OAuthNewCertificatesFromMetadataUrl", message, args);
	}

	public void LogEventOAuthFailedWhileReadingMetadata(string message, params object[] args)
	{
		LogInitializationProblem("OAuthFailedWhileReadingMetadata(", message, args);
	}

	public void LogEventOAuthFailToAuthenticateToken(string message, params object[] args)
	{
		GetLastExceptionOrNull(args);
		string output = string.Format("{0}: {1}; {2}; {3}", LogPrefix, "Failed to authenticate token", message, TypesString(args));
		ULS.SendTraceTag(24413149u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, output);
	}

	private static Exception GetLastExceptionOrNull(object[] args)
	{
		if (args == null)
		{
			return null;
		}
		return args.LastOrDefault((object e) => e is Exception) as Exception;
	}

	private static string TypesString(object[] args)
	{
		if (args == null)
		{
			return "[]";
		}
		return ToStringUtils.ConcatenateToString<string>(args.Select((object e) => e.GetType().Name));
	}

	private void LogInitializationProblem(string errorType, string message, object[] args)
	{
		Exception lastExceptionOrNull = GetLastExceptionOrNull(args);
		string output = $"{LogPrefix}: {errorType}; {message}; {TypesString(args)}";
		if (lastExceptionOrNull != null)
		{
			ULS.SendExceptionTag(24413150u, ULSCat.msoulscat_SEARCH_Query, lastExceptionOrNull, output);
		}
		else
		{
			ULS.SendTraceTag(24413151u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, message);
		}
	}
}
