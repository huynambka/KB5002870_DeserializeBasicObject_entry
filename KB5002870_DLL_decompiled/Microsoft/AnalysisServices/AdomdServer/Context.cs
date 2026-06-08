using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class Context
{
	internal static CubeDef CurrentCube_Exception
	{
		get
		{
			CubeDef currentCube = CurrentCube;
			if (null == currentCube)
			{
				throw new AdomdException(-1053884414);
			}
			return currentCube;
		}
	}

	internal static LocalConnection LocalServerConnection => global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetLocalConnectionNullOK();

	public unsafe static AdomdConnection CurrentConnection
	{
		get
		{
			//IL_0014: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
			global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
			return global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E_002E_002EPE_0024AAVAdomdConnection_0040AdomdServer_0040AnalysisServices_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AAdomdConnection_0020_005E_003E*)(*(long*)(&sessionAccessible) + 48));
		}
	}

	public unsafe static Server Server
	{
		get
		{
			//IL_0014: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.ServerAlwaysAccessible serverAlwaysAccessible);
			global::_003CModule_003E.MDContextPolicy_002EServerAlwaysAccessible_002E_007Bctor_007D(&serverAlwaysAccessible);
			return global::_003CModule_003E.gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E_002E_002EPE_0024AAVServer_0040AdomdServer_0040AnalysisServices_0040Microsoft_0040_0040((gcroot_003CMicrosoft_003A_003AAnalysisServices_003A_003AAdomdServer_003A_003AServer_0020_005E_003E*)(*(long*)(&serverAlwaysAccessible) + 40));
		}
	}

	public unsafe static CultureInfo ClientCultureInfo
	{
		get
		{
			//Discarded unreachable code: IL_006f
			//IL_0011: Expected I, but got I8
			//IL_004e: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.MDContextAccessible mDContextAccessible);
			global::_003CModule_003E.MDContextPolicy_002EMDContextAccessible_002E_007Bctor_007D(&mDContextAccessible);
			MDContext* ptr = (MDContext*)(*(ulong*)(*(long*)(&mDContextAccessible) + 16));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			CultureInfo result;
			try
			{
				PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
				PFILocale* ptr3 = ((global::_003CModule_003E.PCExecutionContext_002EGetUILocale(ptr2) == null) ? global::_003CModule_003E.PFGetDefaultUILocale() : global::_003CModule_003E.PCExecutionContext_002EGetUILocale(ptr2));
				if (ptr3 == null)
				{
					throw new ArgumentException();
				}
				result = new CultureInfo((int)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)ptr3 + 24)))((nint)ptr3));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			return result;
		}
	}

	public unsafe static bool ExecuteForPrepare
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//IL_0011: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.MDContextAccessible mDContextAccessible);
			global::_003CModule_003E.MDContextPolicy_002EMDContextAccessible_002E_007Bctor_007D(&mDContextAccessible);
			MDContext* ptr = (MDContext*)(*(ulong*)(*(long*)(&mDContextAccessible) + 16));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			bool result;
			try
			{
				result = (global::_003CModule_003E.PCExecutionContext_002EIsPrepare(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr)) ? true : false);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			return result;
		}
	}

	public static MiningServiceCollection MiningServices => new MiningServiceCollection();

	public static MiningStructureCollection MiningStructures => new MiningStructureCollection();

	public static MiningModelCollection MiningModels => new MiningModelCollection();

	public unsafe static MiningModel CurrentMiningModel
	{
		get
		{
			//IL_0011: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.MDContextAccessible mDContextAccessible);
			global::_003CModule_003E.MDContextPolicy_002EMDContextAccessible_002E_007Bctor_007D(&mDContextAccessible);
			MDContext* ptr = (MDContext*)(*(ulong*)(*(long*)(&mDContextAccessible) + 16));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			MiningModel miningModel;
			try
			{
				ASMiningModel* ptr2 = global::_003CModule_003E.MDContext_002EGetModel(ptr);
				miningModel = null;
				if (ptr2 != null)
				{
					miningModel = new MiningModel();
					miningModel.m_parentMM.SetObjectPtr((global::IUnknown*)ptr2);
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			return miningModel;
		}
	}

	public unsafe static CubeDef CurrentCube
	{
		get
		{
			//IL_0011: Expected I, but got I8
			//IL_0036: Expected I, but got I8
			//IL_0060: Expected I, but got I8
			//IL_004d: Expected I, but got I8
			//IL_0073->IL0078: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.MDContextAccessible mDContextAccessible);
			global::_003CModule_003E.MDContextPolicy_002EMDContextAccessible_002E_007Bctor_007D(&mDContextAccessible);
			MDContext* ptr = (MDContext*)(*(ulong*)(*(long*)(&mDContextAccessible) + 16));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			CubeDef result;
			try
			{
				if (!global::_003CModule_003E.MDContext_002EIsCubeSet(ptr))
				{
					result = null;
				}
				else
				{
					PFString* ptr2;
					if (global::_003CModule_003E.PFBaseString_002EIsEmpty((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 440)))((nint)ptr)))
					{
						ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 416)))((nint)ptr);
					}
					else
					{
						ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 440)))((nint)ptr);
					}
					result = new CubeDef(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr2) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr2))));
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			return result;
		}
	}

	public static CubeCollection Cubes => new CubeCollection(null);

	public unsafe static int Pass
	{
		get
		{
			//Discarded unreachable code: IL_0073
			//IL_0011: Expected I, but got I8
			//IL_002a: Expected I, but got I8
			//IL_0046: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.MDContextAccessible mDContextAccessible);
			global::_003CModule_003E.MDContextPolicy_002EMDContextAccessible_002E_007Bctor_007D(&mDContextAccessible);
			MDContext* ptr = (MDContext*)(*(ulong*)(*(long*)(&mDContextAccessible) + 16));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			int result;
			try
			{
				MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
				long num = 0L;
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, long*, int>)(*(ulong*)(*(long*)ptr2 + 24)))((nint)ptr2, ptr, &num);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				result = (int)num;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			return result;
		}
	}

	public unsafe static string CurrentDatabaseName
	{
		get
		{
			//IL_0011: Expected I, but got I8
			//IL_0050: Expected I, but got I8
			//IL_005a: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
			global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
			MDContext* ptr = (MDContext*)(*(ulong*)(*(long*)(&sessionAccessible) + 16));
			if (ptr != null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				string result;
				try
				{
					result = get_CurrentDatabaseNameImpl(global::_003CModule_003E.MDContext_002EGetPCSession(ptr), global::_003CModule_003E.MDContext_002EGetExecCtx(ptr));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
					throw;
				}
				global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
				return result;
			}
			PCExecutionContext* a_ = (PCExecutionContext*)(*(ulong*)(*(long*)(&sessionAccessible) + 8));
			return get_CurrentDatabaseNameImpl((PCSession*)(*(ulong*)(*(ulong*)(&sessionAccessible))), a_);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1706:ShortAcronymsShouldBeUppercase")]
	public unsafe static string CurrentServerID
	{
		get
		{
			//IL_0011: Expected I, but got I8
			//IL_004b: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
			global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
			MDContext* ptr = (MDContext*)(*(ulong*)(*(long*)(&sessionAccessible) + 16));
			if (ptr != null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				string result;
				try
				{
					result = get_CurrentServerIDImpl(global::_003CModule_003E.MDContext_002EGetPCSession(ptr));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
					throw;
				}
				global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
				return result;
			}
			return get_CurrentServerIDImpl((PCSession*)(*(ulong*)(*(ulong*)(&sessionAccessible))));
		}
	}

	public static void TraceEvent(int eventSubclass, int numberData, string textData)
	{
		PXMGDOMUtils.ContextTraceEvent(eventSubclass, numberData, textData);
	}

	public unsafe static void CheckCancelled()
	{
		//IL_001a: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDContextPolicy.SessionAccessible sessionAccessible);
		global::_003CModule_003E.MDContextPolicy_002ESessionAccessible_002E_007Bctor_007D(&sessionAccessible);
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		int num = global::_003CModule_003E.PCExecutionContext_002ECheckThreadCancelled((PCExecutionContext*)(*(ulong*)(*(long*)(&sessionAccessible) + 8)));
		if (num < 0)
		{
			throw new AdomdException(num, revertToErrorCount);
		}
	}

	private unsafe static string get_CurrentServerIDImpl(PCSession* A_0)
	{
		//IL_0019: Expected I, but got I8
		//IL_0033: Expected I, but got I8
		//IL_0046->IL004b: Incompatible stack types: I vs Ref
		if (A_0 == null)
		{
			throw new ArgumentException();
		}
		PCServer* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCServer*>)(*(ulong*)(*(long*)A_0 + 488)))((nint)A_0);
		if (ptr == null)
		{
			throw new ArgumentException();
		}
		PFString* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 160)))((nint)ptr);
		return new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr2) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr2)));
	}

	private unsafe static string get_CurrentDatabaseNameImpl(PCSession* A_0, PCExecutionContext* A_1)
	{
		//Discarded unreachable code: IL_0095
		//IL_002f: Expected I, but got I8
		//IL_004e: Expected I, but got I8
		//IL_006f->IL0074: Incompatible stack types: I vs Ref
		if (A_0 == null)
		{
			throw new ArgumentException();
		}
		if (A_1 == null)
		{
			throw new ArgumentException();
		}
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
		string result;
		try
		{
			int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PCExecutionContext_002EGetStringAlloc(A_1), null);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*, int>)(*(ulong*)(*(long*)A_0 + 752)))((nint)A_0, &pFString);
			if (num2 < 0)
			{
				throw new AdomdException(num2, revertToErrorCount);
			}
			result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString)) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString))));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
			throw;
		}
		global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
		return result;
	}
}
