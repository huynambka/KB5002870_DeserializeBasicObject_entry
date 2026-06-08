using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.WebServices.Authentication;

internal class DefaultEvoTokenValidIssuer : IEvoValidationParametersAccessor
{
	public const string AdminEndpointTemplate = "https://{0}-sa.{1}.sponlinesearch.com";

	public const string QueryEndpointTemplate = "https://{0}.{1}.sponlinesearch.com";

	private string trustedKeysUrl;

	private string farmLabel;

	private string trustedIssuer;

	public IEnumerable<X509SecurityToken> SigningTokens { get; private set; }

	public string AllowedAudience { get; private set; }

	public DefaultEvoTokenValidIssuer(string endpointUriTemplate)
	{
		SPFarm local = SPFarm.Local;
		farmLabel = ((SPPersistedObject)local).Properties["FarmLabel"] as string;
		Uri aadEndpoint = new Uri(local.InitializationSettings.GetValue<string>("ExternalService_EvoSTSMetadataServiceEndpointUri"));
		if (local.InitializationSettings.GetValue<string>("GridNetworkDataCenter").Equals("DevBox", StringComparison.InvariantCultureIgnoreCase))
		{
			AllowedAudience = "https://onebox.test.sponlinesearch.com";
		}
		else
		{
			if (string.IsNullOrEmpty(farmLabel))
			{
				farmLabel = string.Empty;
			}
			AllowedAudience = string.Format(CultureInfo.InvariantCulture, endpointUriTemplate, new object[2]
			{
				farmLabel.Replace("_FederatedSearch", "").Replace("_", ""),
				GetSubDomain(farmLabel)
			}).ToLowerInvariant();
		}
		ReadOpenIdConfiguration(aadEndpoint);
		SigningTokens = LoadSigningCertificates();
	}

	private string GetSubDomain(string farmlabel)
	{
		List<string> list = new List<string>();
		list.Add("edog");
		list.Add("pdt");
		List<string> source = list;
		if (source.Any((string label) => farmLabel.ToLowerInvariant().Contains(label)))
		{
			return "test";
		}
		return "prod";
	}

	private void ReadOpenIdConfiguration(Uri aadEndpoint)
	{
		try
		{
			using WebClient webClient = new WebClient();
			string text = webClient.DownloadString(aadEndpoint);
			if (text != null)
			{
				JObject val = JObject.Parse(text);
				trustedKeysUrl = val.GetValue("jwks_uri").ToObject<string>();
				trustedIssuer = val.GetValue("issuer").ToObject<string>();
				trustedIssuer = trustedIssuer.Replace("tenantid", "0");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35780125u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Chameleon: Can't obtain OAuth endpoint info: {0}", ex);
		}
	}

	private List<X509SecurityToken> LoadSigningCertificates()
	{
		using WebClient webClient = new WebClient();
		string metadata = webClient.DownloadString(trustedKeysUrl);
		return ParseJsonMetadata(metadata);
	}

	private static List<X509SecurityToken> ParseJsonMetadata(string metadata)
	{
		if (metadata == null)
		{
			throw new ArgumentNullException("metadata");
		}
		JObject val = JObject.Parse(metadata);
		List<X509SecurityToken> list = new List<X509SecurityToken>(2);
		foreach (JToken item2 in (IEnumerable<JToken>)val["keys"])
		{
			JToken val2 = item2[(object)"x5c"];
			foreach (JToken item3 in (IEnumerable<JToken>)val2)
			{
				byte[] rawData = item3.ToObject<byte[]>();
				try
				{
					X509Certificate2 certificate = new X509Certificate2(rawData);
					X509SecurityToken item = new X509SecurityToken(certificate);
					list.Add(item);
				}
				catch (CryptographicException)
				{
				}
			}
		}
		if (list.Count == 0)
		{
			throw new ArgumentException("Incomplete evo metadata document, require at least one asymmetric signing key.");
		}
		return list;
	}

	public string GetValidIssuer(string realm)
	{
		return string.Format(CultureInfo.InvariantCulture, trustedIssuer, new object[1] { realm });
	}

	public TokenValidationParameters GetValidationParameters()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		TokenValidationParameters val = new TokenValidationParameters();
		val.IssuerSigningTokens = SigningTokens;
		val.ValidateIssuer = true;
		val.ValidateIssuerSigningKey = true;
		val.ValidateActor = true;
		val.ValidAudience = AllowedAudience;
		return val;
	}
}
