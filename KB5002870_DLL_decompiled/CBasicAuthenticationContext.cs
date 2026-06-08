using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Connector;

public class CBasicAuthenticationContext : CCrawlContext
{
	public unsafe CBasicAuthenticationContext(Uri uri, string crawlTarget, [MarshalAs(UnmanagedType.U1)] bool useSslWithCT, [MarshalAs(UnmanagedType.U1)] bool useCTForIntranet, string userName, string passWord, byte* pBytes, uint cBytes, uint filterPipeFlags, IProxyInfo proxyInfo, uint crawlId, string userAgent)
		: base(uri, crawlTarget, useSslWithCT, useCTForIntranet, (AuthType)1, pBytes, cBytes, filterPipeFlags, proxyInfo, crawlId, userAgent)
	{
		base.userName = userName;
		base.passWord = passWord;
	}
}
