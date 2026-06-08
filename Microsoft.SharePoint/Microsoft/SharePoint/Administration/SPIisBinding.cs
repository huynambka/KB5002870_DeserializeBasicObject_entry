using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C6B RID: 3179
	internal sealed class SPIisBinding
	{
		// Token: 0x0600889B RID: 34971 RVA: 0x003C4DA8 File Offset: 0x003C2FA8
		private SPIisBinding(string protocol, string bindingInformation)
			: this(protocol, 0, bindingInformation, null, X509FindType.FindByThumbprint, null)
		{
		}

		// Token: 0x0600889C RID: 34972 RVA: 0x003C4DB6 File Offset: 0x003C2FB6
		private SPIisBinding(string protocol, int port, string bindingInformation)
			: this(protocol, port, bindingInformation, null, X509FindType.FindByThumbprint, null)
		{
		}

		// Token: 0x0600889D RID: 34973 RVA: 0x003C4DC4 File Offset: 0x003C2FC4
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
			this.m_Protocol = protocol;
			this.m_Port = port;
			this.m_BindingInformation = bindingInformation;
			this.m_CertificateStoreName = certificateStoreName;
			this.m_CertificateFindType = findType;
			this.m_CertificateFindValue = findValue;
		}

		// Token: 0x0600889E RID: 34974 RVA: 0x003C4E2C File Offset: 0x003C302C
		public static SPIisBinding CreateHttpBinding(int port)
		{
			SPIisBinding.ValidatePortArgument(port);
			string text = "*:" + port.ToString(CultureInfo.InvariantCulture) + ":";
			return new SPIisBinding(Uri.UriSchemeHttp, port, text);
		}

		// Token: 0x0600889F RID: 34975 RVA: 0x003C4E68 File Offset: 0x003C3068
		public static SPIisBinding CreateHttpsBinding(int port, string certificateStoreName, X509FindType certificateFindType, string certificateFindValue)
		{
			SPIisBinding.ValidatePortArgument(port);
			if (string.IsNullOrEmpty(certificateStoreName))
			{
				throw new ArgumentNullException("certificateStoreName");
			}
			string text = "*:" + port.ToString(CultureInfo.InvariantCulture) + ":";
			return new SPIisBinding(Uri.UriSchemeHttps, port, text, certificateStoreName, certificateFindType, certificateFindValue);
		}

		// Token: 0x060088A0 RID: 34976 RVA: 0x003C4EBC File Offset: 0x003C30BC
		public static SPIisBinding CreateNetTcpBinding(int port)
		{
			SPIisBinding.ValidatePortArgument(port);
			string text = port.ToString(CultureInfo.InvariantCulture) + ":*";
			return new SPIisBinding(Uri.UriSchemeNetTcp, port, text);
		}

		// Token: 0x060088A1 RID: 34977 RVA: 0x003C4EF2 File Offset: 0x003C30F2
		public static SPIisBinding CreateNetPipeBinding()
		{
			return new SPIisBinding(Uri.UriSchemeNetPipe, "*");
		}

		// Token: 0x170028DC RID: 10460
		// (get) Token: 0x060088A2 RID: 34978 RVA: 0x003C4F03 File Offset: 0x003C3103
		public string Protocol
		{
			get
			{
				return this.m_Protocol;
			}
		}

		// Token: 0x170028DD RID: 10461
		// (get) Token: 0x060088A3 RID: 34979 RVA: 0x003C4F0B File Offset: 0x003C310B
		public int Port
		{
			get
			{
				return this.m_Port;
			}
		}

		// Token: 0x170028DE RID: 10462
		// (get) Token: 0x060088A4 RID: 34980 RVA: 0x003C4F13 File Offset: 0x003C3113
		public string BindingInformation
		{
			get
			{
				return this.m_BindingInformation;
			}
		}

		// Token: 0x170028DF RID: 10463
		// (get) Token: 0x060088A5 RID: 34981 RVA: 0x003C4F1B File Offset: 0x003C311B
		public bool IsSecureBinding
		{
			get
			{
				return Uri.UriSchemeHttps == this.m_Protocol;
			}
		}

		// Token: 0x170028E0 RID: 10464
		// (get) Token: 0x060088A6 RID: 34982 RVA: 0x003C4F2D File Offset: 0x003C312D
		public bool IsIPBinding
		{
			get
			{
				return this.m_Port > 0;
			}
		}

		// Token: 0x170028E1 RID: 10465
		// (get) Token: 0x060088A7 RID: 34983 RVA: 0x003C4F38 File Offset: 0x003C3138
		public string CertificateStoreName
		{
			get
			{
				return this.m_CertificateStoreName;
			}
		}

		// Token: 0x170028E2 RID: 10466
		// (get) Token: 0x060088A8 RID: 34984 RVA: 0x003C4F40 File Offset: 0x003C3140
		public X509FindType CertificateFindType
		{
			get
			{
				return this.m_CertificateFindType;
			}
		}

		// Token: 0x170028E3 RID: 10467
		// (get) Token: 0x060088A9 RID: 34985 RVA: 0x003C4F48 File Offset: 0x003C3148
		public string CertificateFindValue
		{
			get
			{
				return this.m_CertificateFindValue;
			}
		}

		// Token: 0x060088AA RID: 34986 RVA: 0x003C4F50 File Offset: 0x003C3150
		internal byte[] GetCertificateHash()
		{
			if (this.m_CertificateFindValue == null)
			{
				return null;
			}
			byte[] array;
			if (this.m_CertificateFindType == X509FindType.FindByThumbprint)
			{
				array = HexStringConverter.ToByteArray(this.m_CertificateFindValue);
			}
			else
			{
				X509Certificate2 x509Certificate = null;
				try
				{
					x509Certificate = CertificateManager.GetCertificate(this.m_CertificateStoreName, StoreLocation.LocalMachine, this.m_CertificateFindType, this.m_CertificateFindValue);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1731343224U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Found more than one matching certificate. Location: {0} Store: '{1}', FindType: {2}, FindValue: '{3}'", new object[]
					{
						StoreLocation.LocalMachine,
						this.m_CertificateStoreName,
						this.m_CertificateFindType,
						this.m_CertificateFindValue
					});
					throw new ArgumentException(SPResource.GetString("Cert_CertificateFoundMultiple", new object[0]));
				}
				if (x509Certificate == null)
				{
					ULS.SendTraceTag(1731343225U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Certificate not found. Location: {0} Store: '{1}', FindType: {2}, FindValue: '{3}'", new object[]
					{
						StoreLocation.LocalMachine,
						this.m_CertificateStoreName,
						this.m_CertificateFindType,
						this.m_CertificateFindValue
					});
					throw new ArgumentException(SPResource.GetString("Cert_CertificateNotFound", new object[0]));
				}
				array = x509Certificate.GetCertHash();
				x509Certificate.Reset();
			}
			return array;
		}

		// Token: 0x060088AB RID: 34987 RVA: 0x003C5080 File Offset: 0x003C3280
		internal Uri GetEndpointUri(string hostName, string absolutePath)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.m_Protocol);
			stringBuilder.Append(Uri.SchemeDelimiter);
			stringBuilder.Append(hostName);
			if (this.m_Port > 0)
			{
				stringBuilder.Append(':');
				stringBuilder.Append(this.m_Port);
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

		// Token: 0x060088AC RID: 34988 RVA: 0x003C5100 File Offset: 0x003C3300
		private static void ValidatePortArgument(int port)
		{
			if (port < 0 || port > 65535)
			{
				throw new ArgumentOutOfRangeException("port");
			}
		}

		// Token: 0x060088AD RID: 34989 RVA: 0x003C511C File Offset: 0x003C331C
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
			this.m_Protocol = (string)array[0];
			this.m_BindingInformation = (string)array[1];
			this.m_CertificateStoreName = (string)array[2];
			this.m_CertificateFindType = (X509FindType)array[3];
			this.m_CertificateFindValue = (string)array[4];
			this.m_Port = (int)array[5];
		}

		// Token: 0x060088AE RID: 34990 RVA: 0x003C51AC File Offset: 0x003C33AC
		internal static object MarshalForAdminService(SPIisBinding toMarshal)
		{
			if (toMarshal == null)
			{
				return null;
			}
			return new object[] { toMarshal.m_Protocol, toMarshal.m_BindingInformation, toMarshal.m_CertificateStoreName, toMarshal.CertificateFindType, toMarshal.CertificateFindValue, toMarshal.m_Port };
		}

		// Token: 0x04004C94 RID: 19604
		private string m_Protocol;

		// Token: 0x04004C95 RID: 19605
		private int m_Port;

		// Token: 0x04004C96 RID: 19606
		private string m_BindingInformation;

		// Token: 0x04004C97 RID: 19607
		private string m_CertificateStoreName;

		// Token: 0x04004C98 RID: 19608
		private X509FindType m_CertificateFindType;

		// Token: 0x04004C99 RID: 19609
		private string m_CertificateFindValue;

		// Token: 0x02000C6C RID: 3180
		private enum MarshalIndex
		{
			// Token: 0x04004C9B RID: 19611
			Protocol,
			// Token: 0x04004C9C RID: 19612
			BindingInformation,
			// Token: 0x04004C9D RID: 19613
			CertificateStoreName,
			// Token: 0x04004C9E RID: 19614
			CertificateFindType,
			// Token: 0x04004C9F RID: 19615
			CertificateFindValue,
			// Token: 0x04004CA0 RID: 19616
			Port,
			// Token: 0x04004CA1 RID: 19617
			Length
		}
	}
}
