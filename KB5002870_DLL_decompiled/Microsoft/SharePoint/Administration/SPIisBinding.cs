using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPIisBinding
{
	private enum MarshalIndex
	{
		Protocol,
		BindingInformation,
		CertificateStoreName,
		CertificateFindType,
		CertificateFindValue,
		Port,
		Length
	}

	private string m_Protocol;

	private int m_Port;

	private string m_BindingInformation;

	private string m_CertificateStoreName;

	private X509FindType m_CertificateFindType;

	private string m_CertificateFindValue;

	public string Protocol => m_Protocol;

	public int Port => m_Port;

	public string BindingInformation => m_BindingInformation;

	public bool IsSecureBinding => Uri.UriSchemeHttps == m_Protocol;

	public bool IsIPBinding => m_Port > 0;

	public string CertificateStoreName => m_CertificateStoreName;

	public X509FindType CertificateFindType => m_CertificateFindType;

	public string CertificateFindValue => m_CertificateFindValue;

	private SPIisBinding(string protocol, string bindingInformation)
		: this(protocol, 0, bindingInformation, null, X509FindType.FindByThumbprint, null)
	{
	}

	private SPIisBinding(string protocol, int port, string bindingInformation)
		: this(protocol, port, bindingInformation, null, X509FindType.FindByThumbprint, null)
	{
	}

	private SPIisBinding(string protocol, int port, string bindingInformation, string certificateStoreName, X509FindType findType, string findValue)
	{
		if (string.IsNullOrEmpty(protocol))
		{
			throw new ArgumentNullException("protocol");
		}
		if (string.IsNullOrEmpty(bindingInformation))
		{
			throw new ArgumentNullException("bindingInformation");
		}
		m_Protocol = protocol;
		m_Port = port;
		m_BindingInformation = bindingInformation;
		m_CertificateStoreName = certificateStoreName;
		m_CertificateFindType = findType;
		m_CertificateFindValue = findValue;
	}

	public static SPIisBinding CreateHttpBinding(int port)
	{
		ValidatePortArgument(port);
		string bindingInformation = "*:" + port.ToString(CultureInfo.InvariantCulture) + ":";
		return new SPIisBinding(Uri.UriSchemeHttp, port, bindingInformation);
	}

	public static SPIisBinding CreateHttpsBinding(int port, string certificateStoreName, X509FindType certificateFindType, string certificateFindValue)
	{
		ValidatePortArgument(port);
		if (string.IsNullOrEmpty(certificateStoreName))
		{
			throw new ArgumentNullException("certificateStoreName");
		}
		string bindingInformation = "*:" + port.ToString(CultureInfo.InvariantCulture) + ":";
		return new SPIisBinding(Uri.UriSchemeHttps, port, bindingInformation, certificateStoreName, certificateFindType, certificateFindValue);
	}

	public static SPIisBinding CreateNetTcpBinding(int port)
	{
		ValidatePortArgument(port);
		string bindingInformation = port.ToString(CultureInfo.InvariantCulture) + ":*";
		return new SPIisBinding(Uri.UriSchemeNetTcp, port, bindingInformation);
	}

	public static SPIisBinding CreateNetPipeBinding()
	{
		return new SPIisBinding(Uri.UriSchemeNetPipe, "*");
	}

	internal byte[] GetCertificateHash()
	{
		if (m_CertificateFindValue == null)
		{
			return null;
		}
		byte[] array = null;
		if (m_CertificateFindType == X509FindType.FindByThumbprint)
		{
			array = HexStringConverter.ToByteArray(m_CertificateFindValue);
		}
		else
		{
			X509Certificate2 x509Certificate = null;
			try
			{
				x509Certificate = CertificateManager.GetCertificate(m_CertificateStoreName, StoreLocation.LocalMachine, m_CertificateFindType, m_CertificateFindValue);
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1731343224u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found more than one matching certificate. Location: {0} Store: '{1}', FindType: {2}, FindValue: '{3}'", StoreLocation.LocalMachine, m_CertificateStoreName, m_CertificateFindType, m_CertificateFindValue);
				throw new ArgumentException(SPResource.GetString("Cert_CertificateFoundMultiple"));
			}
			if (x509Certificate == null)
			{
				ULS.SendTraceTag(1731343225u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Certificate not found. Location: {0} Store: '{1}', FindType: {2}, FindValue: '{3}'", StoreLocation.LocalMachine, m_CertificateStoreName, m_CertificateFindType, m_CertificateFindValue);
				throw new ArgumentException(SPResource.GetString("Cert_CertificateNotFound"));
			}
			array = x509Certificate.GetCertHash();
			x509Certificate.Reset();
		}
		return array;
	}

	internal Uri GetEndpointUri(string hostName, string absolutePath)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(m_Protocol);
		stringBuilder.Append(Uri.SchemeDelimiter);
		stringBuilder.Append(hostName);
		if (m_Port > 0)
		{
			stringBuilder.Append(':');
			stringBuilder.Append(m_Port);
		}
		if (absolutePath == null || '/' != absolutePath[0])
		{
			stringBuilder.Append('/');
		}
		if (absolutePath != null)
		{
			stringBuilder.Append(absolutePath);
		}
		return new Uri(stringBuilder.ToString());
	}

	private static void ValidatePortArgument(int port)
	{
		if (port < 0 || port > 65535)
		{
			throw new ArgumentOutOfRangeException("port");
		}
	}

	internal SPIisBinding(object marshaledForAdminService)
	{
		if (marshaledForAdminService == null)
		{
			throw new ArgumentNullException("marshaledForAdminService");
		}
		object[] array = (object[])marshaledForAdminService;
		if (array == null || array.Length != 6)
		{
			throw new ArgumentOutOfRangeException("marshaledForAdminService");
		}
		m_Protocol = (string)array[0];
		m_BindingInformation = (string)array[1];
		m_CertificateStoreName = (string)array[2];
		m_CertificateFindType = (X509FindType)array[3];
		m_CertificateFindValue = (string)array[4];
		m_Port = (int)array[5];
	}

	internal static object MarshalForAdminService(SPIisBinding toMarshal)
	{
		if (toMarshal == null)
		{
			return null;
		}
		return new object[6] { toMarshal.m_Protocol, toMarshal.m_BindingInformation, toMarshal.m_CertificateStoreName, toMarshal.CertificateFindType, toMarshal.CertificateFindValue, toMarshal.m_Port };
	}
}
