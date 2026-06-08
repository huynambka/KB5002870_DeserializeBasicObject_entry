using System;
using System.Collections.Generic;
using System.IO;
using System.IdentityModel.Metadata;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.ServiceModel.Security;
using System.Text;
using System.Web.Script.Serialization;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal static class SPSecurityTokenServiceMetadataClient
{
	internal static SPSecurityTokenServiceMetadataDocument DownloadMetadata(Uri metadataEndpointUri)
	{
		if (null == metadataEndpointUri)
		{
			throw new ArgumentNullException("metadataEndpointUri");
		}
		ULS.SendTraceTag(1381261u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Attempting to download security token service json metadata from '{0}'.", metadataEndpointUri.ToString());
		SPSecurityTokenServiceMetadataDocument sPSecurityTokenServiceMetadataDocument = null;
		string text = null;
		try
		{
			using (WebClient webClient = new WebClient())
			{
				text = webClient.DownloadString(metadataEndpointUri.ToString());
			}
			sPSecurityTokenServiceMetadataDocument = Deserialize(text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1381262u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "An error occurred while downloading and parsing the json metadata document.  Exception: {0}", ex.ToString());
			throw;
		}
		if (sPSecurityTokenServiceMetadataDocument == null)
		{
			ULS.SendTraceTag(1381263u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The json metadata document could not be parsed.  Encoded body: {0}", (text != null) ? text : string.Empty);
			throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceMetadataDocumentCouldNotBeParsed"));
		}
		ULS.SendTraceTag(1381264u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "Security token service json metadata successfully downloaded from '{0}'.", metadataEndpointUri.ToString());
		return sPSecurityTokenServiceMetadataDocument;
	}

	private static SPSecurityTokenServiceMetadataDocument Deserialize(string encodedMetadataDocument)
	{
		SPSecurityTokenServiceMetadataDocument document = null;
		if (TryParseJsonMetadataDocument(encodedMetadataDocument, out document))
		{
			ULS.SendTraceTag(4478179u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Parsed metadata document as Json object.");
		}
		else if (TryParseOpenIdConnectDiscoveryMetadataDocument(encodedMetadataDocument, out document))
		{
			ULS.SendTraceTag(4478208u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Parsed metadata document as OpenId Connect Discovery Metadata.");
		}
		else
		{
			if (!TryParseWSFederationMetadataDocument(encodedMetadataDocument, out document))
			{
				ULS.SendTraceTag(4478210u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Couldn't parse metadata document.");
				throw new InvalidOperationException(SPResource.GetString("SecurityTokenServiceMetadataDocumentCouldNotBeParsed"));
			}
			ULS.SendTraceTag(4478209u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Parsed metadata document as WS Federation Metadata.");
		}
		return document;
	}

	private static bool TryParseOpenIdConnectDiscoveryMetadataDocument(string encodedMetadataDocument, out SPSecurityTokenServiceMetadataDocument document)
	{
		document = null;
		bool flag = false;
		SPOpenIdConnectDiscoveryMetadataDocument sPOpenIdConnectDiscoveryMetadataDocument = null;
		try
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPOpenIdConnectDiscoveryMetadataDocument));
			using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(encodedMetadataDocument));
			sPOpenIdConnectDiscoveryMetadataDocument = dataContractJsonSerializer.ReadObject(stream) as SPOpenIdConnectDiscoveryMetadataDocument;
			if (sPOpenIdConnectDiscoveryMetadataDocument != null)
			{
				flag = sPOpenIdConnectDiscoveryMetadataDocument.IsValid();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4478211u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Metadata couldn't be parsed as OpenId Connect Discovery Metadata Document. Exception: {0}", ex.ToString());
		}
		if (flag)
		{
			document = new SPSecurityTokenServiceMetadataDocument();
			document.Issuer = sPOpenIdConnectDiscoveryMetadataDocument.Issuer;
			document.AuthorizationUri = sPOpenIdConnectDiscoveryMetadataDocument.CreateAuthorizationEndPointUri();
			document.EndSessionUri = sPOpenIdConnectDiscoveryMetadataDocument.CreateEndSessionEndPointUri();
			document.TokenUri = sPOpenIdConnectDiscoveryMetadataDocument.CreateTokenEndPointUri();
			document.Keys = new List<SPSecurityTokenServiceMetadataKey>();
			SPJsonWebKeyMetadataDocument sPJsonWebKeyMetadataDocument = sPOpenIdConnectDiscoveryMetadataDocument.RetrieveKeys();
			if (sPJsonWebKeyMetadataDocument != null)
			{
				SPJsonWebKeyMetadata[] keys = sPJsonWebKeyMetadataDocument.Keys;
				foreach (SPJsonWebKeyMetadata sPJsonWebKeyMetadata in keys)
				{
					if (sPJsonWebKeyMetadata.ParseKeyUse() == SPJsonWebKeyUse.Signature && sPJsonWebKeyMetadata.ParseKeyType() == SPJsonWebKeyType.RSA && sPJsonWebKeyMetadata.X509CertificateChain != null && 0 < sPJsonWebKeyMetadata.X509CertificateChain.Length)
					{
						SPSecurityTokenServiceMetadataKeyValue sPSecurityTokenServiceMetadataKeyValue = new SPSecurityTokenServiceMetadataKeyValue();
						sPSecurityTokenServiceMetadataKeyValue.Type = "x509certificate";
						sPSecurityTokenServiceMetadataKeyValue.Value = sPJsonWebKeyMetadata.X509CertificateChain[0];
						SPSecurityTokenServiceMetadataKeyValue keyValue = sPSecurityTokenServiceMetadataKeyValue;
						SPSecurityTokenServiceMetadataKey sPSecurityTokenServiceMetadataKey = new SPSecurityTokenServiceMetadataKey();
						sPSecurityTokenServiceMetadataKey.Usage = SPSecurityTokenServiceMetadataKeyUsage.Signing.ToString();
						sPSecurityTokenServiceMetadataKey.KeyValue = keyValue;
						SPSecurityTokenServiceMetadataKey item = sPSecurityTokenServiceMetadataKey;
						document.Keys.Add(item);
					}
				}
			}
			flag = document.IsValid();
		}
		return flag;
	}

	private static bool TryParseWSFederationMetadataDocument(string encodedMetadataDocument, out SPSecurityTokenServiceMetadataDocument document)
	{
		document = null;
		bool result = false;
		try
		{
			using TextReader input = new StringReader(encodedMetadataDocument);
			using XmlReader reader = XmlReader.Create(input);
			MetadataSerializer metadataSerializer = new MetadataSerializer();
			metadataSerializer.CertificateValidationMode = X509CertificateValidationMode.None;
			MetadataSerializer metadataSerializer2 = metadataSerializer;
			EntityDescriptor entityDescriptor = metadataSerializer2.ReadMetadata(reader) as EntityDescriptor;
			SecurityTokenServiceDescriptor securityTokenServiceDescriptor = entityDescriptor.RoleDescriptors.OfType<SecurityTokenServiceDescriptor>().First();
			List<SPSecurityTokenServiceMetadataKey> list = new List<SPSecurityTokenServiceMetadataKey>();
			foreach (KeyDescriptor item2 in securityTokenServiceDescriptor.Keys.Where((KeyDescriptor k) => k.Use == KeyType.Signing))
			{
				foreach (SecurityKeyIdentifierClause item3 in item2.KeyInfo)
				{
					if (item3 is X509RawDataKeyIdentifierClause x509RawDataKeyIdentifierClause)
					{
						SPSecurityTokenServiceMetadataKeyValue sPSecurityTokenServiceMetadataKeyValue = new SPSecurityTokenServiceMetadataKeyValue();
						sPSecurityTokenServiceMetadataKeyValue.Type = "x509certificate";
						sPSecurityTokenServiceMetadataKeyValue.Value = Convert.ToBase64String(x509RawDataKeyIdentifierClause.GetX509RawData());
						SPSecurityTokenServiceMetadataKeyValue keyValue = sPSecurityTokenServiceMetadataKeyValue;
						SPSecurityTokenServiceMetadataKey sPSecurityTokenServiceMetadataKey = new SPSecurityTokenServiceMetadataKey();
						sPSecurityTokenServiceMetadataKey.Usage = SPSecurityTokenServiceMetadataKeyUsage.Signing.ToString();
						sPSecurityTokenServiceMetadataKey.KeyValue = keyValue;
						SPSecurityTokenServiceMetadataKey item = sPSecurityTokenServiceMetadataKey;
						list.Add(item);
					}
				}
			}
			document = new SPSecurityTokenServiceWSFederationMetadataDocument();
			document.Keys = list;
			document.ServiceName = entityDescriptor.EntityId.Id.ToString();
			result = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4478212u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Metadata couldn't be parsed as WS Federation Metadata. Exception: {0}", ex.ToString());
		}
		return result;
	}

	private static bool TryParseJsonMetadataDocument(string encodedMetadataDocument, out SPSecurityTokenServiceMetadataDocument document)
	{
		document = null;
		bool result = false;
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			document = javaScriptSerializer.Deserialize<SPSecurityTokenServiceMetadataDocument>(encodedMetadataDocument);
			result = document.IsValid();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4478213u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Metadata couldn't be parsed as JSON object. Exception: {0}", ex.ToString());
		}
		return result;
	}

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
			using MemoryStream memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, metadataDocument);
			return Encoding.UTF8.GetString(memoryStream.ToArray());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1381265u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "An error occurred while serializing the metadata document.  Exception: {0}", ex.ToString());
			throw;
		}
	}
}
