using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using ATL;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query;

internal class CommandCreator : LoadTQueryBaseClass
{
	private unsafe delegate* unmanaged[Cdecl, Cdecl]<ICommand**, uint, uint*, char**, char**, char**, int> m_pfnCIMakeICommand;

	private object m_pKeepAlive;

	internal unsafe CommandCreator()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected I, but got I8
		//IL_0080: Expected I, but got I8
		//IL_0080: Expected I, but got I8
		try
		{
			if ((m_pfnCIMakeICommand = (delegate* unmanaged[Cdecl, Cdecl]<ICommand**, uint, uint*, char**, char**, char**, int>)global::_003CModule_003E.GetProcAddress(HModule(), (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0P_0040KMHPNBJO_0040CIMakeICommand_003F_0024AA_0040))) == (delegate* unmanaged[Cdecl, Cdecl]<ICommand**, uint, uint*, char**, char**, char**, int>)null)
			{
				throw new SPException("GetProcAddress for CIMakeICommand failed.");
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommand_003E cComPtr_003CICommand_003E);
			*(long*)(&cComPtr_003CICommand_003E) = 0L;
			try
			{
				CreateCommand("default", Guid.Empty, fMergeWithDefaultPartition: false, (ICommand**)(&cComPtr_003CICommand_003E));
				IntPtr pUnk = new IntPtr((void*)(*(ulong*)(&cComPtr_003CICommand_003E)));
				m_pKeepAlive = Marshal.GetObjectForIUnknown(pUnk);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CICommand_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CICommand_003E_002E_007Bdtor_007D), &cComPtr_003CICommand_003E);
				throw;
			}
			if (*(long*)(&cComPtr_003CICommand_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommand_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CICommand_003E)));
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

	private void _007ECommandCreator()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters")]
	internal unsafe void CreateCommand(string strApplication, Guid guidHostingPartition, [MarshalAs(UnmanagedType.U1)] bool fMergeWithDefaultPartition, ICommand** ppCommand)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected I, but got I8
		//IL_00dd: Expected I8, but got I
		//IL_0103: Expected I, but got I8
		//IL_0103: Expected I, but got I8
		StringBuilder stringBuilder = new StringBuilder(strApplication);
		if (LoadTQueryBaseClass.s_RegkeySearchSetup == null)
		{
			throw new SPException("Search Setup root registry key not found");
		}
		stringBuilder.Append("\\");
		stringBuilder.Append("Portal_Content");
		stringBuilder.Append("\\");
		stringBuilder.Append(guidHostingPartition.ToString());
		if (fMergeWithDefaultPartition && guidHostingPartition != SPServiceApplicationUtilities.DefaultPartitionId)
		{
			stringBuilder.Append(",");
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{0}", SPServiceApplicationUtilities.DefaultPartitionId));
		}
		char* ptr = (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13FPGAJAPJ_0040_003F_0024AA_003F2_003F_0024AA_003F_0024AA_0040);
		char* ptr2 = (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13JOFGPIOO_0040_003F_0024AA_003F4_003F_0024AA_003F_0024AA_0040);
		uint num = 1u;
		ref byte reference = ref *(byte*)stringBuilder.ToString();
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			char* ptr4 = ptr3;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CICommand_003E cComPtr_003CICommand_003E);
			*(long*)(&cComPtr_003CICommand_003E) = 0L;
			try
			{
				Marshal.ThrowExceptionForHR(m_pfnCIMakeICommand((ICommand**)(&cComPtr_003CICommand_003E), 1u, &num, &ptr, &ptr4, &ptr2));
				ICommand* ptr5 = (ICommand*)(*(ulong*)(&cComPtr_003CICommand_003E));
				*(long*)(&cComPtr_003CICommand_003E) = 0L;
				*(long*)ppCommand = (nint)ptr5;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CICommand_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CICommand_003E_002E_007Bdtor_007D), &cComPtr_003CICommand_003E);
				throw;
			}
			if (*(long*)(&cComPtr_003CICommand_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CICommand_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CICommand_003E)));
			}
		}
	}

	[HandleProcessCorruptedStateExceptions]
	protected override void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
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
