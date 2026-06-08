using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Saml11;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPSaml11BaseTokenHandler : Saml11SecurityTokenHandler
{
	internal SPSaml11BaseTokenHandler()
	{
	}

	internal SPSaml11BaseTokenHandler(XmlNodeList customConfigElements)
		: base(customConfigElements)
	{
	}

	protected override SamlAttributeStatement CreateAttributeStatement(SamlSubject samlSubject, IClaimsIdentity subject, SecurityTokenDescriptor tokenDescriptor)
	{
		using (new SPMonitoredScope("SPSaml11BaseTokenHandler.CreateAttributeStatement"))
		{
			subject.CompressGroupSid();
			return ((Saml11SecurityTokenHandler)this).CreateAttributeStatement(samlSubject, subject, tokenDescriptor);
		}
	}

	protected override void ProcessAttributeStatement(SamlAttributeStatement samlStatement, IClaimsIdentity subject, string issuer)
	{
		using (new SPMonitoredScope("SPSaml11BaseTokenHandler.ProcessAttributeStatement"))
		{
			((Saml11SecurityTokenHandler)this).ProcessAttributeStatement(samlStatement, subject, issuer);
			subject.DecompressGroupSid();
		}
	}

	protected override bool TryResolveIssuerToken(Saml11Assertion assertion, SecurityTokenResolver issuerResolver, out SecurityToken token)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_SecurityTokenHandler, "assertion", assertion);
		bool flag = false;
		SecurityKeyIdentifier securityKeyIdentifier = null;
		token = null;
		if (issuerResolver == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The issuerResolve is null.");
			return false;
		}
		if (((SamlAssertion)(object)assertion).SigningCredentials == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The signing credentials is null.");
			return false;
		}
		if (((SamlAssertion)(object)assertion).SigningCredentials.SigningKeyIdentifier == null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The signing credentials signing key identifier is null.");
			return false;
		}
		if (((SamlAssertion)(object)assertion).SigningCredentials.SigningKeyIdentifier.Count != 1)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The signing credentials signing key identifier does not have a single key. Count: '{0}'.", securityKeyIdentifier.Count);
			return false;
		}
		if (!issuerResolver.TryResolveToken(((SamlAssertion)(object)assertion).SigningCredentials.SigningKeyIdentifier, out token))
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The signing credentials signing key identifier did not resolve.");
			return false;
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Verbose, "The signing credentials signing key identifier did resolve.");
		return true;
	}

	protected override Saml11Assertion ReadAssertion(XmlReader reader)
	{
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_SecurityTokenHandler, "reader", reader);
		Saml11Assertion val = ((Saml11SecurityTokenHandler)this).ReadAssertion(reader);
		if (val != null && ((SamlAssertion)(object)val).SigningCredentials != null && ((SamlAssertion)(object)val).SigningCredentials.SigningKeyIdentifier != null && ((SamlAssertion)(object)val).SigningCredentials.SigningKeyIdentifier.Count != 1)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "There are multiple keys on the token.");
			throw new XmlException();
		}
		return val;
	}
}
