using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

[DataContract(Name = "AuthenticationInformation", Namespace = "")]
internal class AadAuthParams
{
	private const string LocalSecurityConfigName = "ASAzureSecurityConfig.xml";

	private const string RemoteSecurityConfigUrl = "https://global.asazure.windows.net/ASAzureSecurityConfig.xml";

	private const string DefaultApplicationId = "cf710c6e-dfcc-4fa8-a093-d47294e44c66";

	private const string CommonTenant = "common";

	private string authority;

	private bool isCommonTenant;

	private static AadAuthParams[] _localSecurityAuthParams;

	private static AadAuthParams[] _remoteSecurityAuthParams;

	[DataMember(Name = "DomainPostfix", Order = 0)]
	public string DomainPostfix { get; set; }

	[DataMember(Name = "Authority", Order = 1)]
	public string Authority
	{
		get
		{
			return authority;
		}
		set
		{
			authority = value;
			ValidateAuthority(authority);
			string a = ExtractTenant(authority);
			isCommonTenant = string.Equals(a, "common", StringComparison.InvariantCultureIgnoreCase);
		}
	}

	[DataMember(Name = "ApplicationId", Order = 2)]
	public string ApplicationId { get; set; }

	internal bool IsCommonTenant => isCommonTenant;

	private static AadAuthParams[] LocalSecurityAuthParams => _localSecurityAuthParams ?? (_localSecurityAuthParams = ReadLocalSecurityAuthParams());

	private static AadAuthParams[] RemoteSecurityAuthParams => _remoteSecurityAuthParams ?? (_remoteSecurityAuthParams = ReadRemoteSecurityAuthParams());

	internal static bool IsSameInstance(string authority1, string authority2)
	{
		UriBuilder uriBuilder = new UriBuilder(authority1);
		uriBuilder.Path = "/";
		string a = uriBuilder.ToString();
		UriBuilder uriBuilder2 = new UriBuilder(authority2);
		uriBuilder2.Path = "/";
		string b = uriBuilder2.ToString();
		return string.Equals(a, b, StringComparison.InvariantCultureIgnoreCase);
	}

	public static AadAuthParams FindMatchingAuthParams(string identityProvider, Uri dataSourceUri)
	{
		AadAuthParams aadAuthParams = ExtractAuthParamsFromIdentityProvider(identityProvider);
		if (aadAuthParams != null)
		{
			return aadAuthParams;
		}
		aadAuthParams = FindAuthParams(dataSourceUri, LocalSecurityAuthParams);
		if (aadAuthParams != null)
		{
			return aadAuthParams;
		}
		aadAuthParams = FindAuthParams(dataSourceUri, RemoteSecurityAuthParams);
		if (aadAuthParams != null)
		{
			return aadAuthParams;
		}
		throw new ArgumentException(XmlaSR.Authentication_ClaimsToken_AuthorityNotFound);
	}

	private static AadAuthParams ExtractAuthParamsFromIdentityProvider(string identityProvider)
	{
		if (string.IsNullOrEmpty(identityProvider))
		{
			return null;
		}
		AadAuthParams aadAuthParams = new AadAuthParams();
		if (identityProvider.Contains(","))
		{
			string[] array = identityProvider.Split(',');
			aadAuthParams.Authority = array[0];
			aadAuthParams.ApplicationId = array[1];
			if (string.IsNullOrEmpty(aadAuthParams.ApplicationId))
			{
				aadAuthParams.ApplicationId = "cf710c6e-dfcc-4fa8-a093-d47294e44c66";
			}
		}
		else
		{
			aadAuthParams.Authority = identityProvider;
			aadAuthParams.ApplicationId = "cf710c6e-dfcc-4fa8-a093-d47294e44c66";
		}
		return aadAuthParams;
	}

	private static AadAuthParams FindAuthParams(Uri uri, AadAuthParams[] authParams)
	{
		string host = uri.Host;
		AadAuthParams aadAuthParams = null;
		foreach (AadAuthParams aadAuthParams2 in authParams)
		{
			if (host.EndsWith(aadAuthParams2.DomainPostfix, StringComparison.InvariantCultureIgnoreCase) && (aadAuthParams == null || aadAuthParams2.DomainPostfix.Length > aadAuthParams.DomainPostfix.Length))
			{
				aadAuthParams = aadAuthParams2;
			}
		}
		return aadAuthParams;
	}

	private static AadAuthParams[] ReadLocalSecurityAuthParams()
	{
		using Stream stream = GetResourceAsStream("ASAzureSecurityConfig.xml");
		return DeserializeAuthParams(stream);
	}

	private static AadAuthParams[] ReadRemoteSecurityAuthParams()
	{
		using WebClient webClient = new WebClient();
		try
		{
			byte[] buffer = webClient.DownloadData("https://global.asazure.windows.net/ASAzureSecurityConfig.xml");
			using MemoryStream stream = new MemoryStream(buffer);
			return DeserializeAuthParams(stream);
		}
		catch (WebException)
		{
			return new AadAuthParams[0];
		}
	}

	private static AadAuthParams[] DeserializeAuthParams(Stream stream)
	{
		using XmlDictionaryReader reader = XmlDictionaryReader.CreateTextReader(stream, new XmlDictionaryReaderQuotas());
		DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(AadAuthParams[]), "AuthenticationInformations", string.Empty);
		return (AadAuthParams[])dataContractSerializer.ReadObject(reader, verifyObjectName: true);
	}

	private static void ValidateAuthority(string authority)
	{
		if (!IsValidUrl(authority, out var uri) || string.IsNullOrEmpty(uri.AbsolutePath) || !uri.AbsolutePath.StartsWith("/") || uri.AbsolutePath.Length == 1)
		{
			throw new ArgumentException(XmlaSR.Authentication_ClaimsToken_IdentityProviderFormatInvalid);
		}
	}

	private static string ExtractTenant(string authority)
	{
		string text = new Uri(authority).AbsolutePath.Substring(1);
		int num = text.IndexOf("/");
		if (num != -1)
		{
			return text.Substring(0, num);
		}
		return text;
	}

	private static bool IsValidUrl(string address, out Uri uri)
	{
		if (Uri.TryCreate(address, UriKind.Absolute, out uri))
		{
			if (!(uri.Scheme == Uri.UriSchemeHttp))
			{
				return uri.Scheme == Uri.UriSchemeHttps;
			}
			return true;
		}
		return false;
	}

	private static Stream GetResourceAsStream(string resourceName)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
		string name = manifestResourceNames.FirstOrDefault((string rn) => rn.EndsWith(resourceName));
		return executingAssembly.GetManifestResourceStream(name);
	}
}
