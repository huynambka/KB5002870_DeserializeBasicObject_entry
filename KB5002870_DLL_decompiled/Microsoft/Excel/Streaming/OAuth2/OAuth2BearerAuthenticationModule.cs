using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using Microsoft.AnalysisServices.Streaming;

namespace Microsoft.Excel.Streaming.OAuth2;

internal sealed class OAuth2BearerAuthenticationModule : IAuthenticationModule
{
	private static Dictionary<object, HttpAuthenticationChallenge[]> _PreAuthenticationCache = InitializePreAuthenticationCache();

	public string AuthenticationType => "Bearer";

	public bool CanPreAuthenticate => true;

	private static Dictionary<object, HttpAuthenticationChallenge[]> InitializePreAuthenticationCache()
	{
		return new Dictionary<object, HttpAuthenticationChallenge[]>();
	}

	internal OAuth2BearerAuthenticationModule()
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::OAuth2BearerAuthenticationModule Ctor");
	}

	private string GetInnerExceptionResponse(Exception ex)
	{
		try
		{
			WebResponse response;
			if (ex != null && ex.InnerException is WebException ex2 && (response = ex2.Response) != null)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				string[] allKeys = response.Headers.AllKeys;
				foreach (string text in allKeys)
				{
					dictionary[text] = response.Headers[text];
				}
				Stream responseStream;
				if ((responseStream = response.GetResponseStream()) != null)
				{
					return new StreamReader(responseStream).ReadToEnd();
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public Authorization Authenticate(string challenge, WebRequest request, ICredentials credentials)
	{
		if (!(credentials is OAuth2BearerCredentials oauthCredentials))
		{
			return null;
		}
		Authorization result = null;
		try
		{
			result = InternalAuthenticate(challenge, request, oauthCredentials);
		}
		catch (Exception)
		{
		}
		return result;
	}

	public Authorization PreAuthenticate(WebRequest request, ICredentials credentials)
	{
		if (!(credentials is OAuth2BearerCredentials oauthCredentials))
		{
			return null;
		}
		Authorization result = null;
		try
		{
			result = InternalAuthenticate(null, request, oauthCredentials);
		}
		catch (Exception)
		{
		}
		return result;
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
		object authority = request.RequestUri.Authority;
		if (authority == null)
		{
			return null;
		}
		HttpAuthenticationChallenge[] value;
		if (challenge == null)
		{
			if (!_PreAuthenticationCache.TryGetValue(authority, out value))
			{
				return null;
			}
		}
		else
		{
			HttpAuthenticationResponseHeader httpAuthenticationResponseHeader = HttpAuthenticationResponseHeader.Parse(challenge);
			value = httpAuthenticationResponseHeader.FindChallenges("Bearer").ToArray();
			if (httpAuthenticationResponseHeader != null)
			{
				_PreAuthenticationCache[authority] = value;
			}
		}
		if (value == null)
		{
			return null;
		}
		return oauthCredentials.Authenticate(value, request);
	}
}
