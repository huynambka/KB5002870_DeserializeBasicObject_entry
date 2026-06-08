using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.IdentityModel;

public sealed class SPSessionSecurityTokenHandler : SessionSecurityTokenHandler
{
	private static ReadOnlyCollection<CookieTransform> s_Transforms = new List<CookieTransform>
	{
		(CookieTransform)new DeflateCookieTransform(),
		(CookieTransform)new RsaEncryptionCookieTransform(SPSecurityTokenServiceManager.Local.LocalLoginProvider.EncryptionCertificate)
	}.AsReadOnly();

	public SPSessionSecurityTokenHandler()
		: this(s_Transforms)
	{
	}

	public SPSessionSecurityTokenHandler(ReadOnlyCollection<CookieTransform> transforms)
		: base(s_Transforms)
	{
	}

	public SPSessionSecurityTokenHandler(XmlNodeList customConfigElements)
		: base(s_Transforms)
	{
	}

	public SPSessionSecurityTokenHandler(ReadOnlyCollection<CookieTransform> transforms, SecurityTokenCache tokenCache, TimeSpan tokenLifetime)
		: base(s_Transforms, tokenCache, tokenLifetime)
	{
	}
}
