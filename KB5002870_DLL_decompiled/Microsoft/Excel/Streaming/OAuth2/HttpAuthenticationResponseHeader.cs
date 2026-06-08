using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Streaming;

namespace Microsoft.Excel.Streaming.OAuth2;

internal sealed class HttpAuthenticationResponseHeader
{
	private List<HttpAuthenticationChallenge> _challenges;

	internal IEnumerable<HttpAuthenticationChallenge> Challenges => _challenges.AsReadOnly();

	private HttpAuthenticationResponseHeader(IEnumerable<HttpAuthenticationChallenge> challenges)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::HttpAuthenticationResponseHeader Ctor");
		_challenges = new List<HttpAuthenticationChallenge>(challenges);
	}

	internal static HttpAuthenticationResponseHeader Parse(string wwwAuthenticateHeader)
	{
		IEnumerable<HttpAuthenticationChallenge> challenges = EnumerateChallengesRelaxed(wwwAuthenticateHeader);
		return new HttpAuthenticationResponseHeader(challenges);
	}

	private static IEnumerable<HttpAuthenticationChallenge> EnumerateChallengesRelaxed(string header)
	{
		HttpTokenReader reader = new HttpTokenReader(header);
		HttpAuthenticationChallenge challenge = null;
		reader.SkipLinearWhiteSpace(optional: true);
		while (!reader.EndOfContent && reader.PeekChar() == ',')
		{
			reader.SkipChar(',');
			reader.SkipLinearWhiteSpace(optional: true);
		}
		while (!reader.EndOfContent)
		{
			string token = reader.ReadToken();
			reader.SkipLinearWhiteSpace(optional: true);
			if (!reader.EndOfContent && reader.PeekChar() == '=')
			{
				reader.SkipChar('=');
				reader.SkipLinearWhiteSpace(optional: true);
				string value = reader.ReadTokenOrQuotedString(optional: true);
				reader.SkipLinearWhiteSpace(optional: true);
				challenge?.AddParameter(token, value);
			}
			else
			{
				if (challenge != null)
				{
					yield return challenge;
				}
				challenge = new HttpAuthenticationChallenge(token);
				if (!reader.EndOfContent && reader.PeekChar() == ',')
				{
					yield return challenge;
					challenge = null;
				}
			}
			while (!reader.EndOfContent && reader.PeekChar() == ',')
			{
				reader.SkipChar(',');
				reader.SkipLinearWhiteSpace(optional: true);
			}
		}
		if (challenge != null)
		{
			yield return challenge;
		}
	}

	internal IEnumerable<HttpAuthenticationChallenge> FindChallenges(string scheme)
	{
		foreach (HttpAuthenticationChallenge challenge in Challenges)
		{
			if (string.Compare(scheme, challenge.Scheme, StringComparison.OrdinalIgnoreCase) == 0)
			{
				yield return challenge;
			}
		}
	}
}
