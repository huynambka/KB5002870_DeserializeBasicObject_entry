using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000CDF RID: 3295
	internal class AntaresConfiguration
	{
		// Token: 0x06008D5D RID: 36189 RVA: 0x003E086D File Offset: 0x003DEA6D
		public AntaresConfiguration(Uri serviceAddress, X509Certificate2 certificate, string hostNameFormat)
		{
			AntaresConfiguration.ValidateServiceAddress(serviceAddress);
			this.WebServiceAddress = serviceAddress;
			this.WebServiceCertificate = certificate;
			this.SubDomain = AntaresConfiguration.ExtractSubDomain(serviceAddress);
			this.HostNameFormat = hostNameFormat;
		}

		// Token: 0x06008D5E RID: 36190 RVA: 0x003E089C File Offset: 0x003DEA9C
		public AntaresConfiguration(Uri serviceAddress, string username, string password)
		{
			AntaresConfiguration.ValidateServiceAddress(serviceAddress);
			if (string.IsNullOrEmpty(username))
			{
				throw new ArgumentNullException("username");
			}
			if (string.IsNullOrEmpty(password))
			{
				throw new ArgumentNullException("password");
			}
			this.WebServiceAddress = serviceAddress;
			this.WebServiceCertificate = null;
			this.UserName = username;
			this.Password = password;
			this.SubDomain = AntaresConfiguration.ExtractSubDomain(serviceAddress);
		}

		// Token: 0x17002A53 RID: 10835
		// (get) Token: 0x06008D5F RID: 36191 RVA: 0x003E0903 File Offset: 0x003DEB03
		// (set) Token: 0x06008D60 RID: 36192 RVA: 0x003E090B File Offset: 0x003DEB0B
		public string SubDomain { get; private set; }

		// Token: 0x17002A54 RID: 10836
		// (get) Token: 0x06008D61 RID: 36193 RVA: 0x003E0914 File Offset: 0x003DEB14
		// (set) Token: 0x06008D62 RID: 36194 RVA: 0x003E091C File Offset: 0x003DEB1C
		public X509Certificate2 WebServiceCertificate { get; private set; }

		// Token: 0x17002A55 RID: 10837
		// (get) Token: 0x06008D63 RID: 36195 RVA: 0x003E0925 File Offset: 0x003DEB25
		// (set) Token: 0x06008D64 RID: 36196 RVA: 0x003E092D File Offset: 0x003DEB2D
		public string UserName { get; set; }

		// Token: 0x17002A56 RID: 10838
		// (get) Token: 0x06008D65 RID: 36197 RVA: 0x003E0936 File Offset: 0x003DEB36
		// (set) Token: 0x06008D66 RID: 36198 RVA: 0x003E093E File Offset: 0x003DEB3E
		public string Password { get; set; }

		// Token: 0x17002A57 RID: 10839
		// (get) Token: 0x06008D67 RID: 36199 RVA: 0x003E0947 File Offset: 0x003DEB47
		// (set) Token: 0x06008D68 RID: 36200 RVA: 0x003E094F File Offset: 0x003DEB4F
		public Uri WebServiceAddress { get; private set; }

		// Token: 0x17002A58 RID: 10840
		// (get) Token: 0x06008D69 RID: 36201 RVA: 0x003E0958 File Offset: 0x003DEB58
		// (set) Token: 0x06008D6A RID: 36202 RVA: 0x003E0960 File Offset: 0x003DEB60
		public string HostNameFormat { get; set; }

		// Token: 0x06008D6B RID: 36203 RVA: 0x003E096C File Offset: 0x003DEB6C
		private static string ExtractSubDomain(Uri serviceAddress)
		{
			UriBuilder uriBuilder = new UriBuilder(serviceAddress);
			string host = uriBuilder.Host;
			string[] array = host.Split(new char[] { '.' }, 4);
			if (array.Length != 4)
			{
				throw new ArgumentException("serviceAddress should be of the format ApiName.qualifier.admin.subdomain", "serviceAddress");
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[]
			{
				array[1],
				array[3]
			});
			ULS.SendTraceTag(2412939U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "AntaresDeploymentConfiguration: Calculated sub domain as '{0}' from service address '{1}'", new object[] { text, host });
			return text;
		}

		// Token: 0x06008D6C RID: 36204 RVA: 0x003E0A08 File Offset: 0x003DEC08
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
}
