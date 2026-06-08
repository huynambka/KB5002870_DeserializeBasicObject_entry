using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Search.Connector;

public class CImpersonatedContext : CCrawlContext, IDisposable
{
	public unsafe CImpersonatedContext(Uri uri, string crawlTarget, [MarshalAs(UnmanagedType.U1)] bool useSslWithCT, [MarshalAs(UnmanagedType.U1)] bool useCTForIntranet, IntPtr impersonationToken, byte* pBytes, uint cBytes, uint filterPipeFlags, IProxyInfo proxyInfo, uint crawlId, string userAgent)
		: base(uri, crawlTarget, useSslWithCT, useCTForIntranet, (AuthType)0, pBytes, cBytes, filterPipeFlags, proxyInfo, crawlId, userAgent)
	{
		base.impersonationToken = impersonationToken;
	}

	private void _007ECImpersonatedContext()
	{
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007ECImpersonatedContext();
		}
		else
		{
			base.Finalize();
		}
	}

	public sealed override void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
