using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.OpenXml.Internal;
using Microsoft.Office.Server.OpenXml.Internal.Excel;
using Mso;
using Mso.Instance;

namespace Microsoft.Office.Server.OpenXml;

internal sealed class OfficePackageLibrary : IDisposable
{
	private static readonly OfficePackageLibrary s_Instance = new OfficePackageLibrary();

	private OfficePackageLibrary()
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_OSRV_OpenXml, ULSTraceLevel.High, "OfficePackageLibrary initializing");
		global::_003CModule_003E.Mso_002EInstance_002ESetSku((SKU)4);
		global::_003CModule_003E.Mso_002ELibletAPI_002EInitSimple();
		ULS.SendTraceTag(0u, ULSCat.msoulscat_OSRV_OpenXml, ULSTraceLevel.High, "OfficePackageLibrary initialized");
	}

	private void _007EOfficePackageLibrary()
	{
		_0021OfficePackageLibrary();
	}

	private void _0021OfficePackageLibrary()
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_OSRV_OpenXml, ULSTraceLevel.High, "OfficePackageLibrary uninitializing");
		global::_003CModule_003E.Mso_002ELibletAPI_002EUninitSimple();
		ULS.SendTraceTag(0u, ULSCat.msoulscat_OSRV_OpenXml, ULSTraceLevel.High, "OfficePackageLibrary uninitialized");
	}

	public unsafe static OfficePackage OpenPackage(OfficeApplication appType, string strFilePath, FileMode mode, FileAccess access, FileShare share, [MarshalAs(UnmanagedType.U1)] bool fDeleteOnRelease)
	{
		//IL_008c: Expected I, but got I8
		//IL_0081: Expected I, but got I8
		//IL_00b6: Expected I, but got I8
		//IL_00b6: Expected I, but got I8
		if (s_Instance == null)
		{
			throw new InvalidOperationException();
		}
		uint num = ByteStream.DwDetermineFCM(strFilePath, mode, access, share, fDeleteOnRelease);
		ULS.SendTraceTag(data: new object[3]
		{
			(int)appType,
			strFilePath,
			(int)num
		}, tagID: 0u, categoryID: ULSCat.msoulscat_OSRV_OpenXml, level: ULSTraceLevel.Medium, output: "OfficePackageLibrary::OpenPackage(app={0}, path={1}, fcm={2})");
		ref byte reference = ref *(byte*)strFilePath;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CIByteStream_003E tCntPtr_003CIByteStream_003E);
			*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
			OfficePackage result;
			try
			{
				Marshal.ThrowExceptionForHR(global::_003CModule_003E.MsoHrGetFileByteStream(ptr, num, global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002EAddress(&tCntPtr_003CIByteStream_003E)));
				result = ((appType == OfficeApplication.Excel) ? new ExcelPackage((IByteStream*)(*(ulong*)(&tCntPtr_003CIByteStream_003E))) : new OfficePackage(appType, (IByteStream*)(*(ulong*)(&tCntPtr_003CIByteStream_003E))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CIByteStream_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002E_007Bdtor_007D), &tCntPtr_003CIByteStream_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CIByteStream_003E) != 0L)
			{
				long num2 = *(long*)(&tCntPtr_003CIByteStream_003E);
				*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num2 + 16)))((nint)num2);
			}
			return result;
		}
	}

	public unsafe static OfficePackage CreateMemoryPackage(OfficeApplication appType)
	{
		//IL_0023: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		//IL_0035: Expected I, but got I8
		//IL_006a: Expected I, but got I8
		//IL_006a: Expected I, but got I8
		if (s_Instance == null)
		{
			throw new InvalidOperationException();
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CIByteStream_003E tCntPtr_003CIByteStream_003E);
		*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
		OfficePackage result;
		try
		{
			IByteStream** ptr = global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002EAddress(&tCntPtr_003CIByteStream_003E);
			Marshal.ThrowExceptionForHR(global::_003CModule_003E.MsoHrGetByteStream(8u, null, ptr));
			result = ((appType == OfficeApplication.Excel) ? new ExcelPackage((IByteStream*)(*(ulong*)(&tCntPtr_003CIByteStream_003E))) : new OfficePackage(appType, (IByteStream*)(*(ulong*)(&tCntPtr_003CIByteStream_003E))));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CIByteStream_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002E_007Bdtor_007D), &tCntPtr_003CIByteStream_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CIByteStream_003E) != 0L)
		{
			long num = *(long*)(&tCntPtr_003CIByteStream_003E);
			*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
		}
		return result;
	}

	public unsafe static OfficePackage CreateTempFilePackage(OfficeApplication appType)
	{
		//IL_003d: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		//IL_0067: Expected I, but got I8
		//IL_0067: Expected I, but got I8
		if (s_Instance == null)
		{
			throw new InvalidOperationException();
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CIByteStream_003E tCntPtr_003CIByteStream_003E);
		*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
		OfficePackage result;
		try
		{
			Marshal.ThrowExceptionForHR(global::_003CModule_003E.MsoHrGetTempFileByteStreamEx(24u, global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002EAddress(&tCntPtr_003CIByteStream_003E)));
			result = ((appType == OfficeApplication.Excel) ? new ExcelPackage((IByteStream*)(*(ulong*)(&tCntPtr_003CIByteStream_003E))) : new OfficePackage(appType, (IByteStream*)(*(ulong*)(&tCntPtr_003CIByteStream_003E))));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CIByteStream_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CIByteStream_003E_002E_007Bdtor_007D), &tCntPtr_003CIByteStream_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CIByteStream_003E) != 0L)
		{
			long num = *(long*)(&tCntPtr_003CIByteStream_003E);
			*(long*)(&tCntPtr_003CIByteStream_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
		}
		return result;
	}

	private unsafe static OfficePackage CreatePackageForIBS(OfficeApplication appType, IByteStream* pibs)
	{
		if (appType != OfficeApplication.Excel)
		{
			return new OfficePackage(appType, pibs);
		}
		return new ExcelPackage(pibs);
	}

	[HandleProcessCorruptedStateExceptions]
	protected void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EOfficePackageLibrary();
			return;
		}
		try
		{
			_0021OfficePackageLibrary();
		}
		finally
		{
			base.Finalize();
		}
	}

	public sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~OfficePackageLibrary()
	{
		Dispose(A_0: false);
	}
}
