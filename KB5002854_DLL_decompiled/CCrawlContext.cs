using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Server.Search.Connector;

public class CCrawlContext : IConnectionContext
{
	protected X509CertificateCollection certificates;

	protected CookieContainer cookies;

	protected string userName;

	protected string passWord;

	protected IntPtr impersonationToken;

	private Uri path;

	private string crawlTarget;

	private bool useSslWithCT;

	private bool useCTForIntranet;

	private AuthType authenticationType;

	private CrawlType crawlType;

	private CItemCache itemCache;

	private IProxyInfo proxyInfo;

	private uint crawlId;

	private string userAgent;

	public virtual string UserAgent => userAgent;

	public virtual uint CrawlId => crawlId;

	public virtual IProxyInfo ProxyInfo => proxyInfo;

	public virtual CrawlType CrawlType => crawlType;

	public virtual IntPtr ImpersonationToken => impersonationToken;

	public virtual X509CertificateCollection Certificates => certificates;

	public virtual CookieContainer Cookies => cookies;

	public virtual string Password => passWord;

	public virtual string UserName => userName;

	public virtual bool UseCTForIntranet
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return useCTForIntranet;
		}
	}

	public virtual bool UseSslWithCT
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return useSslWithCT;
		}
	}

	public virtual string CrawlTarget => crawlTarget;

	public virtual Uri Path => path;

	public virtual AuthType AuthenticationType => authenticationType;

	public unsafe CCrawlContext(Uri uri, string crawlTarget, [MarshalAs(UnmanagedType.U1)] bool useSslWithCT, [MarshalAs(UnmanagedType.U1)] bool useCTForIntranet, AuthType authenticationType, byte* pBytes, uint cBytes, uint filterPipeFlags, IProxyInfo proxyInfo, uint crawlId, string userAgent)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		this.crawlTarget = crawlTarget;
		this.useSslWithCT = useSslWithCT;
		this.useCTForIntranet = useCTForIntranet;
		this.authenticationType = authenticationType;
		path = uri;
		cookies = new CookieContainer();
		certificates = new X509CertificateCollection();
		CItemCache cItemCache = (itemCache = CItemCache.Deserialize(pBytes, cBytes));
		crawlType = (CrawlType)0;
		if ((filterPipeFlags & 0x20000) != 0 && !cItemCache.RevertToFullCrawl)
		{
			crawlType = (CrawlType)1;
		}
		this.proxyInfo = proxyInfo;
		this.crawlId = crawlId;
		this.userAgent = userAgent;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool RevertToFullCrawl()
	{
		return itemCache.RevertToFullCrawl;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool UpdateSecurity()
	{
		return itemCache.UpdateSecurity;
	}

	public virtual Stream GetCachedContent()
	{
		if (null == itemCache.Content)
		{
			return null;
		}
		return new GZipStream(new MemoryStream(itemCache.Content), CompressionMode.Decompress);
	}
}
