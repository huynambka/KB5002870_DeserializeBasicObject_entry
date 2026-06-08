using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPIntegerDatesWritingJsonWebSecurityTokenHandler : JsonWebSecurityTokenHandler
{
	public override string WriteTokenAsString(SecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (!(token is SPIntegerDatesWritingJsonWebSecurityToken sPIntegerDatesWritingJsonWebSecurityToken))
		{
			throw new ArgumentException("Unsupported token type", "token");
		}
		if (((JsonWebSecurityToken)sPIntegerDatesWritingJsonWebSecurityToken).CanWriteSourceData)
		{
			return ((JsonWebSecurityToken)sPIntegerDatesWritingJsonWebSecurityToken).WriteSourceData();
		}
		IDictionary<string, string> self = ((JsonWebSecurityToken)sPIntegerDatesWritingJsonWebSecurityToken).CreateHeaderClaims();
		IDictionary<string, object> self2 = sPIntegerDatesWritingJsonWebSecurityToken.CreatePayloadClaimsWithIntegerDates();
		string text = null;
		text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
		{
			SPBase64UrlEncoder.Encode(self.EncodeToJson()),
			SPBase64UrlEncoder.Encode(self2.EncodeToJson())
		});
		string text2 = ((JsonWebSecurityTokenHandler)this).Sign(text, ((JsonWebSecurityToken)sPIntegerDatesWritingJsonWebSecurityToken).SigningCredentials);
		return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { text, text2 });
	}
}
