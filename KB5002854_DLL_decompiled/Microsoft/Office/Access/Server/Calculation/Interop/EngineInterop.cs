#define DEBUG
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Access.Server.Calculation.Interface;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Access.Server.Calculation.Interop;

internal class EngineInterop : SafeHandle
{
	internal enum NativeCallType
	{
		GetAbstractSyntaxTree = 1,
		EvaluateExpression,
		LocalizeExpression
	}

	private bool m_fLoaded;

	private unsafe HINSTANCE__* m_dllHandle;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<bool*, int> m_loadTest_Function;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, int> m_localizeExpression_Function;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, int> m_getAST_Function;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<char*, uint, uint, IASDataCallbackCalc, int> m_EvaluateExpression_Function;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, char**, int> m_TranslateExpressionToScript_Function;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<void*, int, char**, char**, char**, int, char**, char**, tagVARIANT*, uint, uint, IASDataCallbackCalc, int> m_EvaluateExpressions_Function;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<uint, uint, void**, int> m_initCalclib_Function;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<void*, int> m_releaseCalclib_Function;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<bool*, int> m_canUnload_Function;

	private unsafe delegate* unmanaged[Cdecl, Cdecl]<int> m_prepareForUnload_Function;

	private unsafe static char* s_libraryName = (char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BG_0040KDHDOEJ_0040_003F_0024AAa_003F_0024AAs_003F_0024AAc_003F_0024AAa_003F_0024AAl_003F_0024AAc_003F_0024AA_003F4_003F_0024AAd_003F_0024AAl_003F_0024AAl_003F_0024AA_003F_0024AA_0040);

