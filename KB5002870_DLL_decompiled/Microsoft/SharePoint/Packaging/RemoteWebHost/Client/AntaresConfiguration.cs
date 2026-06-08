using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class AntaresConfiguration
{
	public string SubDomain { get; private set; }

	public X509Certificate2 WebServiceCertificate { get; private set; }

	public string UserName { get; set; }

	public string Password { get; set; }

	public Uri WebServiceAddress { get; private set; }

	public string HostNameFormat { get; set; }

	public AntaresConfiguration(Uri serviceAddress, X509Certificate2 certificate, string hostNameFormat)
	{
		ValidateServiceAddress(serviceAddress);
		WebServiceAddress = serviceAddress;
		WebServiceCertificate = certificate;
		SubDomain = ExtractSubDomain(serviceAddress);
		HostNameFormat = hostNameFormat;
	}

	public AntaresConfiguration(Uri serviceAddress, string username, string password)
	{
		ValidateServiceAddress(serviceAddress);
		if (string.IsNullOrEmpty(username))
		{
			throw new ArgumentNullException("username");
		}
		if (string.IsNullOrEmpty(password))
		{
			throw new ArgumentNullException("password");
		}
		WebServiceAddress = serviceAddress;
		WebServiceCertificate = null;
		UserName = username;
		Password = password;
		SubDomain = ExtractSubDomain(serviceAddress);
	}

	private static string ExtractSubDomain(Uri serviceAddress)
	{
		UriBuilder uriBuilder = new UriBuilder(serviceAddress);
		string host = uriBuilder.Host;
		string[] array = host.Split(new char[1] { '.' }, 4);
		if (array.Length != 4)
		{
			throw new ArgumentException("serviceAddress should be of the format ApiName.qualifier.admin.subdomain", "serviceAddress");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
		{
			array[1],
			array[3]
		});
		ULS.SendTraceTag(2412939u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentConfiguration: Calculated sub domain as '{0}' from service address '{1}'", text, host);
		return text;
	}

	private static void ValidateServiceAddress(Uri serviceAddress)
	{
		if (serviceAddress == null || !serviceAddress.IsAbsoluteUri)
		{
			throw new ArgumentException("serviceAddress should be a non NULL absolute uri", "serviceAddress");
		}
		if (serviceAddress.Scheme != Uri.UriSchemeHttps)
		{
			throw new ArgumentException("serviceAddress should use the HTTPS scheme", "serviceAddress");
		}
	}
}
