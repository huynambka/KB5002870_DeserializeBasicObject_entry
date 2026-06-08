using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.IdentityModel.Selectors;
using System.IdentityModel.Tokens;
using System.ServiceModel.Security.Tokens;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.IdentityModel.S2S.Tokens;
using Microsoft.IdentityModel.SecurityTokenService;
using Microsoft.IdentityModel.Tokens;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityServices;

namespace Microsoft.SharePoint.IdentityModel;

internal class SPIdentityProofTokenHandler : SecurityTokenHandler
{
	private const string TokenTypeIdentifier = "http://oauth.net/grant_type/jwt/1.0/identityAndProof";

	private const string BinaryTokenNamespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd";

	private const string IdNamespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd";

	private const string EncodingType = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary";

	private const string BinarySecurityTokenLocalName = "BinarySecurityToken";

	private const string BinarySecurityTokenLocalNamePrefix = "wsse";

	private const string IdLocalName = "Id";

	private const string IdLocalNamePrefix = "wsu";

	private const string ValueTypeAttributeName = "ValueType";

	private const string EncodingTypeLocalName = "EncodingType";

	private const string IdentityTokenLocalName = "identity";

	private const string ProofTokenLocalName = "proof";

	private X509EncryptingCredentials m_ProofKeyEncryptingCredentials;

	private CreateSecurityTokenHandlerCollection m_CreateSecurityTokenHandlerCollectionCallback;

	public override Type TokenType => typeof(SPIdentityProofToken);

	public override bool CanWriteToken => true;

	public override bool CanValidateToken => true;

	internal SPIdentityProofTokenHandler()
	{
	}

	public SPIdentityProofTokenHandler(X509EncryptingCredentials proofKeyEncryptingCredentials)
	{
		m_ProofKeyEncryptingCredentials = proofKeyEncryptingCredentials;
	}

	internal void SetCreateSecurityTokenHandlerCollectionCallback(CreateSecurityTokenHandlerCollection callback)
	{
		m_CreateSecurityTokenHandlerCollectionCallback = callback;
	}

	public override bool CanReadToken(XmlReader reader)
	{
		if (reader.IsStartElement("BinarySecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"))
		{
			return reader.GetAttribute("ValueType", null) == "http://oauth.net/grant_type/jwt/1.0/identityAndProof";
		}
		return false;
	}

