using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.IO;
using System.ServiceModel.Security.Tokens;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.SecurityTokenService;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityServices;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001AFE RID: 6910
	internal class SPIdentityProofTokenHandler : Microsoft.IdentityModel.Tokens.SecurityTokenHandler
	{
		// Token: 0x06011301 RID: 70401 RVA: 0x006AA8DF File Offset: 0x006A8ADF
		internal SPIdentityProofTokenHandler()
		{
		}

		// Token: 0x06011302 RID: 70402 RVA: 0x006AA8E7 File Offset: 0x006A8AE7
		public SPIdentityProofTokenHandler(Microsoft.IdentityModel.SecurityTokenService.X509EncryptingCredentials proofKeyEncryptingCredentials)
		{
			this.m_ProofKeyEncryptingCredentials = proofKeyEncryptingCredentials;
		}

		// Token: 0x1700541E RID: 21534
		// (get) Token: 0x06011303 RID: 70403 RVA: 0x006AA8F6 File Offset: 0x006A8AF6
		public override Type TokenType
		{
			get
			{
				return typeof(SPIdentityProofToken);
			}
		}

		// Token: 0x1700541F RID: 21535
		// (get) Token: 0x06011304 RID: 70404 RVA: 0x006AA902 File Offset: 0x006A8B02
		public override bool CanWriteToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005420 RID: 21536
		// (get) Token: 0x06011305 RID: 70405 RVA: 0x006AA905 File Offset: 0x006A8B05
		public override bool CanValidateToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06011306 RID: 70406 RVA: 0x006AA908 File Offset: 0x006A8B08
		internal void SetCreateSecurityTokenHandlerCollectionCallback(CreateSecurityTokenHandlerCollection callback)
		{
			this.m_CreateSecurityTokenHandlerCollectionCallback = callback;
		}

		// Token: 0x06011307 RID: 70407 RVA: 0x006AA911 File Offset: 0x006A8B11
		public override bool CanReadToken(XmlReader reader)
		{
			return reader.IsStartElement("BinarySecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd") && reader.GetAttribute("ValueType", null) == "http://oauth.net/grant_type/jwt/1.0/identityAndProof";
		}

		// Token: 0x06011308 RID: 70408 RVA: 0x006AA940 File Offset: 0x006A8B40
		public override void WriteToken(XmlWriter writer, SecurityToken token)
		{
			SPIdentityProofToken spidentityProofToken = token as SPIdentityProofToken;
			if (spidentityProofToken == null)
			{
				base.WriteToken(writer, token);
				return;
			}
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			writer.WriteStartElement("wsse", "BinarySecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			if (token.Id != null)
			{
				writer.WriteAttributeString("wsu", "Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd", token.Id);
			}
			writer.WriteAttributeString("ValueType", null, "http://oauth.net/grant_type/jwt/1.0/identityAndProof");
			writer.WriteAttributeString("EncodingType", null, "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary");
			writer.WriteStartElement("identity", "BinarySecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			if (base.ContainingCollection != null)
			{
				base.ContainingCollection.WriteToken(writer, spidentityProofToken.IdentityToken);
			}
			writer.WriteEndElement();
			writer.WriteStartElement("proof", "BinarySecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
			if (base.ContainingCollection != null)
			{
				base.ContainingCollection.WriteToken(writer, spidentityProofToken.ProofToken);
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
		}

		// Token: 0x06011309 RID: 70409 RVA: 0x006AAA38 File Offset: 0x006A8C38
		public override SecurityToken ReadToken(XmlReader reader)
		{
			SecurityToken securityToken = null;
			SecurityToken securityToken2 = null;
			string text = "";
			string text2 = "";
			reader.MoveToContent();
			using (XmlDictionaryReader xmlDictionaryReader = XmlDictionaryReader.CreateDictionaryReader(reader))
			{
				string attribute = xmlDictionaryReader.GetAttribute("EncodingType", null);
				string text3;
				if ((text3 = attribute) != null && !(text3 == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary"))
				{
					ULS.SendTraceTag(3536855U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Token has an unsupported encoding type. Found: '{0}', Expected: '{1}'", new object[] { attribute, "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary" });
					throw new XmlException(string.Format(CultureInfo.InvariantCulture, "Unsupported encoding type: {0}", new object[] { attribute }));
				}
				bool flag = false;
				bool flag2 = false;
				while (!flag || !flag2)
				{
					if (!xmlDictionaryReader.Read())
					{
						break;
					}
					if (!flag && reader.Prefix == "identity")
					{
						xmlDictionaryReader.Read();
						text = xmlDictionaryReader.ReadOuterXml();
						flag = true;
					}
					else if (!flag2 && reader.Prefix == "proof")
					{
						xmlDictionaryReader.Read();
						text2 = xmlDictionaryReader.ReadOuterXml();
						flag2 = true;
					}
				}
			}
			if (string.IsNullOrWhiteSpace(text2) || string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(3536856U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Couldn't find a proof and identity tokens in input. ProofTokenXml: '{0}', IdentityTokenXml: '{1}'", new object[] { text2, text });
				throw new XmlException(string.Format(CultureInfo.InvariantCulture, "Couldn't find required tokens.", new object[0]));
			}
			try
			{
				using (XmlReader xmlReader = XmlReader.Create(new StringReader(text2)))
				{
					securityToken2 = this.OnReadToken(xmlReader);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3536857U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Proof token couldn't be read properly. ProofTokenXml: '{0}'. Exception: {1}", new object[]
				{
					text2,
					ex.ToString()
				});
				throw;
			}
			try
			{
				using (XmlReader xmlReader2 = XmlReader.Create(new StringReader(text)))
				{
					securityToken = this.OnReadToken(xmlReader2, securityToken2);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(3536858U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Identity token couldn't be read properly. IdentityTokenXml: '{0}'. Exception: {1}", new object[]
				{
					text,
					ex2.ToString()
				});
				throw;
			}
			return new SPIdentityProofToken(securityToken, securityToken2);
		}

		// Token: 0x0601130A RID: 70410 RVA: 0x006AACAC File Offset: 0x006A8EAC
		protected virtual SecurityToken OnReadToken(XmlReader reader, SecurityToken proofToken)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (proofToken == null)
			{
				throw new ArgumentNullException("proofToken");
			}
			Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection securityTokenHandlerCollection = this.CreateSecurityTokenHandlerCollectionWithProofToken(proofToken);
			ULS.SendTraceTag(3536859U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityProofTokenHandler: Created a security token handler collection of '{0}' handlers.", new object[] { securityTokenHandlerCollection.Count });
			return securityTokenHandlerCollection.ReadToken(reader);
		}

		// Token: 0x0601130B RID: 70411 RVA: 0x006AAD10 File Offset: 0x006A8F10
		private Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection CreateSecurityTokenHandlerCollectionWithProofToken(SecurityToken proofToken)
		{
			if (proofToken == null)
			{
				throw new ArgumentNullException("proofToken");
			}
			IEnumerable<Microsoft.IdentityModel.Tokens.SecurityTokenHandler> enumerable = this.OnCreateSecurityTokenCollection();
			Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection securityTokenHandlerCollection = new Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection();
			foreach (Microsoft.IdentityModel.Tokens.SecurityTokenHandler securityTokenHandler in enumerable)
			{
				securityTokenHandlerCollection.AddOrReplace(securityTokenHandler);
			}
			IClaimsIdentity firstIdentity = this.GetFirstIdentity(proofToken);
			if (firstIdentity != null)
			{
				byte[] array = this.ExtractProofKey(firstIdentity);
				if (array != null)
				{
					securityTokenHandlerCollection.Configuration.AudienceRestriction = new Microsoft.IdentityModel.Tokens.AudienceRestriction(AudienceUriMode.Never);
					securityTokenHandlerCollection.Configuration.IssuerNameRegistry = this.CreateIssuerNameRegistry(array, firstIdentity);
					securityTokenHandlerCollection.Configuration.IssuerTokenResolver = this.CreateIssuerTokenResolver(array);
					using (IEnumerator<Microsoft.IdentityModel.Tokens.SecurityTokenHandler> enumerator2 = securityTokenHandlerCollection.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Microsoft.IdentityModel.Tokens.SecurityTokenHandler securityTokenHandler2 = enumerator2.Current;
							securityTokenHandler2.Configuration = securityTokenHandlerCollection.Configuration;
						}
						return securityTokenHandlerCollection;
					}
				}
				ULS.SendTraceTag(3536860U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIdentityProofTokenHandler: Couldn't extract proof key from proof token. Building a standard security token collection");
			}
			else
			{
				ULS.SendTraceTag(3536861U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIdentityProofTokenHandler: Couldn't build proof token IClaimsIdentity. Building a standard security token collection");
			}
			return securityTokenHandlerCollection;
		}

		// Token: 0x0601130C RID: 70412 RVA: 0x006AAE40 File Offset: 0x006A9040
		private Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection CreateSecurityTokenHandlerCollectionForProofToken()
		{
			IEnumerable<Microsoft.IdentityModel.Tokens.SecurityTokenHandler> enumerable = this.OnCreateSecurityTokenCollection();
			Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection securityTokenHandlerCollection = new Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection();
			foreach (Microsoft.IdentityModel.Tokens.SecurityTokenHandler securityTokenHandler in enumerable)
			{
				securityTokenHandlerCollection.AddOrReplace(securityTokenHandler);
			}
			securityTokenHandlerCollection.Configuration.AudienceRestriction = new Microsoft.IdentityModel.Tokens.AudienceRestriction(AudienceUriMode.Never);
			if (base.Configuration != null)
			{
				securityTokenHandlerCollection.Configuration.IssuerNameRegistry = base.Configuration.IssuerNameRegistry;
				securityTokenHandlerCollection.Configuration.IssuerTokenResolver = base.Configuration.IssuerTokenResolver;
			}
			foreach (Microsoft.IdentityModel.Tokens.SecurityTokenHandler securityTokenHandler2 in securityTokenHandlerCollection)
			{
				securityTokenHandler2.Configuration = securityTokenHandlerCollection.Configuration;
			}
			return securityTokenHandlerCollection;
		}

		// Token: 0x0601130D RID: 70413 RVA: 0x006AAF24 File Offset: 0x006A9124
		private Microsoft.IdentityModel.Tokens.IssuerNameRegistry CreateIssuerNameRegistry(byte[] symmetricKey, IClaimsIdentity proofTokenIdentity)
		{
			SymmetricKeyIssuerNameRegistry symmetricKeyIssuerNameRegistry = new SymmetricKeyIssuerNameRegistry();
			symmetricKeyIssuerNameRegistry.AddTrustedIssuer(symmetricKey, proofTokenIdentity.GetUniqueIssuerName());
			return symmetricKeyIssuerNameRegistry;
		}

		// Token: 0x0601130E RID: 70414 RVA: 0x006AAF48 File Offset: 0x006A9148
		protected virtual IEnumerable<Microsoft.IdentityModel.Tokens.SecurityTokenHandler> OnCreateSecurityTokenCollection()
		{
			IEnumerable<Microsoft.IdentityModel.Tokens.SecurityTokenHandler> enumerable;
			if (this.m_CreateSecurityTokenHandlerCollectionCallback != null)
			{
				enumerable = this.m_CreateSecurityTokenHandlerCollectionCallback();
				if (enumerable == null)
				{
					ULS.SendTraceTag(3536862U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Couldn't create a security token handler collection");
					throw new InvalidOperationException("Couldn't create a security token handler collection");
				}
				if (!ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
				{
					return enumerable;
				}
				using (IEnumerator<Microsoft.IdentityModel.Tokens.SecurityTokenHandler> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Microsoft.IdentityModel.Tokens.SecurityTokenHandler securityTokenHandler = enumerator.Current;
						ULS.SendTraceTag(3536863U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityProofTokenHandler: Added handler '{0}' to collection.", new object[] { securityTokenHandler });
					}
					return enumerable;
				}
			}
			enumerable = new List<Microsoft.IdentityModel.Tokens.SecurityTokenHandler>
			{
				new JsonWebSecurityTokenHandler()
			};
			ULS.SendTraceTag(3536864U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityProofTokenHandler: Created default security token handler collection with JsonWebSecurityTokenHandler");
			return enumerable;
		}

		// Token: 0x0601130F RID: 70415 RVA: 0x006AB024 File Offset: 0x006A9224
		protected virtual SecurityTokenResolver CreateIssuerTokenResolver(byte[] symmetricKey)
		{
			if (symmetricKey == null)
			{
				throw new ArgumentNullException("symmetricKey");
			}
			return SPSymmetricKeyIssuerTokenResolver.Create(new BinarySecretSecurityToken(symmetricKey));
		}

		// Token: 0x06011310 RID: 70416 RVA: 0x006AB040 File Offset: 0x006A9240
		private IClaimsIdentity GetFirstIdentity(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			IClaimsIdentity claimsIdentity = null;
			ClaimsIdentityCollection claimsIdentityCollection = this.ValidateToken(token);
			if (claimsIdentityCollection != null && claimsIdentityCollection.Count > 0)
			{
				claimsIdentity = claimsIdentityCollection[0];
			}
			return claimsIdentity;
		}

		// Token: 0x06011311 RID: 70417 RVA: 0x006AB07C File Offset: 0x006A927C
		protected virtual byte[] ExtractProofKey(IClaimsIdentity identity)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			byte[] array = null;
			Claim singleClaim = identity.Claims.GetSingleClaim("prf");
			if (singleClaim != null)
			{
				ULS.SendTraceTag(3536865U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityProofTokenHandler: Found Proof Key claim");
				array = SPApplicationSecurityTokenServiceClient.DecryptProofKeyClaimValue(singleClaim.Value);
			}
			else
			{
				ULS.SendTraceTag(3536866U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Couldn't find proof key claim in token.");
			}
			return array;
		}

		// Token: 0x06011312 RID: 70418 RVA: 0x006AB0E8 File Offset: 0x006A92E8
		public override ClaimsIdentityCollection ValidateToken(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (base.ContainingCollection == null)
			{
				throw new InvalidOperationException("Can't valiate tokens");
			}
			ClaimsIdentityCollection claimsIdentityCollection = null;
			SPIdentityProofToken spidentityProofToken = token as SPIdentityProofToken;
			if (spidentityProofToken == null)
			{
				claimsIdentityCollection = this.ValidateTokenBase(token);
			}
			else
			{
				if (spidentityProofToken.IdentityToken == null)
				{
					ULS.SendTraceTag(3536867U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "SPIdentityProofTokenHandler: IdentityToken in IdentityProofToken is null.");
					throw new ArgumentException(null, "token");
				}
				if (spidentityProofToken.ProofToken == null)
				{
					ULS.SendTraceTag(3536896U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "SPIdentityProofTokenHandler: ProofToken in IdentityProofToken is null.");
					throw new ArgumentException(null, "token");
				}
				Microsoft.IdentityModel.Tokens.SecurityTokenHandlerCollection securityTokenHandlerCollection = this.CreateSecurityTokenHandlerCollectionForProofToken();
				securityTokenHandlerCollection.ValidateToken(spidentityProofToken.ProofToken);
				securityTokenHandlerCollection = this.CreateSecurityTokenHandlerCollectionWithProofToken(spidentityProofToken.ProofToken);
				claimsIdentityCollection = securityTokenHandlerCollection.ValidateToken(spidentityProofToken.IdentityToken);
				foreach (IClaimsIdentity claimsIdentity in claimsIdentityCollection)
				{
					this.SetBootstrapToken(claimsIdentity, token);
				}
			}
			return claimsIdentityCollection;
		}

		// Token: 0x06011313 RID: 70419 RVA: 0x006AB1F4 File Offset: 0x006A93F4
		private ClaimsIdentityCollection ValidateTokenBase(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			ClaimsIdentityCollection claimsIdentityCollection;
			if (base.ContainingCollection != null)
			{
				claimsIdentityCollection = base.ContainingCollection.ValidateToken(token);
			}
			else
			{
				claimsIdentityCollection = base.ValidateToken(token);
			}
			return claimsIdentityCollection;
		}

		// Token: 0x06011314 RID: 70420 RVA: 0x006AB231 File Offset: 0x006A9431
		private void SetBootstrapToken(IClaimsIdentity identity, SecurityToken token)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			identity.BootstrapToken = token;
			if (identity.Actor != null)
			{
				this.SetBootstrapToken(identity.Actor, token);
			}
		}

		// Token: 0x06011315 RID: 70421 RVA: 0x006AB26C File Offset: 0x006A946C
		internal virtual byte[] DecryptProofKeyClaimValue(string proofKey)
		{
			if (string.IsNullOrWhiteSpace(proofKey))
			{
				throw new ArgumentNullException("proofKey");
			}
			if (this.m_ProofKeyEncryptingCredentials == null)
			{
				throw new InvalidOperationException("No Encrypting Credentials available.");
			}
			SPSymmetricKeyClaim spsymmetricKeyClaim = SPSymmetricKeyClaim.Decrypt(proofKey, this.m_ProofKeyEncryptingCredentials);
			return spsymmetricKeyClaim.SymmetricKey;
		}

		// Token: 0x06011316 RID: 70422 RVA: 0x006AB2B4 File Offset: 0x006A94B4
		protected virtual SecurityToken OnReadToken(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			SecurityToken securityToken = null;
			if (base.ContainingCollection != null)
			{
				securityToken = base.ContainingCollection.ReadToken(reader);
			}
			else if (this.CanReadToken(reader))
			{
				securityToken = this.ReadToken(reader);
			}
			return securityToken;
		}

		// Token: 0x06011317 RID: 70423 RVA: 0x006AB2FC File Offset: 0x006A94FC
		public override string[] GetTokenTypeIdentifiers()
		{
			return new string[] { "http://oauth.net/grant_type/jwt/1.0/identityAndProof" };
		}

		// Token: 0x0400B68D RID: 46733
		private const string TokenTypeIdentifier = "http://oauth.net/grant_type/jwt/1.0/identityAndProof";

		// Token: 0x0400B68E RID: 46734
		private const string BinaryTokenNamespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd";

		// Token: 0x0400B68F RID: 46735
		private const string IdNamespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd";

		// Token: 0x0400B690 RID: 46736
		private const string EncodingType = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary";

		// Token: 0x0400B691 RID: 46737
		private const string BinarySecurityTokenLocalName = "BinarySecurityToken";

		// Token: 0x0400B692 RID: 46738
		private const string BinarySecurityTokenLocalNamePrefix = "wsse";

		// Token: 0x0400B693 RID: 46739
		private const string IdLocalName = "Id";

		// Token: 0x0400B694 RID: 46740
		private const string IdLocalNamePrefix = "wsu";

		// Token: 0x0400B695 RID: 46741
		private const string ValueTypeAttributeName = "ValueType";

		// Token: 0x0400B696 RID: 46742
		private const string EncodingTypeLocalName = "EncodingType";

		// Token: 0x0400B697 RID: 46743
		private const string IdentityTokenLocalName = "identity";

		// Token: 0x0400B698 RID: 46744
		private const string ProofTokenLocalName = "proof";

		// Token: 0x0400B699 RID: 46745
		private Microsoft.IdentityModel.SecurityTokenService.X509EncryptingCredentials m_ProofKeyEncryptingCredentials;

		// Token: 0x0400B69A RID: 46746
		private CreateSecurityTokenHandlerCollection m_CreateSecurityTokenHandlerCollectionCallback;
	}
}
