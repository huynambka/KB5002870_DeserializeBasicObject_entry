using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningStructure : IDisposable, IMetadataObject
{
	internal PropertyCollection properties;

	internal InternalObject m_parentMS;

	public unsafe long HoldoutActualSize
	{
		get
		{
			//Discarded unreachable code: IL_00a5
			//IL_005d: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			long result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
					long value = 0L;
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					PCMiningStructure* ptr3 = global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, long*, int>)(*(ulong*)(*(long*)ptr3 + 608)))((nint)ptr3, ptr2, &value);
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					result = Convert.ToInt64(value);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
					throw;
				}
				global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public unsafe long HoldoutSeed
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			long result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				result = Convert.ToInt64(global::_003CModule_003E.PCMiningStructure_002EGetHoldoutSeed(global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public unsafe long HoldoutMaxCases
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			long result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				result = Convert.ToInt64(global::_003CModule_003E.PCMiningStructure_002EGetHoldoutMaxCases(global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public unsafe int HoldoutMaxPercent
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			int result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				result = Convert.ToInt32(global::_003CModule_003E.PCMiningStructure_002EGetHoldoutMaxPercent(global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public PropertyCollection Properties => properties;

	public unsafe MiningModelCollection MiningModels
	{
		get
		{
			//IL_0022: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			MiningModelCollection result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				result = new MiningModelCollection((ASMiningStructure*)(*(ulong*)(&pFComPtr_003CASMiningStructure_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public unsafe MiningStructureColumnCollection Columns
	{
		get
		{
			//IL_0022: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			MiningStructureColumnCollection result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				result = new MiningStructureColumnCollection((ASMiningStructure*)(*(ulong*)(&pFComPtr_003CASMiningStructure_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public unsafe DateTime LastProcessed
	{
		get
		{
			//Discarded unreachable code: IL_00b5
			//IL_0074: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			DateTime result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				bool flag = false;
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = global::_003CModule_003E.ASMiningStructure_002EIsProcessed((ASMiningStructure*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)), &flag);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				if (!flag)
				{
					AdomdException ex = new AdomdException(-1055522489);
					_PFNoAddRefReleaseOnPFComPtr_003CASMiningStructure_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E));
					ex.AddLastErrorNote(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_07NKBDFPMI_0040strName_003F_0024AA_0040)), new string((char*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 144)))((nint)ptr))));
					throw ex;
				}
				result = DateTime.FromFileTime(global::_003CModule_003E.PCMiningStructure_002EGetLastProcessed(global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public unsafe DateTime LastUpdated
	{
		get
		{
			//IL_0035: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			DateTime result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				PCMiningStructure* intPtr = global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				result = DateTime.FromFileTime(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)intPtr + 240)))((nint)intPtr));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public unsafe DateTime Created
	{
		get
		{
			//IL_0035: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			DateTime result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				PCMiningStructure* intPtr = global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				result = DateTime.FromFileTime(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)intPtr + 224)))((nint)intPtr));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public unsafe bool IsProcessed
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//Discarded unreachable code: IL_005f
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			bool result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				bool value = false;
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = global::_003CModule_003E.ASMiningStructure_002EIsProcessed((ASMiningStructure*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)), &value);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result = Convert.ToBoolean(value);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public string Caption => null;

	public unsafe string Description
	{
		get
		{
			//IL_004c->IL0051: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			string result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E))))) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.ASTxnObject_003CPCMiningStructure_003E_002EGetMajorObject((ASTxnObject_003CPCMiningStructure_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)))))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	public sealed override string UniqueName => Name;

	public unsafe sealed override string Name
	{
		get
		{
			//IL_0034: Expected I, but got I8
			//IL_0051: Expected I, but got I8
			//IL_0058->IL005d: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			string result;
			try
			{
				m_parentMS.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CASMiningStructure_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E));
				ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference;
				if (0L != (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 144)))((nint)ptr)))
				{
					_PFNoAddRefReleaseOnPFComPtr_003CASMiningStructure_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E));
					reference = ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)intPtr + 144)))((nint)intPtr));
				}
				else
				{
					reference = ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040;
				}
				result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
			return result;
		}
	}

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalObject parentMS = m_parentMS;
			if (null != parentMS)
			{
				parentMS.Dispose(fDestruction: false);
				m_parentMS = null;
			}
			PropertyCollection propertyCollection = properties;
			if (null != propertyCollection)
			{
				propertyCollection.Dispose(fDestruction: false);
				properties = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	internal MiningStructure()
	{
		m_parentMS = new InternalObject();
		properties = new PropertyCollection();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
