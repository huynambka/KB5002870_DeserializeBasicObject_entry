using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

internal sealed class OAuth2BearerAuthenticationModule : IAuthenticationModule
{
	private static readonly SPWeakReferenceMruCache<object, HttpAuthenticationChallenge[]> _PreAuthenticationCache = InitializePreAuthenticationCache();

	private static readonly Guid OAuth401ChallengeKillSwitch = new Guid("13756103-f777-4aa4-9cc6-be6be35f513b");

	public string AuthenticationType => "Bearer";

	public bool CanPreAuthenticate => true;

	private static SPWeakReferenceMruCache<object, HttpAuthenticationChallenge[]> InitializePreAuthenticationCache()
	{
		return new SPWeakReferenceMruCache<object, HttpAuthenticationChallenge[]>("OAuth2PreAuthenticationCache", 500, 100000);
	}

	internal OAuth2BearerAuthenticationModule()
	{
	}

	public Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials)
	{
		if (!(credentials is OAuth2BearerCredentials oauthCredentials))
		{
			return null;
		}
		using (CreateDiagnosticsContext(oauthCredentials))
		{
			ULS.SendTraceTag(1591300u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Authenticating OAuth2 Bearer challenge.");
			using (new SPMonitoredScope("Authenticate OAuth2 Bearer challenge"))
			{
				Authorization result = null;
				try
				{
					result = InternalAuthenticate(challenge, request, oauthCredentials);
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(4542795u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Authenticating OAuth2 Bearer Challenge failed. Exception: {0}", ex.ToString());
				}
				return result;
			}
		}
	}

	public Authorization PreAuthenticate(WebRequest request, ICredentials credentials)
	{
		if (!(credentials is OAuth2BearerCredentials oauthCredentials))
		{
			return null;
		}
		using (CreateDiagnosticsContext(oauthCredentials))
		{
			ULS.SendTraceTag(1591301u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Pre-authenticating OAuth2 Bearer credentials.");
			using (new SPMonitoredScope("Pre-authenticate OAuth2 Bearer credentials"))
			{
				Authorization result = null;
				try
				{
					result = InternalAuthenticate(null, request, oauthCredentials);
				}
				catch (Exception ex)
				{
					if (SPUtility.FIsFatalException(ex))
					{
						throw;
					}
					ULS.SendTraceTag(4542796u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Pre-Authenticating OAuth2 Bearer Challenge failed. Exception: {0}", ex.ToString());
				}
				return result;
			}
		}
	}

	private Authorization InternalAuthenticate(string challenge, WebRequest request, OAuth2BearerCredentials oauthCredentials)
	{
		if (request == null)
		{
			return null;
		}
		if (oauthCredentials == null)
		{
			return null;
		}
		ULS.SendTraceTag(5645466u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Authenticating using cached prefixes. Request: '{0}' Challenge: '{1}' Credentials: {2}", request.RequestUri, challenge, oauthCredentials);
		return InternalAuthenticateUsingCachePrefix(challenge, request, oauthCredentials);
	}

	private Authorization InternalAuthenticateUsingCachePrefix(string challenge, WebRequest request, OAuth2BearerCredentials oauthCredentials)
	{
		HttpAuthenticationChallenge[] value = null;
		if (request == null)
		{
			return null;
		}
		if (oauthCredentials == null)
		{
			return null;
		}
		if (null == request.RequestUri)
		{
			return null;
		}
		bool flag = SPKillSwitch.IsActivated(OAuth401ChallengeKillSwitch, "10/16/2017", "SPPOP_401Challenge");
		if (challenge == null)
		{
			if (!flag && !oauthCredentials.IsMultiTenantUrl)
			{
				if (_PreAuthenticationCache.TryGetValue(request.RequestUri.Authority, out value))
				{
					ULS.SendTraceTag(25179155u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Found challenge in cache (via Authority lookup). Request: '{0}' Challenge: '{1}' Credentials: {2} Uri: {3}", request.RequestUri, challenge, oauthCredentials, request.RequestUri.Authority);
				}
			}
			else
			{
				value = null;
				string[] preAuthenticateRequestParts = GetPreAuthenticateRequestParts(request.RequestUri);
				foreach (string text in preAuthenticateRequestParts)
				{
					if (_PreAuthenticationCache.TryGetValue(text, out value))
					{
						ULS.SendTraceTag(5645468u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Found challenge in cache. Request: '{0}' Challenge: '{1}' Credentials: {2} Uri: {3}", request.RequestUri, challenge, oauthCredentials, text);
						break;
					}
				}
			}
			if (value == null)
			{
				ULS.SendTraceTag(5645469u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Failed to find challenge in cache. Request: '{0}' Challenge: '{1}' Credentials: {2}", request.RequestUri, challenge, oauthCredentials);
			}
		}
		else
		{
			HttpAuthenticationResponseHeader httpAuthenticationResponseHeader = HttpAuthenticationResponseHeader.Parse(challenge);
			if (httpAuthenticationResponseHeader != null)
			{
				value = httpAuthenticationResponseHeader.FindChallenges("Bearer").ToArray();
			}
			if (value != null)
			{
				string[] preAuthenticateRequestParts2 = GetPreAuthenticateRequestParts(request.RequestUri);
				ULS.SendTraceTag(5645470u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Adding challenge to cache. Request: '{0}' Challenge: '{1}' Credentials: {2} Uri: {3}", request.RequestUri, challenge, oauthCredentials, preAuthenticateRequestParts2[0]);
				if (!flag && !oauthCredentials.IsMultiTenantUrl)
				{
					_PreAuthenticationCache.Add(request.RequestUri.Authority, value, DateTime.UtcNow + TimeSpan.FromDays(1.0));
				}
				else
				{
					_PreAuthenticationCache.Add(preAuthenticateRequestParts2[0], value, DateTime.UtcNow + TimeSpan.FromDays(1.0));
				}
			}
		}
		if (value == null)
		{
			ULS.SendTraceTag(5645471u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "No challenge found in cache. Request: '{0}' Challenge: '{1}' Credentials: {2}", request.RequestUri, challenge, oauthCredentials);
			return null;
		}
		Authorization authorization = oauthCredentials.Authenticate(value, request);
		if (authorization == null)
		{
			ULS.SendTraceTag(5645472u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "No authorization return for OAuth2 Bearer credentials. Request: '{0}' Challenge: '{1}' Credentials: {2}", request.RequestUri, challenge, oauthCredentials);
		}
		return authorization;
	}

	private string[] GetPreAuthenticateRequestParts(Uri uri)
	{
		string text = uri.GetComponents(UriComponents.SchemeAndServer | UriComponents.UserInfo, UriFormat.UriEscaped);
		Stack<string> stack = new Stack<string>(uri.Segments.Length);
		for (int i = 0; i < uri.Segments.Length; i++)
		{
			text += uri.Segments[i];
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			stack.Push(text);
		}
		return stack.ToArray();
	}

	private static SPAsyncThreadDiagnosticsContext CreateDiagnosticsContext(OAuth2BearerCredentials oauthCredentials)
	{
		Guid guid = ULS.CorrelationGetVisibleID();
		Guid guid2 = oauthCredentials?.CorrelationId ?? Guid.Empty;
		SPAsyncThreadDiagnosticsContext result = null;
		if (guid.CompareTo(Guid.Empty) != 0 && guid.CompareTo(guid2) == 0)
		{
			ULS.SendTraceTag(6095758u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "CreateDiagnosticsContext: Correlation id from oauth credentials is already set, returning null.");
			return null;
		}
		try
		{
			ULSTraceLevel level = ULSTraceLevel.Unexpected;
			if (!ULS.GetOverrideTraceLevel(ref level))
			{
				level = ULSTraceLevel.Unexpected;
			}
			Guid guid3 = Guid.Empty;
			if (guid2.CompareTo(Guid.Empty) != 0)
			{
				guid3 = guid2;
				ULS.SendTraceTag(6095759u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "CreateDiagnosticsContext: Correlation id '{0}' from oauth credentials will be used to create diagnostics context. Correlation id in current thread: {1}", guid3, guid);
			}
			else if (guid.CompareTo(Guid.Empty) == 0)
			{
				guid3 = SPMonitoredScope.CreateUlsCorrelationId();
				ULS.SendTraceTag(6095760u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "CreateDiagnosticsContext: New correlation id '{0}' will be used to create diagnostics context.", guid3);
			}
			if (guid3.CompareTo(Guid.Empty) != 0)
			{
				ULS.SendTraceTag(6095761u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Creating SPAsyncThreadDiagnosticsContext with correlation id: '{0}'", guid3);
				result = new SPAsyncThreadDiagnosticsContext(guid2, level);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6095762u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Failed to create SPAsyncThreadDiagnosticsContext: {0}", ex.ToString());
		}
		return result;
	}
}
