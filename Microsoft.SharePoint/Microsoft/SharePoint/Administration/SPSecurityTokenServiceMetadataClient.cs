using System;
using System.Collections.Generic;
using System.IdentityModel.Metadata;
using System.IdentityModel.Tokens;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.ServiceModel.Security;
using System.Text;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003A9 RID: 937
	internal static class SPSecurityTokenServiceMetadataClient
	{
		// Token: 0x06002CF9 RID: 11513 RVA: 0x001F1B20 File Offset: 0x001EFD20
		internal static SPSecurityTokenServiceMetadataDocument DownloadMetadata(Uri metadataEndpointUri)
		{
			if (null == metadataEndpointUri)
			{
				throw new ArgumentNullException("metadataEndpointUri");
			}
			ULS.SendTraceTag(1381261U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Attempting to download security token service json metadata from '{0}'.", new object[] { metadataEndpointUri.ToString() });
			SPSecurityTokenServiceMetadataDocument spsecurityTokenServiceMetadataDocument = null;
			string text = null;
			try
			{
				using (WebClient webClient = new WebClient())
				{
					text = webClient.DownloadString(metadataEndpointUri.ToString());
				}
				spsecurityTokenServiceMetadataDocument = SPSecurityTokenServiceMetadataClient.Deserialize(text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1381262U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "An error occurred while downloading and parsing the json metadata document.  Exception: {0}", new object[] { ex.ToString() });
				throw;
			}
			if (spsecurityTokenServiceMetadataDocument == null)
			{
				ULS.SendTraceTag(1381263U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The json metadata document could not be parsed.  Encoded body: {0}", new object[] { (text != null) ? text : string.Empty });
				throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceMetadataDocumentCouldNotBeParsed", new object[0]));
			}
			ULS.SendTraceTag(1381264U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Security token service json metadata successfully downloaded from '{0}'.", new object[] { metadataEndpointUri.ToString() });
			return spsecurityTokenServiceMetadataDocument;
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x001F1C54 File Offset: 0x001EFE54
		private static SPSecurityTokenServiceMetadataDocument Deserialize(string encodedMetadataDocument)
		{
			SPSecurityTokenServiceMetadataDocument spsecurityTokenServiceMetadataDocument = null;
			if (SPSecurityTokenServiceMetadataClient.TryParseJsonMetadataDocument(encodedMetadataDocument, out spsecurityTokenServiceMetadataDocument))
			{
				ULS.SendTraceTag(4478179U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Parsed metadata document as Json object.");
			}
			else if (SPSecurityTokenServiceMetadataClient.TryParseOpenIdConnectDiscoveryMetadataDocument(encodedMetadataDocument, out spsecurityTokenServiceMetadataDocument))
			{
				ULS.SendTraceTag(4478208U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Parsed metadata document as OpenId Connect Discovery Metadata.");
			}
			else
			{
				if (!SPSecurityTokenServiceMetadataClient.TryParseWSFederationMetadataDocument(encodedMetadataDocument, out spsecurityTokenServiceMetadataDocument))
				{
					ULS.SendTraceTag(4478210U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Couldn't parse metadata document.");
					throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceMetadataDocumentCouldNotBeParsed", new object[0]));
				}
				ULS.SendTraceTag(4478209U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Parsed metadata document as WS Federation Metadata.");
			}
			return spsecurityTokenServiceMetadataDocument;
		}

		// Token: 0x06002CFB RID: 11515 RVA: 0x001F1CF8 File Offset: 0x001EFEF8
		private static bool TryParseOpenIdConnectDiscoveryMetadataDocument(string encodedMetadataDocument, out SPSecurityTokenServiceMetadataDocument document)
		{
			document = null;
			bool flag = false;
			SPOpenIdConnectDiscoveryMetadataDocument spopenIdConnectDiscoveryMetadataDocument = null;
			try
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPOpenIdConnectDiscoveryMetadataDocument));
				using (MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(encodedMetadataDocument)))
				{
					spopenIdConnectDiscoveryMetadataDocument = dataContractJsonSerializer.ReadObject(memoryStream) as SPOpenIdConnectDiscoveryMetadataDocument;
					if (spopenIdConnectDiscoveryMetadataDocument != null)
					{
						flag = spopenIdConnectDiscoveryMetadataDocument.IsValid();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4478211U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Metadata couldn't be parsed as OpenId Connect Discovery Metadata Document. Exception: {0}", new object[] { ex.ToString() });
			}
			if (flag)
			{
				document = new SPSecurityTokenServiceMetadataDocument();
				document.Issuer = spopenIdConnectDiscoveryMetadataDocument.Issuer;
				document.AuthorizationUri = spopenIdConnectDiscoveryMetadataDocument.CreateAuthorizationEndPointUri();
				document.EndSessionUri = spopenIdConnectDiscoveryMetadataDocument.CreateEndSessionEndPointUri();
				document.TokenUri = spopenIdConnectDiscoveryMetadataDocument.CreateTokenEndPointUri();
				document.Keys = new List<SPSecurityTokenServiceMetadataKey>();
				SPJsonWebKeyMetadataDocument spjsonWebKeyMetadataDocument = spopenIdConnectDiscoveryMetadataDocument.RetrieveKeys();
				if (spjsonWebKeyMetadataDocument != null)
				{
					foreach (SPJsonWebKeyMetadata spjsonWebKeyMetadata in spjsonWebKeyMetadataDocument.Keys)
					{
						if (spjsonWebKeyMetadata.ParseKeyUse() == SPJsonWebKeyUse.Signature && spjsonWebKeyMetadata.ParseKeyType() == SPJsonWebKeyType.RSA && spjsonWebKeyMetadata.X509CertificateChain != null && 0 < spjsonWebKeyMetadata.X509CertificateChain.Length)
						{
							SPSecurityTokenServiceMetadataKeyValue spsecurityTokenServiceMetadataKeyValue = new SPSecurityTokenServiceMetadataKeyValue
							{
								Type = "x509certificate",
								Value = spjsonWebKeyMetadata.X509CertificateChain[0]
							};
							SPSecurityTokenServiceMetadataKey spsecurityTokenServiceMetadataKey = new SPSecurityTokenServiceMetadataKey
							{
								Usage = SPSecurityTokenServiceMetadataKeyUsage.Signing.ToString(),
								KeyValue = spsecurityTokenServiceMetadataKeyValue
							};
							document.Keys.Add(spsecurityTokenServiceMetadataKey);
						}
					}
				}
				flag = document.IsValid();
			}
			return flag;
		}

		// Token: 0x06002CFC RID: 11516 RVA: 0x001F1EBC File Offset: 0x001F00BC
		private static bool TryParseWSFederationMetadataDocument(string encodedMetadataDocument, out SPSecurityTokenServiceMetadataDocument document)
		{
			document = null;
			bool flag = false;
			try
			{
				using (TextReader textReader = new StringReader(encodedMetadataDocument))
				{
					using (XmlReader xmlReader = XmlReader.Create(textReader))
					{
						MetadataSerializer metadataSerializer = new MetadataSerializer
						{
							CertificateValidationMode = X509CertificateValidationMode.None
						};
						EntityDescriptor entityDescriptor = metadataSerializer.ReadMetadata(xmlReader) as EntityDescriptor;
						SecurityTokenServiceDescriptor securityTokenServiceDescriptor = entityDescriptor.RoleDescriptors.OfType<SecurityTokenServiceDescriptor>().First<SecurityTokenServiceDescriptor>();
						List<SPSecurityTokenServiceMetadataKey> list = new List<SPSecurityTokenServiceMetadataKey>();
						foreach (KeyDescriptor keyDescriptor in securityTokenServiceDescriptor.Keys.Where<KeyDescriptor>((KeyDescriptor k) => k.Use == KeyType.Signing))
						{
							foreach (SecurityKeyIdentifierClause securityKeyIdentifierClause in keyDescriptor.KeyInfo)
							{
								X509RawDataKeyIdentifierClause x509RawDataKeyIdentifierClause = securityKeyIdentifierClause as X509RawDataKeyIdentifierClause;
								if (x509RawDataKeyIdentifierClause != null)
								{
									SPSecurityTokenServiceMetadataKeyValue spsecurityTokenServiceMetadataKeyValue = new SPSecurityTokenServiceMetadataKeyValue
									{
										Type = "x509certificate",
										Value = Convert.ToBase64String(x509RawDataKeyIdentifierClause.GetX509RawData())
									};
									SPSecurityTokenServiceMetadataKey spsecurityTokenServiceMetadataKey = new SPSecurityTokenServiceMetadataKey
									{
										Usage = SPSecurityTokenServiceMetadataKeyUsage.Signing.ToString(),
										KeyValue = spsecurityTokenServiceMetadataKeyValue
									};
									list.Add(spsecurityTokenServiceMetadataKey);
								}
							}
						}
						document = new SPSecurityTokenServiceWSFederationMetadataDocument();
						document.Keys = list;
						document.ServiceName = entityDescriptor.EntityId.Id.ToString();
						flag = true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4478212U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Metadata couldn't be parsed as WS Federation Metadata. Exception: {0}", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x06002CFD RID: 11517 RVA: 0x001F20F4 File Offset: 0x001F02F4
		private static bool TryParseJsonMetadataDocument(string encodedMetadataDocument, out SPSecurityTokenServiceMetadataDocument document)
		{
			document = null;
			bool flag = false;
			try
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				document = javaScriptSerializer.Deserialize<SPSecurityTokenServiceMetadataDocument>(encodedMetadataDocument);
				flag = document.IsValid();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4478213U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Metadata couldn't be parsed as JSON object. Exception: {0}", new object[] { ex.ToString() });
			}
			return flag;
		}

		// Token: 0x06002CFE RID: 11518 RVA: 0x001F215C File Offset: 0x001F035C
		internal static string Serialize(SPSecurityTokenServiceMetadataDocument metadataDocument)
		{
			if (metadataDocument == null)
			{
				throw new ArgumentNullException("metadataDocument");
			}
			string text = null;
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(metadataDocument.GetType());
			try
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					dataContractJsonSerializer.WriteObject(memoryStream, metadataDocument);
					text = Encoding.UTF8.GetString(memoryStream.ToArray());
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1381265U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "An error occurred while serializing the metadata document.  Exception: {0}", new object[] { ex.ToString() });
				throw;
			}
			return text;
		}
	}
}
