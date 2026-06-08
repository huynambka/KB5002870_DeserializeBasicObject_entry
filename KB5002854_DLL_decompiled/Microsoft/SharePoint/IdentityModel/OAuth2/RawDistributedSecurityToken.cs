using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

[Serializable]
internal class RawDistributedSecurityToken
{
	private string _rawToken;

	private DateTime _validFrom;

	private DateTime _validTo;

	private string _correlationId;

	public DateTime ValidFrom => _validFrom;

	public DateTime ValidTo => _validTo;

	public string Value => _rawToken;

	public string OriginalCorrelationId => _correlationId;

	public RawDistributedSecurityToken(string rawToken, DateTime validFrom, DateTime validTo)
	{
		_rawToken = rawToken;
		_validFrom = validFrom;
		_validTo = validTo;
		_correlationId = ULS.CorrelationGet().ToString("D");
	}
}
