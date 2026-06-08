using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x0200361A RID: 13850
	internal sealed class ServerCertificateValidator
	{
		// Token: 0x06020364 RID: 131940 RVA: 0x00B29BF7 File Offset: 0x00B27DF7
		private ServerCertificateValidator()
		{
		}

		// Token: 0x1700A4F5 RID: 42229
		// (get) Token: 0x06020365 RID: 131941 RVA: 0x00B29C18 File Offset: 0x00B27E18
		public static ServerCertificateValidator Instance
		{
			get
			{
				if (ServerCertificateValidator.instance == null)
				{
					lock (ServerCertificateValidator.syncRoot)
					{
						if (ServerCertificateValidator.instance == null)
						{
							ServerCertificateValidator.instance = new ServerCertificateValidator();
						}
					}
				}
				return ServerCertificateValidator.instance;
			}
		}

		// Token: 0x06020366 RID: 131942 RVA: 0x00B29C70 File Offset: 0x00B27E70
		public void AddIgnore(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			this.rwLock.AcquireReaderLock(300000);
			try
			{
				if (!this.ignoreList.ContainsKey(uri.Host))
				{
					LockCookie lockCookie = this.rwLock.UpgradeToWriterLock(300000);
					try
					{
						ULS.SendTraceTag(1715039798U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Adding host '{0}' in ignore list for server certificate errors", new object[] { uri.Host });
						this.ignoreList[uri.Host] = uri.Host;
					}
					finally
					{
						this.rwLock.DowngradeFromWriterLock(ref lockCookie);
					}
				}
			}
			finally
			{
				this.rwLock.ReleaseReaderLock();
			}
		}

		// Token: 0x06020367 RID: 131943 RVA: 0x00B29D40 File Offset: 0x00B27F40
		private bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			if (sslPolicyErrors == SslPolicyErrors.None)
			{
				return true;
			}
			HttpWebRequest httpWebRequest = sender as HttpWebRequest;
			if (httpWebRequest != null)
			{
				this.rwLock.AcquireReaderLock(300000);
				try
				{
					bool flag = this.ignoreList.ContainsKey(httpWebRequest.Address.Host);
					ULS.SendTraceTag(1715039799U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Ignoring server certificate error from host '{0}' : {1}", new object[]
					{
						httpWebRequest.Address.Host,
						flag
					});
					return flag;
				}
				finally
				{
					this.rwLock.ReleaseReaderLock();
				}
				return false;
			}
			return false;
		}

		// Token: 0x0401A511 RID: 107793
		private const int LockTimeout = 300000;

		// Token: 0x0401A512 RID: 107794
		private static ServerCertificateValidator instance;

		// Token: 0x0401A513 RID: 107795
		private static object syncRoot = new object();

		// Token: 0x0401A514 RID: 107796
		private IDictionary<string, string> ignoreList = new Dictionary<string, string>();

		// Token: 0x0401A515 RID: 107797
		private ReaderWriterLock rwLock = new ReaderWriterLock();
	}
}
