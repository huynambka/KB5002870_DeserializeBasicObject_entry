using System;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Saml11;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B59 RID: 2905
	internal class SPSaml11BaseTokenHandler : Saml11SecurityTokenHandler
	{
		// Token: 0x06007C0D RID: 31757 RVA: 0x0038F274 File Offset: 0x0038D474
		internal SPSaml11BaseTokenHandler()
		{
		}

		// Token: 0x06007C0E RID: 31758 RVA: 0x0038F27C File Offset: 0x0038D47C
		internal SPSaml11BaseTokenHandler(XmlNodeList customConfigElements)
			: base(customConfigElements)
		{
		}

		// Token: 0x06007C0F RID: 31759 RVA: 0x0038F288 File Offset: 0x0038D488
		protected override SamlAttributeStatement CreateAttributeStatement(SamlSubject samlSubject, IClaimsIdentity subject, Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor tokenDescriptor)
		{
			SamlAttributeStatement samlAttributeStatement;
			using (new SPMonitoredScope("SPSaml11BaseTokenHandler.CreateAttributeStatement"))
			{
				subject.CompressGroupSid();
				samlAttributeStatement = base.CreateAttributeStatement(samlSubject, subject, tokenDescriptor);
			}
			return samlAttributeStatement;
		}

		// Token: 0x06007C10 RID: 31760 RVA: 0x0038F2D0 File Offset: 0x0038D4D0
		protected override void ProcessAttributeStatement(SamlAttributeStatement samlStatement, IClaimsIdentity subject, string issuer)
		{
			using (new SPMonitoredScope("SPSaml11BaseTokenHandler.ProcessAttributeStatement"))
			{
				base.ProcessAttributeStatement(samlStatement, subject, issuer);
				subject.DecompressGroupSid();
			}
		}

		// Token: 0x06007C11 RID: 31761 RVA: 0x0038F314 File Offset: 0x0038D514
		protected override bool TryResolveIssuerToken(Saml11Assertion assertion, SecurityTokenResolver issuerResolver, out SecurityToken token)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(0U), ULSCat.msoulscat_WSS_SecurityTokenHandler, "assertion", assertion);
			SecurityKeyIdentifier securityKeyIdentifier = null;
			token = null;
			bool flag;
			if (issuerResolver == null)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The issuerResolve is null.");
				flag = false;
			}
			else if (assertion.SigningCredentials == null)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The signing credentials is null.");
				flag = false;
			}
			else if (assertion.SigningCredentials.SigningKeyIdentifier == null)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The signing credentials signing key identifier is null.");
				flag = false;
			}
			else if (assertion.SigningCredentials.SigningKeyIdentifier.Count != 1)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The signing credentials signing key identifier does not have a single key. Count: '{0}'.", new object[] { securityKeyIdentifier.Count });
				flag = false;
			}
			else if (!issuerResolver.TryResolveToken(assertion.SigningCredentials.SigningKeyIdentifier, out token))
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "The signing credentials signing key identifier did not resolve.");
				flag = false;
			}
			else
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Verbose, "The signing credentials signing key identifier did resolve.");
				flag = true;
			}
			return flag;
		}

		// Token: 0x06007C12 RID: 31762 RVA: 0x0038F41C File Offset: 0x0038D61C
		protected override Saml11Assertion ReadAssertion(XmlReader reader)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(0U), ULSCat.msoulscat_WSS_SecurityTokenHandler, "reader", reader);
			Saml11Assertion saml11Assertion = base.ReadAssertion(reader);
			if (saml11Assertion != null && saml11Assertion.SigningCredentials != null && saml11Assertion.SigningCredentials.SigningKeyIdentifier != null && saml11Assertion.SigningCredentials.SigningKeyIdentifier.Count != 1)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_SecurityTokenHandler, ULSTraceLevel.Unexpected, "There are multiple keys on the token.");
				throw new XmlException();
			}
			return saml11Assertion;
		}
	}
}
