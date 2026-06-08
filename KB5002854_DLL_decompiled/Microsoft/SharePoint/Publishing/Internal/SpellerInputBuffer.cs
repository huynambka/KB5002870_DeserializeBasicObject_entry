using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct SpellerInputBuffer : IDisposable
{
	internal string pwsz;

	internal IntPtr prglex;

	private IntPtr cch;

	private IntPtr clex;

	internal uint sstate;

	internal uint ichStart;

	private IntPtr cchUse;

	internal uint Cch
	{
		get
		{
			return checked((uint)cch.ToInt32());
		}
		set
		{
			cch = new IntPtr(value);
		}
	}

	internal uint Clex
	{
		set
		{
			clex = new IntPtr(value);
		}
	}

	internal uint CchUse
	{
		get
		{
			return checked((uint)cchUse.ToInt32());
		}
		set
		{
			cchUse = new IntPtr(value);
		}
	}

	[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
	public void Dispose()
	{
		if (prglex != IntPtr.Zero)
		{
			Marshal.FreeCoTaskMem(prglex);
			prglex = IntPtr.Zero;
		}
	}

	public override bool Equals(object obj)
	{
		SpellerInputBuffer spellerInputBuffer = (SpellerInputBuffer)obj;
		return prglex == spellerInputBuffer.prglex;
	}

	public static bool operator ==(SpellerInputBuffer ib1, SpellerInputBuffer ib2)
	{
		return ib1.Equals(ib2);
	}

	public static bool operator !=(SpellerInputBuffer ib1, SpellerInputBuffer ib2)
	{
		return !ib1.Equals(ib2);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
