using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.S2S.Tokens;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPIntegerDatesWritingJsonWebSecurityToken : JsonWebSecurityToken
{
	internal class EpochTime
	{
		private long _secondsSinceUnixEpoch;

		public static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

		public long SecondsSinceUnixEpoch => _secondsSinceUnixEpoch;

		public EpochTime(DateTime dateTime)
		{
			if (dateTime < UnixEpoch)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "DateTime must be greater than or equal to {0}", new object[1] { UnixEpoch.ToString() });
				throw new ArgumentOutOfRangeException("dateTime", message);
			}
			_secondsSinceUnixEpoch = (long)(dateTime - UnixEpoch).TotalSeconds;
		}
	}

	public SPIntegerDatesWritingJsonWebSecurityToken(string issuer, string audience, DateTime validFrom, DateTime validTo, IEnumerable<JsonWebTokenClaim> claims, SigningCredentials signingCredentials)
		: base(issuer, audience, validFrom, validTo, claims, signingCredentials)
	{
	}

	private long GetTimeInSeconds(DateTime time)
	{
		return new EpochTime(time).SecondsSinceUnixEpoch;
	}

	public IDictionary<string, object> CreatePayloadClaimsWithIntegerDates()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.Ordinal);
		dictionary.Add("aud", ((JsonWebSecurityToken)this).Audience);
		dictionary.Add("iss", ((JsonWebSecurityToken)this).Issuer);
		dictionary.Add("nbf", GetTimeInSeconds(((SecurityToken)(object)this).ValidFrom));
		dictionary.Add("exp", GetTimeInSeconds(((SecurityToken)(object)this).ValidTo));
		foreach (JsonWebTokenClaim claim in ((JsonWebSecurityToken)this).Claims)
		{
			dictionary.Add(claim.ClaimType, claim.Value);
		}
		return dictionary;
	}
}
