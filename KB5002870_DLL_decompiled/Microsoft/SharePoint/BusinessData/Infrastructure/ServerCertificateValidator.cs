using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal sealed class ServerCertificateValidator
{
	private const int LockTimeout = 300000;

	private static ServerCertificateValidator instance;

	private static object syncRoot = new object();

	private IDictionary<string, string> ignoreList = new Dictionary<string, string>();

	private ReaderWriterLock rwLock = new ReaderWriterLock();

	public static ServerCertificateValidator Instance
	{
		get
		{
			if (instance == null)
			{
				lock (syncRoot)
				{
					if (instance == null)
					{
						instance = new ServerCertificateValidator();
					}
				}
			}
			return instance;
		}
	}

	private ServerCertificateValidator()
	{
	}

	public void AddIgnore(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		rwLock.AcquireReaderLock(300000);
		try
		{
			if (!ignoreList.ContainsKey(uri.Host))
			{
				LockCookie lockCookie = rwLock.UpgradeToWriterLock(300000);
				try
				{
					ULS.SendTraceTag(1715039798u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Adding host '{0}' in ignore list for server certificate errors", uri.Host);
					ignoreList[uri.Host] = uri.Host;
					return;
				}
				finally
				{
					rwLock.DowngradeFromWriterLock(ref lockCookie);
				}
			}
		}
		finally
		{
			rwLock.ReleaseReaderLock();
		}
	}

	private bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		if (sslPolicyErrors == SslPolicyErrors.None)
		{
			return true;
		}
		if (sender is HttpWebRequest httpWebRequest)
		{
			rwLock.AcquireReaderLock(300000);
			try
			{
				bool flag = ignoreList.ContainsKey(httpWebRequest.Address.Host);
				ULS.SendTraceTag(1715039799u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Ignoring server certificate error from host '{0}' : {1}", httpWebRequest.Address.Host, flag);
				return flag;
			}
			finally
			{
				rwLock.ReleaseReaderLock();
			}
		}
		return false;
	}
}
