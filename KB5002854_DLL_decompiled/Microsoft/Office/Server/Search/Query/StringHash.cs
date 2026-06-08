using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class StringHash : LoadTQueryBaseClass
{
	public unsafe delegate* unmanaged[Cdecl, Cdecl]<char*, long, long> m_pfnpCalculateInsensitiveStringHash;

	public unsafe StringHash()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((m_pfnpCalculateInsensitiveStringHash = (delegate* unmanaged[Cdecl, Cdecl]<char*, long, long>)global::_003CModule_003E.GetProcAddress(HModule(), (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BP_0040NBAGCAII_0040CalculateInsensitiveStringHash_003F_0024AA_0040))) == (delegate* unmanaged[Cdecl, Cdecl]<char*, long, long>)null)
			{
				throw new SPException("GetProcAddress for CalculateInsensitiveStringHash failed.");
			}
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	private void _007EStringHash()
	{
	}

	public unsafe long GetHash(string str)
	{
		ref byte reference = ref *(byte*)str;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			return m_pfnpCalculateInsensitiveStringHash(ptr, str.Length);
		}
	}

	[HandleProcessCorruptedStateExceptions]
	protected sealed override void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			try
			{
				return;
			}
			finally
			{
				base.Dispose(A_0: true);
			}
		}
		base.Dispose(A_0: false);
	}
}
