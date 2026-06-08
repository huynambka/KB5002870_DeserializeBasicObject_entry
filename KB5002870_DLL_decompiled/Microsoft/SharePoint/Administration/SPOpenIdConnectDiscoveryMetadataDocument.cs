using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal class SPOpenIdConnectDiscoveryMetadataDocument
{
	private const string TenantIdWildCardPattern = "{tenantid}";

	private const string TrustedIssuerWildCardPattern = "*";

	private string m_Issuer;

	[DataMember(Name = "issuer", EmitDefaultValue = false)]
	public string Issuer
	{
		get
		{
			return m_Issuer;
		}
		set
		{
			m_Issuer = value;
			m_Issuer = m_Issuer.Replace("{tenantid}", "*");
		}
	}

	[DataMember(Name = "jwks_uri", EmitDefaultValue = false)]
	public string KeysUriString { get; set; }

	[DataMember(Name = "response_types_supported", EmitDefaultValue = false)]
	public string[] ResponseTypesSupported { get; set; }

	[DataMember(Name = "subject_types_supported", EmitDefaultValue = false)]
	public string[] SubjectTypesSupported { get; set; }

	[DataMember(Name = "id_token_signing_alg_values_supported", EmitDefaultValue = false)]
	public string[] IdTokenSigningAlgorithmsValuesSupported { get; set; }

	[DataMember(Name = "authorization_endpoint", EmitDefaultValue = false)]
	public string AuthorizationEndPoint { get; set; }

	[DataMember(Name = "token_endpoint", EmitDefaultValue = false)]
	public string TokenEndPoint { get; set; }

	[DataMember(Name = "end_session_endpoint", EmitDefaultValue = false)]
	public string EndSessionEndPoint { get; set; }

	private Uri CreateKeysUri()
	{
		Uri result = null;
		if (!Uri.TryCreate(KeysUriString, UriKind.Absolute, out result))
		{
			result = null;
		}
		return result;
	}

	public Uri CreateAuthorizationEndPointUri()
	{
		Uri result = null;
		if (!Uri.TryCreate(AuthorizationEndPoint, UriKind.Absolute, out result))
		{
			result = null;
		}
		return result;
	}

	public Uri CreateEndSessionEndPointUri()
	{
		Uri result = null;
		if (!Uri.TryCreate(EndSessionEndPoint, UriKind.Absolute, out result))
		{
			result = null;
		}
		return result;
	}

	public Uri CreateTokenEndPointUri()
	{
		Uri result = null;
		if (!Uri.TryCreate(TokenEndPoint, UriKind.Absolute, out result))
		{
			result = null;
		}
		return result;
	}

	public SPJsonWebKeyMetadataDocument RetrieveKeys()
	{
		SPJsonWebKeyMetadataDocument result = null;
		Uri uri = null;
		if (string.IsNullOrWhiteSpace(KeysUriString))
		{
			ULS.SendTraceTag(4478176u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOpenIdConnectDiscoveryMetadataDocument: There is no KeysUri defined on the document.");
		}
		else if (null != (uri = CreateKeysUri()))
		{
			ULS.SendTraceTag(4478177u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPOpenIdConnectDiscoveryMetadataDocument: Downloading keys from Uri:'{0}'.", uri);
			string text = null;
			using (WebClient webClient = new WebClient())
			{
				text = webClient.DownloadString(uri);
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(4478178u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "SPOpenIdConnectDiscoveryMetadataDocument: No contents retrieved from keys Uri:'{0}'.", uri);
			}
			else
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPJsonWebKeyMetadataDocument));
				using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(text));
				result = dataContractJsonSerializer.ReadObject(stream) as SPJsonWebKeyMetadataDocument;
			}
		}
		return result;
	}

	public bool IsValid()
	{
		bool result = true;
		Uri uri = CreateKeysUri();
		if (string.IsNullOrWhiteSpace(Issuer))
		{
			result = false;
		}
		else if (null == uri)
		{
			result = false;
		}
		else if (!uri.IsAbsoluteUri)
		{
			result = false;
		}
		return result;
	}
}
