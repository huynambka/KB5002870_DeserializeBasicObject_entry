using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Threading;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002F62 RID: 12130
	internal class WebRequestCreateFactory : IWebRequestCreate, IConnectionRedirectBlocker
	{
		// Token: 0x0601D68D RID: 120461 RVA: 0x00A1D6A8 File Offset: 0x00A1B8A8
		private WebRequestCreateFactory()
		{
			string[] array = new string[] { "http://", "https://" };
			foreach (string text in array)
			{
				bool flag = WebRequest.RegisterPrefix(text, this);
				ULS.SendTraceTag(0U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "WebRequest.RegisterPrefix - Prefix={0} Status={1}", new object[]
				{
					text,
					flag.ToString()
				}));
				if (!flag)
				{
					ULS.SendTraceTag(0U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Failed to register required prefix");
					throw new InvalidOperationException();
				}
			}
		}

		// Token: 0x17009790 RID: 38800
		// (get) Token: 0x0601D68E RID: 120462 RVA: 0x00A1D75F File Offset: 0x00A1B95F
		public static WebRequestCreateFactory Instance
		{
			get
			{
				return WebRequestCreateFactory.instance.Value;
			}
		}

		// Token: 0x0601D68F RID: 120463 RVA: 0x00A1D76C File Offset: 0x00A1B96C
		public void DisallowRedirect(Uri endPointUri)
		{
			string text = this.SanitizeUri(endPointUri);
			this.rwLock.EnterWriteLock();
			try
			{
				int num = 0;
				if (this.redirectDisabledUrls.ContainsKey(text))
				{
					num = this.redirectDisabledUrls[text];
				}
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "DisallowRedirect for {0}. ActiveDisallowRequests={1}", new object[]
				{
					text,
					num + 1
				});
				this.redirectDisabledUrls[text] = num + 1;
			}
			finally
			{
				this.rwLock.ExitWriteLock();
			}
		}

		// Token: 0x0601D690 RID: 120464 RVA: 0x00A1D800 File Offset: 0x00A1BA00
		public void AllowRedirect(Uri endPointUri)
		{
			string text = this.SanitizeUri(endPointUri);
			ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Allowing redirect for " + text);
			this.rwLock.EnterWriteLock();
			try
			{
				if (this.redirectDisabledUrls.ContainsKey(text))
				{
					int num = this.redirectDisabledUrls[text] - 1;
					ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Allowing redirect for {0}. ActiveDisallowRequests={1}", new object[] { text, num });
					if (num == 0)
					{
						this.redirectDisabledUrls.Remove(text);
					}
					else
					{
						this.redirectDisabledUrls[text] = num;
					}
				}
			}
			finally
			{
				this.rwLock.ExitWriteLock();
			}
		}

		// Token: 0x0601D691 RID: 120465 RVA: 0x00A1D8BC File Offset: 0x00A1BABC
		public WebRequest Create(Uri uri)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.CreateDefault(uri);
			string text = this.SanitizeUri(uri);
			this.rwLock.EnterReadLock();
			try
			{
				if (this.redirectDisabledUrls.ContainsKey(text))
				{
					httpWebRequest.AllowAutoRedirect = false;
				}
			}
			finally
			{
				this.rwLock.ExitReadLock();
			}
			return httpWebRequest;
		}

		// Token: 0x0601D692 RID: 120466 RVA: 0x00A1D91C File Offset: 0x00A1BB1C
		private string SanitizeUri(Uri uri)
		{
			return uri.OriginalString.TrimEnd(new char[] { '/' });
		}

		// Token: 0x04018A44 RID: 100932
		private static Lazy<WebRequestCreateFactory> instance = new Lazy<WebRequestCreateFactory>(() => new WebRequestCreateFactory());

		// Token: 0x04018A45 RID: 100933
		private IDictionary<string, int> redirectDisabledUrls = new Dictionary<string, int>();

		// Token: 0x04018A46 RID: 100934
		private readonly ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();
	}
}
