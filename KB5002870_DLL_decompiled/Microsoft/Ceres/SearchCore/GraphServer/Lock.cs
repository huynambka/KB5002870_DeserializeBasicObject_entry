using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Ceres.SearchCore.GraphServer;

internal class Lock(object o) : IDisposable
{
	private object _o = o;

	private void _007ELock()
	{
		Monitor.Exit(o);
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			Monitor.Exit(o);
		}
		else
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