	private unsafe static sbyte* s_OssRegKeyPath = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0CG_0040LHJPOBGI_0040SOFTWARE_003F2Microsoft_003F2Office_003F5Server_0040);

	private unsafe static sbyte* s_OssBinPathName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_07JIOAPMJE_0040BinPath_003F_0024AA_0040);

	private unsafe static sbyte* s_LoadTestFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0M_0040HFBMBJMG_0040DllLoadTest_003F_0024AA_0040);

	private unsafe static sbyte* s_LocalizeExpressionFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BH_0040BIKKPALO_0040GetLocalizedExpression_003F_0024AA_0040);

	private unsafe static sbyte* s_GetASTFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BG_0040DPKNCPKF_0040GetAbstractSyntaxTree_003F_0024AA_0040);

	private unsafe static sbyte* s_EvaluateExpressionFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BD_0040FNDCGLMJ_0040EvaluateExpression_003F_0024AA_0040);

	private unsafe static sbyte* s_TranslateExpressionToScriptFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BM_0040EJGGPCCE_0040TranslateExpressionToScript_003F_0024AA_0040);

	private unsafe static sbyte* s_EvaluateExpressionsFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040OGPHGCEK_0040EvaluateExpressions_003F_0024AA_0040);

	private unsafe static sbyte* s_InitCalclibFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0M_0040OBLFEFHO_0040InitCalclib_003F_0024AA_0040);

	private unsafe static sbyte* s_ReleaseCalclibFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0P_0040PCGPHCBI_0040ReleaseCalclib_003F_0024AA_0040);

	private unsafe static sbyte* s_CanUnloadFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0N_0040DFMNCGGM_0040DllCanUnload_003F_0024AA_0040);

	private unsafe static sbyte* s_PrepareUnloadFuncName = (sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040ICMDGFMA_0040DllPrepareForUnload_003F_0024AA_0040);

	private unsafe HINSTANCE__* DllHandle => (HINSTANCE__*)(void*)handle;

	internal bool IsLoaded
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_fLoaded;
		}
	}

	public override bool IsInvalid
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return !m_fLoaded;
		}
	}

	internal unsafe EngineInterop()
		: base(IntPtr.Zero, ownsHandle: true)
	{
		//IL_0014: Expected I, but got I8
		//IL_001c: Expected I, but got I8
		//IL_0024: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		//IL_0034: Expected I, but got I8
		try
		{
			m_loadTest_Function = null;
			m_getAST_Function = null;
			m_TranslateExpressionToScript_Function = null;
			m_initCalclib_Function = null;
			m_releaseCalclib_Function = null;
			m_fLoaded = false;
			SecurityContext securityContext = null;
			try
			{
				securityContext = SecurityContext.RevertToSelf();
				LoadDll();
			}
			finally
			{
				((IDisposable)securityContext).Dispose();
			}
			IntPtr intPtr = (IntPtr)DllHandle;
			SetHandle(intPtr);
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(disposing: true);
			throw;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	protected override bool ReleaseHandle()
	{
		UnloadDLL();
		return true;
	}

	private unsafe HINSTANCE__* LoadAsCalcDll()
	{
		//IL_0057: Expected I, but got I8
		string name = new string(s_OssRegKeyPath);
		string name2 = new string(s_OssBinPathName);
		string path = new string(s_libraryName);
		ref byte reference = ref *(byte*)Path.Combine((string)Registry.LocalMachine.OpenSubKey(name).GetValue(name2), path);
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			return global::_003CModule_003E.Mso_002ESafeLoadLibrary(ptr, null, 0u);
		}
	}

	private unsafe void LoadDll()
	{
		Exception ex = null;
		if (DllHandle != null)
		{
			ULS.SendTraceTag(842035812u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.High, "ECSInterop engine already initialized.");
			throw new InvalidOperationException("ECSInterop engine already initialized.");
		}
		ULS.SendTraceTag(825584945u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Verbose, "EngineInterop::LoadDll: Attempting to load our calculation engine (ASCALC.dll).");
		HINSTANCE__* ptr = LoadAsCalcDll();
		if (ptr == null)
		{
			uint lastError = global::_003CModule_003E.GetLastError();
			ULS.SendTraceTag(data: new object[1] { lastError }, tagID: 825584946u, categoryID: ULSCat.msoulscat_ACCSRV_Expression, level: ULSTraceLevel.High, output: "Failed to load our calculation engine - ASCALC.dll. GetLastError() - 0x%x.");
			ULS.SendMappedEventTag(data: new object[1] { lastError }, tagID: 1635072312u, eventID: ULSEvent.eventAccSrv14FailedToLoadCalcLibrary_u);
			throw new LoadDllException("Failed to load our calculation engine (ASCALC.dll).", lastError);
		}
		delegate* unmanaged[Cdecl, Cdecl]<bool*, int> procAddress;
		delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, int> procAddress2;
		delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, int> procAddress3;
		delegate* unmanaged[Cdecl, Cdecl]<char*, uint, uint, IASDataCallbackCalc, int> procAddress4;
		delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, char**, int> procAddress5;
		delegate* unmanaged[Cdecl, Cdecl]<uint, uint, void**, int> procAddress6;
		delegate* unmanaged[Cdecl, Cdecl]<void*, int> procAddress7;
		delegate* unmanaged[Cdecl, Cdecl]<void*, int, char**, char**, char**, int, char**, char**, tagVARIANT*, uint, uint, IASDataCallbackCalc, int> procAddress8;
		delegate* unmanaged[Cdecl, Cdecl]<bool*, int> procAddress9;
		delegate* unmanaged[Cdecl, Cdecl]<int> procAddress10;
		try
		{
			procAddress = (delegate* unmanaged[Cdecl, Cdecl]<bool*, int>)global::_003CModule_003E.GetProcAddress(ptr, s_LoadTestFuncName);
			if (procAddress == (delegate* unmanaged[Cdecl, Cdecl]<bool*, int>)null)
			{
				throw new LoadDllException("Load test function is missing from ASCALC.DLL.", global::_003CModule_003E.GetLastError());
			}
			procAddress2 = (delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, int>)global::_003CModule_003E.GetProcAddress(ptr, s_LocalizeExpressionFuncName);
			if (procAddress2 == (delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, int>)null)
			{
				throw new LoadDllException("LocalizeExpression function is missing from ASCALC.DLL.", global::_003CModule_003E.GetLastError());
			}
			procAddress3 = (delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, int>)global::_003CModule_003E.GetProcAddress(ptr, s_GetASTFuncName);
			if (procAddress3 == (delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, int>)null)
			{
				throw new LoadDllException("GetAst function is missing from ASCALC.DLL.", global::_003CModule_003E.GetLastError());
			}
			procAddress4 = (delegate* unmanaged[Cdecl, Cdecl]<char*, uint, uint, IASDataCallbackCalc, int>)global::_003CModule_003E.GetProcAddress(ptr, s_EvaluateExpressionFuncName);
			if (procAddress4 == (delegate* unmanaged[Cdecl, Cdecl]<char*, uint, uint, IASDataCallbackCalc, int>)null)
			{
				throw new LoadDllException("EvaluateExpression function is missing from ASCALC.DLL.", global::_003CModule_003E.GetLastError());
			}
			procAddress5 = (delegate* unmanaged[Cdecl, Cdecl]<char*, uint, IASDataCallbackCalc, char**, int>)global::_003CModule_003E.GetProcAddress(ptr, s_TranslateExpressionToScriptFuncName);
			procAddress6 = (delegate* unmanaged[Cdecl, Cdecl]<uint, uint, void**, int>)global::_003CModule_003E.GetProcAddress(ptr, s_InitCalclibFuncName);
			if (procAddress6 == (delegate* unmanaged[Cdecl, Cdecl]<uint, uint, void**, int>)null)
			{
				throw new LoadDllException("InitCalclib function is missing from ASCALC.DLL.", global::_003CModule_003E.GetLastError());
			}
			procAddress7 = (delegate* unmanaged[Cdecl, Cdecl]<void*, int>)global::_003CModule_003E.GetProcAddress(ptr, s_ReleaseCalclibFuncName);
			if (procAddress7 == (delegate* unmanaged[Cdecl, Cdecl]<void*, int>)null)
			{
				throw new LoadDllException("ReleaseCalclib function is missing from ASCALC.DLL.", global::_003CModule_003E.GetLastError());
			}
			procAddress8 = (delegate* unmanaged[Cdecl, Cdecl]<void*, int, char**, char**, char**, int, char**, char**, tagVARIANT*, uint, uint, IASDataCallbackCalc, int>)global::_003CModule_003E.GetProcAddress(ptr, s_EvaluateExpressionsFuncName);
			if (procAddress8 == (delegate* unmanaged[Cdecl, Cdecl]<void*, int, char**, char**, char**, int, char**, char**, tagVARIANT*, uint, uint, IASDataCallbackCalc, int>)null)
			{
				throw new LoadDllException("EvaluateExpressions function is missing from ASCALC.DLL.", global::_003CModule_003E.GetLastError());
			}
			procAddress9 = (delegate* unmanaged[Cdecl, Cdecl]<bool*, int>)global::_003CModule_003E.GetProcAddress(ptr, s_CanUnloadFuncName);
			if (procAddress9 == (delegate* unmanaged[Cdecl, Cdecl]<bool*, int>)null)
			{
				throw new LoadDllException("CanUnload function is missing from ASCALC.DLL.", global::_003CModule_003E.GetLastError());
			}
			procAddress10 = (delegate* unmanaged[Cdecl, Cdecl]<int>)global::_003CModule_003E.GetProcAddress(ptr, s_PrepareUnloadFuncName);
			if (procAddress10 == (delegate* unmanaged[Cdecl, Cdecl]<int>)null)
			{
				throw new LoadDllException("PrepareUnload function is missing from ASCALC.DLL.", global::_003CModule_003E.GetLastError());
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool fLoaded);
			int num = procAddress(&fLoaded);
			if (num < 0)
			{
				throw new LoadDllException("LoadTest function call failed.", num);
			}
			m_fLoaded = fLoaded;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(data: new object[1] { ex2.Message }, tagID: 842035813u, categoryID: ULSCat.msoulscat_ACCSRV_Expression, level: ULSTraceLevel.High, output: "EngineInterop::LoadDLL failed - '%s'. Going to unload the ASCALC.DLL.");
			global::_003CModule_003E.FreeLibrary(ptr);
			throw;
		}
		IntPtr intPtr = (IntPtr)ptr;
		SetHandle(intPtr);
		m_loadTest_Function = procAddress;
		m_getAST_Function = procAddress3;
		m_TranslateExpressionToScript_Function = procAddress5;
		m_initCalclib_Function = procAddress6;
		m_releaseCalclib_Function = procAddress7;
		m_localizeExpression_Function = procAddress2;
		m_EvaluateExpression_Function = procAddress4;
		m_EvaluateExpressions_Function = procAddress8;
		m_canUnload_Function = procAddress9;
		m_prepareForUnload_Function = procAddress10;
	}

	private unsafe void UnloadDLL()
	{
		if (!base.IsClosed)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool flag);
			int num = m_canUnload_Function(&flag);
			if (num < 0)
			{
				ULS.SendTraceTag(data: new object[1] { num }, tagID: 842035814u, categoryID: ULSCat.msoulscat_ACCSRV_Expression, level: ULSTraceLevel.Medium, output: "EngineInterop::UnloadDLL - the call to m_canUnload_Function has failed (0x%x).");
				object[] data = new object[0];
				ULS.AssertTag(825584947u, ULSCat.msoulscat_ACCSRV_Expression, condition: false, "EngineInterop::UnloadDLL - the call to m_canUnload_Function has failed", data);
			}
			if (m_prepareForUnload_Function() < 0)
			{
				ULS.SendTraceTag(842035815u, ULSCat.msoulscat_ACCSRV_Expression, ULSTraceLevel.Medium, "EngineInterop::UnloadDLL - the call to m_prepareForUnload has failed.");
				object[] data2 = new object[0];
				ULS.AssertTag(825584948u, ULSCat.msoulscat_ACCSRV_Expression, condition: false, "EngineInterop::UnloadDLL - the call to m_prepareForUnload has failed", data2);
			}
			global::_003CModule_003E.FreeLibrary(DllHandle);
			SetHandleAsInvalid();
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal bool LocalizeExpression(string expression, int lcidLocale, IASDataCallbackCalc pDataCallback)
	{
		return CallNativeCode(NativeCallType.LocalizeExpression, expression, lcidLocale, 0, pDataCallback);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal bool GetAbstractSyntaxTree(string expression, int lcidLocaleData, IASDataCallbackCalc pDataCallback)
	{
		return CallNativeCode(NativeCallType.GetAbstractSyntaxTree, expression, lcidLocaleData, 0, pDataCallback);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal bool EvaluateExpression(string expression, int lcidLocaleData, int lcidLocaleCollation, IASDataCallbackCalc pDataCallback)
	{
		return CallNativeCode(NativeCallType.EvaluateExpression, expression, lcidLocaleData, lcidLocaleCollation, pDataCallback);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe bool TranslateExpressionToScript(string expression, int lcidLocaleData, IASDataCallbackCalc pDataCallback, out string script)
	{
		//IL_0015: Expected I, but got I8
		int num = 0;
		IntPtr intPtr = default(IntPtr);
		intPtr = Marshal.StringToBSTR(expression);
		try
		{
			char* ptr = null;
			num = m_TranslateExpressionToScript_Function((char*)intPtr.ToPointer(), (uint)lcidLocaleData, pDataCallback, &ptr);
			IntPtr ptr2 = (IntPtr)ptr;
			script = Marshal.PtrToStringUni(ptr2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(data: new object[1] { ex.Message }, tagID: 876177004u, categoryID: ULSCat.msoulscat_ACCSRV_Expression, level: ULSTraceLevel.High, output: "EngineInterop::TranslateExpressionToScript failed: '%s'.");
			throw;
		}
		finally
		{
			Marshal.FreeBSTR(intPtr);
		}
		return num >= 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe bool EvaluateExpressions(CalcEngine calcEngine, int cCachedExpressions, string[] names, string[] displayNames, string[] expressions, string[] valueNames, string[] valueDisplayNames, object[] values, int lcidLocaleData, int lcidLocaleCollation, IASDataCallbackCalc pDataCallback)
	{
		//IL_031a: Expected I8, but got I
		//IL_031f: Expected I8, but got I
		//IL_03af: Expected I, but got I8
		//IL_0336: Expected I, but got I8
		//IL_03c8: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		//IL_0035: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		//IL_003c: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		//IL_0043: Expected I, but got I8
		//IL_0366: Expected I, but got I8
		//IL_0349: Expected I, but got I8
		//IL_035f: Expected I, but got I8
		//IL_01ec: Expected I, but got I8
		//IL_0136: Expected I8, but got I
		//IL_027b: Expected I8, but got I
		//IL_015c: Expected I8, but got I
		//IL_02f8: Expected I, but got I8
		//IL_02a2: Expected I8, but got I
		//IL_0183: Expected I8, but got I
		//IL_02d9->IL02db: Incompatible stack types: I vs I8
		int num = 0;
		int num2 = ((names != null) ? names.Length : 0);
		int num3 = ((displayNames != null) ? displayNames.Length : 0);
		int num4 = ((expressions != null) ? expressions.Length : 0);
		int num5 = num4;
		char** ptr = null;
		char** ptr2 = null;
		char** ptr3 = null;
		char** ptr4 = null;
		char** ptr5 = null;
		tagVARIANT* ptr6 = null;
		int num6 = ((valueNames != null) ? valueNames.Length : 0);
		int num7 = num6;
		int num8 = ((valueDisplayNames != null) ? valueDisplayNames.Length : 0);
		int num9 = num8;
		int num10 = (int)((values != null) ? values.LongLength : 0);
		if (num2 != num3)
		{
			throw new ArgumentException("The input arrays do not match in size.");
		}
		if (num2 != num4)
		{
			throw new ArgumentException("The input arrays do not match in size.");
		}
		if (num6 != num8)
		{
			throw new ArgumentException("The value names arrays do not match in size.");
		}
		try
		{
			if (num4 != 0)
			{
				ulong num11 = (ulong)num4 * 8uL;
				ptr = (char**)global::_003CModule_003E.CoTaskMemAlloc(num11);
				if (ptr == null)
				{
					throw new OutOfMemoryException();
				}
				global::_003CModule_003E.RtlSecureZeroMemory(ptr, num11);
				ptr2 = (char**)global::_003CModule_003E.CoTaskMemAlloc(num11);
				if (ptr2 == null)
				{
					throw new OutOfMemoryException();
				}
				global::_003CModule_003E.RtlSecureZeroMemory(ptr2, num11);
				ptr3 = (char**)global::_003CModule_003E.CoTaskMemAlloc(num11);
				if (ptr3 == null)
				{
					throw new OutOfMemoryException();
				}
				global::_003CModule_003E.RtlSecureZeroMemory(ptr3, num11);
				for (int i = 0; i < num5; i++)
				{
					void* ptr7 = Marshal.StringToHGlobalUni(names[i]).ToPointer();
					long num12 = (long)i * 8L;
					*(long*)(num12 + (nint)ptr) = (nint)ptr7;
					if (ptr7 == null)
					{
						throw new OutOfMemoryException();
					}
					void* ptr8 = Marshal.StringToHGlobalUni(displayNames[i]).ToPointer();
					*(long*)(num12 + (nint)ptr2) = (nint)ptr8;
					if (ptr8 == null)
					{
						throw new OutOfMemoryException();
					}
					void* ptr9 = Marshal.StringToHGlobalUni(expressions[i]).ToPointer();
					*(long*)(num12 + (nint)ptr3) = (nint)ptr9;
					if (ptr9 == null)
					{
						throw new OutOfMemoryException();
					}
				}
			}
			if (num10 != 0)
			{
				ulong num13 = (ulong)num10 * 24uL;
				ptr6 = (tagVARIANT*)global::_003CModule_003E.CoTaskMemAlloc(num13);
				if (ptr6 == null)
				{
					throw new OutOfMemoryException();
				}
				global::_003CModule_003E.RtlSecureZeroMemory(ptr6, num13);
				for (int j = 0; j < num10; j++)
				{
					if (values[j] == null)
					{
						*(short*)((long)j * 24L + (nint)ptr6) = 1;
					}
					else
					{
						Marshal.GetNativeVariantForObject(pDstNativeVariant: new IntPtr((void*)((long)j * 24L + (nint)ptr6)), obj: values[j]);
					}
				}
			}
			int num16;
			if (num7 != 0)
			{
				ptr4 = (char**)global::_003CModule_003E.CoTaskMemAlloc((ulong)num7 * 8uL);
				if (ptr4 == null)
				{
					throw new OutOfMemoryException();
				}
				ulong num14 = (ulong)num10 * 8uL;
				global::_003CModule_003E.RtlSecureZeroMemory(ptr4, num14);
				ptr5 = (char**)global::_003CModule_003E.CoTaskMemAlloc((ulong)num9 * 8uL);
				if (ptr5 == null)
				{
					throw new OutOfMemoryException();
				}
				global::_003CModule_003E.RtlSecureZeroMemory(ptr5, num14);
				for (int k = 0; k < num7; k++)
				{
					void* ptr10 = Marshal.StringToHGlobalUni(valueNames[k]).ToPointer();
					long num15 = (long)k * 8L;
					*(long*)(num15 + (nint)ptr4) = (nint)ptr10;
					if (ptr10 == null)
					{
						throw new OutOfMemoryException();
					}
					void* ptr11 = Marshal.StringToHGlobalUni(valueDisplayNames[k]).ToPointer();
					*(long*)(num15 + (nint)ptr5) = (nint)ptr11;
					if (ptr11 == null)
					{
						throw new OutOfMemoryException();
					}
				}
				if (num7 != 0)
				{
					num16 = num7;
					goto IL_02c2;
				}
			}
			num16 = num10;
			goto IL_02c2;
			IL_02c2:
			int num17 = ((num5 == 0) ? cCachedExpressions : num5);
			long num18 = ((calcEngine == null) ? 0 : ((nint)calcEngine.CalcLib));
			num = m_EvaluateExpressions_Function((void*)num18, num17, ptr, ptr2, ptr3, num16, ptr4, ptr5, ptr6, (uint)lcidLocaleData, (uint)lcidLocaleCollation, pDataCallback);
		}
		finally
		{
			if (ptr3 != null)
			{
				long num19 = num5;
				if (0 < num19)
				{
					char** ptr12 = ptr2;
					long num20 = (nint)((byte*)ptr3 - (nuint)ptr2);
					long num21 = (nint)((byte*)ptr - (nuint)ptr2);
					ulong num22 = (ulong)num19;
					do
					{
						ulong num23 = *(ulong*)(num20 + (nint)ptr12);
						if (num23 != 0L)
						{
							global::_003CModule_003E.CoTaskMemFree((void*)num23);
						}
						if (ptr2 != null)
						{
							ulong num24 = *(ulong*)ptr12;
							if (num24 != 0L)
							{
								global::_003CModule_003E.CoTaskMemFree((void*)num24);
							}
						}
						if (ptr != null)
						{
							ulong num25 = *(ulong*)(num21 + (nint)ptr12);
							if (num25 != 0L)
							{
								global::_003CModule_003E.CoTaskMemFree((void*)num25);
							}
						}
						ptr12 = (char**)((ulong)(nint)ptr12 + 8uL);
						num22--;
					}
					while (num22 != 0);
				}
				global::_003CModule_003E.CoTaskMemFree(ptr3);
				if (ptr2 != null)
				{
					global::_003CModule_003E.CoTaskMemFree(ptr2);
				}
				if (ptr != null)
				{
					global::_003CModule_003E.CoTaskMemFree(ptr);
				}
			}
			if (ptr6 != null)
			{
				int num26 = 0;
				long num27 = 0L;
				long num28 = num10;
				if (0 < num28)
				{
					do
					{
						global::_003CModule_003E.VariantClear((tagVARIANT*)((long)num26 * 24L + (nint)ptr6));
						if (ptr4 != null)
						{
							ulong num29 = *(ulong*)(num27 * 8 + (nint)ptr4);
							if (num29 != 0L)
							{
								global::_003CModule_003E.CoTaskMemFree((void*)num29);
							}
						}
						num26++;
						num27++;
					}
					while (num27 < num28);
				}
				global::_003CModule_003E.CoTaskMemFree(ptr6);
				if (ptr4 != null)
				{
					global::_003CModule_003E.CoTaskMemFree(ptr4);
				}
			}
		}
		return num >= 0;
	}

	internal unsafe void* InitCalclib(int lcidLocaleData, int lcidLocaleCollation)
	{
		//IL_0003: Expected I, but got I8
		void* result = null;
		try
		{
			int num = m_initCalclib_Function((uint)lcidLocaleData, (uint)lcidLocaleCollation, &result);
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(data: new object[1] { ex.Message }, tagID: 1684240945u, categoryID: ULSCat.msoulscat_ACCSRV_Expression, level: ULSTraceLevel.High, output: "EngineInterop::InitCalclib failed. Exception '%s'.");
			throw;
		}
	}

	internal unsafe void ReleaseCalclib(void* pCalcService)
	{
		try
		{
			int num = m_releaseCalclib_Function(pCalcService);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(data: new object[1] { ex.Message }, tagID: 1684240946u, categoryID: ULSCat.msoulscat_ACCSRV_Expression, level: ULSTraceLevel.High, output: "EngineInterop::ReleaseCalclib failed. Exception '%s'.");
			throw;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool CallNativeCode(NativeCallType callType, string expression, int lcidLocaleData, int lcidLocaleCollation, IASDataCallbackCalc pDataCallback)
	{
		int num = 0;
		IntPtr intPtr = default(IntPtr);
		intPtr = ((!(expression != null)) ? Marshal.StringToBSTR("") : Marshal.StringToBSTR(expression));
		try
		{
			switch (callType)
			{
			case NativeCallType.LocalizeExpression:
				num = m_localizeExpression_Function((char*)intPtr.ToPointer(), (uint)lcidLocaleData, pDataCallback);
				break;
			case NativeCallType.EvaluateExpression:
				num = m_EvaluateExpression_Function((char*)intPtr.ToPointer(), (uint)lcidLocaleData, (uint)lcidLocaleCollation, pDataCallback);
				break;
			case NativeCallType.GetAbstractSyntaxTree:
				num = m_getAST_Function((char*)intPtr.ToPointer(), (uint)lcidLocaleData, pDataCallback);
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(data: new object[2] { callType, ex.Message }, tagID: 842035816u, categoryID: ULSCat.msoulscat_ACCSRV_Expression, level: ULSTraceLevel.High, output: "EngineInterop::CallNativeCode failed for call %d. Exception '%s'.");
			throw;
		}
		finally
		{
			Marshal.FreeBSTR(intPtr);
		}
		if (num >= 0)
		{
			return true;
		}
		if (num != -520077311 && num != -520077296 && num != -520077280 && num != -520077264 && num != -520077248)
		{
			ULS.SendTraceTag(data: new object[2] { callType, num }, tagID: 825584949u, categoryID: ULSCat.msoulscat_ACCSRV_Expression, level: ULSTraceLevel.Medium, output: "Failed to called calculation library call: %d, hr: %x.");
			throw ASInteropException.GetExceptionFromHr(num);
		}
		return false;
	}
}
