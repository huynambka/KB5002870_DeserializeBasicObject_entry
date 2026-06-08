using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Threading;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class WebRequestCreateFactory : IWebRequestCreate, IConnectionRedirectBlocker
{
	private static Lazy<WebRequestCreateFactory> instance = new Lazy<WebRequestCreateFactory>(() => new WebRequestCreateFactory());

	private IDictionary<string, int> redirectDisabledUrls = new Dictionary<string, int>();

	private readonly ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

	public static WebRequestCreateFactory Instance => instance.Value;

	private WebRequestCreateFactory()
	{
		string[] array = new string[2] { "http://", "https://" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			bool flag = WebRequest.RegisterPrefix(text, this);
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "WebRequest.RegisterPrefix - Prefix={0} Status={1}", new object[2]
			{
				text,
				flag.ToString()
			}));
			if (!flag)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Failed to register required prefix");
				throw new InvalidOperationException();
			}
		}
	}

	public void DisallowRedirect(Uri endPointUri)
	{
		string text = SanitizeUri(endPointUri);
		rwLock.EnterWriteLock();
		try
		{
			int num = 0;
			if (redirectDisabledUrls.ContainsKey(text))
			{
				num = redirectDisabledUrls[text];
			}
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "DisallowRedirect for {0}. ActiveDisallowRequests={1}", text, num + 1);
			redirectDisabledUrls[text] = num + 1;
		}
		finally
		{
			rwLock.ExitWriteLock();
		}
	}

	public void AllowRedirect(Uri endPointUri)
	{
		string text = SanitizeUri(endPointUri);
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Allowing redirect for " + text);
		rwLock.EnterWriteLock();
		try
		{
			if (redirectDisabledUrls.ContainsKey(text))
			{
				int num = redirectDisabledUrls[text] - 1;
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Allowing redirect for {0}. ActiveDisallowRequests={1}", text, num);
				if (num == 0)
				{
					redirectDisabledUrls.Remove(text);
				}
				else
				{
					redirectDisabledUrls[text] = num;
				}
			}
		}
		finally
		{
			rwLock.ExitWriteLock();
		}
	}

	public WebRequest Create(Uri uri)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.CreateDefault(uri);
		string key = SanitizeUri(uri);
		rwLock.EnterReadLock();
		try
		{
			if (redirectDisabledUrls.ContainsKey(key))
			{
				httpWebRequest.AllowAutoRedirect = false;
			}
		}
		finally
		{
			rwLock.ExitReadLock();
		}
		return httpWebRequest;
	}

	private string SanitizeUri(Uri uri)
	{
		return uri.OriginalString.TrimEnd('/');
	}
}