	public override void WriteToken(XmlWriter writer, SecurityToken token)
	{
		if (!(token is SPIdentityProofToken sPIdentityProofToken))
		{
			((SecurityTokenHandler)this).WriteToken(writer, token);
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
		if (((SecurityTokenHandler)this).ContainingCollection != null)
		{
			((SecurityTokenHandler)this).ContainingCollection.WriteToken(writer, sPIdentityProofToken.IdentityToken);
		}
		writer.WriteEndElement();
		writer.WriteStartElement("proof", "BinarySecurityToken", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd");
		if (((SecurityTokenHandler)this).ContainingCollection != null)
		{
			((SecurityTokenHandler)this).ContainingCollection.WriteToken(writer, sPIdentityProofToken.ProofToken);
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public override SecurityToken ReadToken(XmlReader reader)
	{
		SecurityToken identityToken = null;
		SecurityToken proofToken = null;
		string text = "";
		string text2 = "";
		reader.MoveToContent();
		using (XmlDictionaryReader xmlDictionaryReader = XmlDictionaryReader.CreateDictionaryReader(reader))
		{
			string attribute = xmlDictionaryReader.GetAttribute("EncodingType", null);
			string text3;
			if ((text3 = attribute) != null && !(text3 == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary"))
			{
				ULS.SendTraceTag(3536855u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Token has an unsupported encoding type. Found: '{0}', Expected: '{1}'", attribute, "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-soap-message-security-1.0#Base64Binary");
				throw new XmlException(string.Format(CultureInfo.InvariantCulture, "Unsupported encoding type: {0}", new object[1] { attribute }));
			}
			bool flag = false;
			bool flag2 = false;
			while ((!flag || !flag2) && xmlDictionaryReader.Read())
			{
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
			ULS.SendTraceTag(3536856u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Couldn't find a proof and identity tokens in input. ProofTokenXml: '{0}', IdentityTokenXml: '{1}'", text2, text);
			throw new XmlException(string.Format(CultureInfo.InvariantCulture, "Couldn't find required tokens."));
		}
		try
		{
			using XmlReader reader2 = XmlReader.Create(new StringReader(text2));
			proofToken = OnReadToken(reader2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3536857u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Proof token couldn't be read properly. ProofTokenXml: '{0}'. Exception: {1}", text2, ex.ToString());
			throw;
		}
		try
		{
			using XmlReader reader3 = XmlReader.Create(new StringReader(text));
			identityToken = OnReadToken(reader3, proofToken);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3536858u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Identity token couldn't be read properly. IdentityTokenXml: '{0}'. Exception: {1}", text, ex2.ToString());
			throw;
		}
		return new SPIdentityProofToken(identityToken, proofToken);
	}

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
		SecurityTokenHandlerCollection val = CreateSecurityTokenHandlerCollectionWithProofToken(proofToken);
		ULS.SendTraceTag(3536859u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityProofTokenHandler: Created a security token handler collection of '{0}' handlers.", ((Collection<SecurityTokenHandler>)(object)val).Count);
		return val.ReadToken(reader);
	}

	private SecurityTokenHandlerCollection CreateSecurityTokenHandlerCollectionWithProofToken(SecurityToken proofToken)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		if (proofToken == null)
		{
			throw new ArgumentNullException("proofToken");
		}
		IEnumerable<SecurityTokenHandler> enumerable = OnCreateSecurityTokenCollection();
		SecurityTokenHandlerCollection val = new SecurityTokenHandlerCollection();
		foreach (SecurityTokenHandler item in enumerable)
		{
			val.AddOrReplace(item);
		}
		IClaimsIdentity firstIdentity = GetFirstIdentity(proofToken);
		if (firstIdentity != null)
		{
			byte[] array = ExtractProofKey(firstIdentity);
			if (array != null)
			{
				val.Configuration.AudienceRestriction = new AudienceRestriction(AudienceUriMode.Never);
				val.Configuration.IssuerNameRegistry = CreateIssuerNameRegistry(array, firstIdentity);
				val.Configuration.IssuerTokenResolver = CreateIssuerTokenResolver(array);
				foreach (SecurityTokenHandler item2 in (Collection<SecurityTokenHandler>)(object)val)
				{
					item2.Configuration = val.Configuration;
				}
			}
			else
			{
				ULS.SendTraceTag(3536860u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIdentityProofTokenHandler: Couldn't extract proof key from proof token. Building a standard security token collection");
			}
		}
		else
		{
			ULS.SendTraceTag(3536861u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPIdentityProofTokenHandler: Couldn't build proof token IClaimsIdentity. Building a standard security token collection");
		}
		return val;
	}

	private SecurityTokenHandlerCollection CreateSecurityTokenHandlerCollectionForProofToken()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		IEnumerable<SecurityTokenHandler> enumerable = OnCreateSecurityTokenCollection();
		SecurityTokenHandlerCollection val = new SecurityTokenHandlerCollection();
		foreach (SecurityTokenHandler item in enumerable)
		{
			val.AddOrReplace(item);
		}
		val.Configuration.AudienceRestriction = new AudienceRestriction(AudienceUriMode.Never);
		if (((SecurityTokenHandler)this).Configuration != null)
		{
			val.Configuration.IssuerNameRegistry = ((SecurityTokenHandler)this).Configuration.IssuerNameRegistry;
			val.Configuration.IssuerTokenResolver = ((SecurityTokenHandler)this).Configuration.IssuerTokenResolver;
		}
		foreach (SecurityTokenHandler item2 in (Collection<SecurityTokenHandler>)(object)val)
		{
			item2.Configuration = val.Configuration;
		}
		return val;
	}

	private IssuerNameRegistry CreateIssuerNameRegistry(byte[] symmetricKey, IClaimsIdentity proofTokenIdentity)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SymmetricKeyIssuerNameRegistry val = new SymmetricKeyIssuerNameRegistry();
		val.AddTrustedIssuer(symmetricKey, proofTokenIdentity.GetUniqueIssuerName());
		return (IssuerNameRegistry)(object)val;
	}

	protected virtual IEnumerable<SecurityTokenHandler> OnCreateSecurityTokenCollection()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		IEnumerable<SecurityTokenHandler> enumerable;
		if (m_CreateSecurityTokenHandlerCollectionCallback != null)
		{
			enumerable = m_CreateSecurityTokenHandlerCollectionCallback();
			if (enumerable == null)
			{
				ULS.SendTraceTag(3536862u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Couldn't create a security token handler collection");
				throw new InvalidOperationException("Couldn't create a security token handler collection");
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
			{
				foreach (SecurityTokenHandler item in enumerable)
				{
					ULS.SendTraceTag(3536863u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityProofTokenHandler: Added handler '{0}' to collection.", item);
				}
			}
		}
		else
		{
			List<SecurityTokenHandler> list = new List<SecurityTokenHandler>();
			list.Add((SecurityTokenHandler)new JsonWebSecurityTokenHandler());
			enumerable = list;
			ULS.SendTraceTag(3536864u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityProofTokenHandler: Created default security token handler collection with JsonWebSecurityTokenHandler");
		}
		return enumerable;
	}

	protected virtual SecurityTokenResolver CreateIssuerTokenResolver(byte[] symmetricKey)
	{
		if (symmetricKey == null)
		{
			throw new ArgumentNullException("symmetricKey");
		}
		return SPSymmetricKeyIssuerTokenResolver.Create(new BinarySecretSecurityToken(symmetricKey));
	}

	private IClaimsIdentity GetFirstIdentity(SecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		IClaimsIdentity result = null;
		ClaimsIdentityCollection val = ((SecurityTokenHandler)this).ValidateToken(token);
		if (val != null && val.Count > 0)
		{
			result = val[0];
		}
		return result;
	}

	protected virtual byte[] ExtractProofKey(IClaimsIdentity identity)
	{
		if (identity == null)
		{
			throw new ArgumentNullException("identity");
		}
		byte[] result = null;
		Claim singleClaim = identity.Claims.GetSingleClaim("prf");
		if (singleClaim != null)
		{
			ULS.SendTraceTag(3536865u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPIdentityProofTokenHandler: Found Proof Key claim");
			result = SPApplicationSecurityTokenServiceClient.DecryptProofKeyClaimValue(singleClaim.Value);
		}
		else
		{
			ULS.SendTraceTag(3536866u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "SPIdentityProofTokenHandler: Couldn't find proof key claim in token.");
		}
		return result;
	}

	public override ClaimsIdentityCollection ValidateToken(SecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		if (((SecurityTokenHandler)this).ContainingCollection == null)
		{
			throw new InvalidOperationException("Can't valiate tokens");
		}
		ClaimsIdentityCollection val = null;
		if (!(token is SPIdentityProofToken sPIdentityProofToken))
		{
			val = ValidateTokenBase(token);
		}
		else
		{
			if (sPIdentityProofToken.IdentityToken == null)
			{
				ULS.SendTraceTag(3536867u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "SPIdentityProofTokenHandler: IdentityToken in IdentityProofToken is null.");
				throw new ArgumentException(null, "token");
			}
			if (sPIdentityProofToken.ProofToken == null)
			{
				ULS.SendTraceTag(3536896u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "SPIdentityProofTokenHandler: ProofToken in IdentityProofToken is null.");
				throw new ArgumentException(null, "token");
			}
			SecurityTokenHandlerCollection val2 = CreateSecurityTokenHandlerCollectionForProofToken();
			val2.ValidateToken(sPIdentityProofToken.ProofToken);
			val2 = CreateSecurityTokenHandlerCollectionWithProofToken(sPIdentityProofToken.ProofToken);
			val = val2.ValidateToken(sPIdentityProofToken.IdentityToken);
			foreach (IClaimsIdentity item in val)
			{
				SetBootstrapToken(item, token);
			}
		}
		return val;
	}

	private ClaimsIdentityCollection ValidateTokenBase(SecurityToken token)
	{
		if (token == null)
		{
			throw new ArgumentNullException("token");
		}
		ClaimsIdentityCollection val = null;
		if (((SecurityTokenHandler)this).ContainingCollection != null)
		{
			return ((SecurityTokenHandler)this).ContainingCollection.ValidateToken(token);
		}
		return ((SecurityTokenHandler)this).ValidateToken(token);
	}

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
			SetBootstrapToken(identity.Actor, token);
		}
	}

	internal virtual byte[] DecryptProofKeyClaimValue(string proofKey)
	{
		if (string.IsNullOrWhiteSpace(proofKey))
		{
			throw new ArgumentNullException("proofKey");
		}
		if (m_ProofKeyEncryptingCredentials == null)
		{
			throw new InvalidOperationException("No Encrypting Credentials available.");
		}
		SPSymmetricKeyClaim sPSymmetricKeyClaim = SPSymmetricKeyClaim.Decrypt(proofKey, m_ProofKeyEncryptingCredentials);
		return sPSymmetricKeyClaim.SymmetricKey;
	}

	protected virtual SecurityToken OnReadToken(XmlReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		SecurityToken result = null;
		if (((SecurityTokenHandler)this).ContainingCollection != null)
		{
			result = ((SecurityTokenHandler)this).ContainingCollection.ReadToken(reader);
		}
		else if (((SecurityTokenHandler)this).CanReadToken(reader))
		{
			result = ((SecurityTokenHandler)this).ReadToken(reader);
		}
		return result;
	}

	public override string[] GetTokenTypeIdentifiers()
	{
		return new string[1] { "http://oauth.net/grant_type/jwt/1.0/identityAndProof" };
	}
}
