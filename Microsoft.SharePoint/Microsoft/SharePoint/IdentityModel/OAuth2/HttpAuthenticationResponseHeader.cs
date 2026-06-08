using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D40 RID: 7488
	internal sealed class HttpAuthenticationResponseHeader
	{
		// Token: 0x06012893 RID: 75923 RVA: 0x0071B3BE File Offset: 0x007195BE
		private HttpAuthenticationResponseHeader(IEnumerable<HttpAuthenticationChallenge> challenges)
		{
			this._challenges = new List<HttpAuthenticationChallenge>(challenges);
		}

		// Token: 0x06012894 RID: 75924 RVA: 0x0071B3D4 File Offset: 0x007195D4
		internal static HttpAuthenticationResponseHeader Parse(string wwwAuthenticateHeader)
		{
			IEnumerable<HttpAuthenticationChallenge> enumerable = HttpAuthenticationResponseHeader.EnumerateChallengesRelaxed(wwwAuthenticateHeader);
			return new HttpAuthenticationResponseHeader(enumerable);
		}

		// Token: 0x06012895 RID: 75925 RVA: 0x0071B684 File Offset: 0x00719884
		private static IEnumerable<HttpAuthenticationChallenge> EnumerateChallengesRelaxed(string header)
		{
			HttpTokenReader reader = new HttpTokenReader(header);
			HttpAuthenticationChallenge challenge = null;
			reader.SkipLinearWhiteSpace(true);
			while (!reader.EndOfContent)
			{
				if (reader.PeekChar() != ',')
				{
					break;
				}
				reader.SkipChar(',');
				reader.SkipLinearWhiteSpace(true);
			}
			while (!reader.EndOfContent)
			{
				string token = reader.ReadToken();
				reader.SkipLinearWhiteSpace(true);
				if (!reader.EndOfContent && reader.PeekChar() == '=')
				{
					reader.SkipChar('=');
					reader.SkipLinearWhiteSpace(true);
					string text = reader.ReadTokenOrQuotedString(true);
					reader.SkipLinearWhiteSpace(true);
					if (challenge != null)
					{
						challenge.AddParameter(token, text);
					}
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
					reader.SkipLinearWhiteSpace(true);
				}
			}
			if (challenge != null)
			{
				yield return challenge;
			}
			yield break;
		}

		// Token: 0x17005A00 RID: 23040
		// (get) Token: 0x06012896 RID: 75926 RVA: 0x0071B6A1 File Offset: 0x007198A1
		internal IEnumerable<HttpAuthenticationChallenge> Challenges
		{
			get
			{
				return this._challenges.AsReadOnly();
			}
		}

		// Token: 0x06012897 RID: 75927 RVA: 0x0071B860 File Offset: 0x00719A60
		internal IEnumerable<HttpAuthenticationChallenge> FindChallenges(string scheme)
		{
			foreach (HttpAuthenticationChallenge challenge in this.Challenges)
			{
				if (string.Compare(scheme, challenge.Scheme, StringComparison.OrdinalIgnoreCase) == 0)
				{
					yield return challenge;
				}
			}
			yield break;
		}

		// Token: 0x0400C36B RID: 50027
		private List<HttpAuthenticationChallenge> _challenges;
	}
}
