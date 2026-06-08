using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct SpellerReturnBuffer : IDisposable
{
	internal IntPtr pwsz;

	internal IntPtr prgsugg;

	internal uint ichError;

	internal uint cchError;

	internal uint ichProcess;

	internal uint cchProcess;

	internal SpellerStatus sstat;

	internal uint csz;

	internal uint cszAlloc;

	internal uint cchMax;

	internal uint cchAlloc;

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public void Dispose()
	{
		if (pwsz != IntPtr.Zero)
		{
			Marshal.FreeCoTaskMem(pwsz);
			pwsz = IntPtr.Zero;
		}
		if (prgsugg != IntPtr.Zero)
		{
			Marshal.FreeCoTaskMem(prgsugg);
			prgsugg = IntPtr.Zero;
		}
	}

	public override bool Equals(object obj)
	{
		SpellerReturnBuffer spellerReturnBuffer = (SpellerReturnBuffer)obj;
		if (prgsugg == spellerReturnBuffer.prgsugg)
		{
			return pwsz == spellerReturnBuffer.pwsz;
		}
		return false;
	}

	public static bool operator ==(SpellerReturnBuffer rb1, SpellerReturnBuffer rb2)
	{
		return rb1.Equals(rb2);
	}

	public static bool operator !=(SpellerReturnBuffer rb1, SpellerReturnBuffer rb2)
	{
		return !rb1.Equals(rb2);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
