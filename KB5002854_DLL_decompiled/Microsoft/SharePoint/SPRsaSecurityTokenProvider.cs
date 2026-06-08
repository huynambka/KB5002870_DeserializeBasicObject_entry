using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal sealed class SPRsaSecurityTokenProvider : SecurityTokenProvider
{
	private RsaSecurityToken m_Token;

	internal SPRsaSecurityTokenProvider(RsaSecurityToken token)
	{
		if (token == null)
		{
			ULS.SendTraceTag(24749197u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.Unexpected, "The token is null so throwing.");
			throw new ArgumentNullException("token");
		}
		m_Token = token;
	}

	protected override SecurityToken GetTokenCore(TimeSpan timeout)
	{
		return m_Token;
	}
}
