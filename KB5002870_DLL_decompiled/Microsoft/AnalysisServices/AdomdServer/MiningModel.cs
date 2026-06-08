using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningModel : IDisposable, IMetadataObject
{
	internal PropertyCollection properties;

	internal MiningContentNodeCollection content;

	internal MiningModelColumnCollection columns;

	internal InternalObject m_parentMM;

	internal MiningAttributeCollection m_Attributes;

	internal InternalObject m_NavHelper;

	internal MiningStructure parentObject;

	public PropertyCollection Properties => properties;

	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods")]
	public unsafe MiningAttributeCollection Attributes
	{
		get
		{
			//IL_002d: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			MiningAttributeCollection attributes;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				if (m_Attributes == null)
				{
					m_Attributes = new MiningAttributeCollection(this, (ASMiningModel*)(*(ulong*)(&pFComPtr_003CASMiningModel_003E)), MiningFeatureSelection.All);
				}
				attributes = m_Attributes;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return attributes;
		}
	}

	public unsafe long TrainingSetSize
	{
		get
		{
			//Discarded unreachable code: IL_009b
			//IL_0058: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			long result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
					long num = 0L;
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					_PFNoAddRefReleaseOnPFComPtr_003CASMiningModel_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E));
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, long*, int>)(*(ulong*)(*(long*)ptr3 + 824)))((nint)ptr3, ptr2, &num);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					result = num;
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe string Filter
	{
		get
		{
			//IL_003e->IL0043: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			string result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				PFString* ptr = global::_003CModule_003E.PCMiningModel_002EGetFilter(global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E))));
				result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe MiningParameterCollection Parameters
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			MiningParameterCollection result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				result = new MiningParameterCollection(global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002EPEAVASMiningModel_0040_0040((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe MiningModelColumnCollection Columns
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			MiningModelColumnCollection result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				if (null == columns)
				{
					columns = new MiningModelColumnCollection(this, global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002EPEAVASMiningModel_0040_0040((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				}
				result = columns;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe MiningContentNodeCollection Content
	{
		get
		{
			//IL_003d: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			MiningContentNodeCollection result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					m_NavHelper.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					if (global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_003D_003D((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E), null))
					{
						InitializeNavigator();
						m_NavHelper.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					}
					if (content == null)
					{
						content = new MiningContentNodeCollection(this, global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002EPEAVDMNavigationHelper_0040_0040((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)), global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E))));
					}
					result = content;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe bool AllowDrillThrough
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			bool result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				result = Convert.ToBoolean(global::_003CModule_003E.PCMiningModel_002EIsDrillthroughEnabled(global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe DateTime LastProcessed
	{
		get
		{
			//Discarded unreachable code: IL_00b5
			//IL_0074: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			DateTime result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				bool flag = false;
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = global::_003CModule_003E.ASMiningModel_002EIsProcessed((ASMiningModel*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), &flag);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				if (!flag)
				{
					AdomdException ex = new AdomdException(-1055522770);
					_PFNoAddRefReleaseOnPFComPtr_003CASMiningModel_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E));
					ex.AddLastErrorNote(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_07NKBDFPMI_0040strName_003F_0024AA_0040)), new string((char*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 144)))((nint)ptr))));
					throw ex;
				}
				result = DateTime.FromFileTime(global::_003CModule_003E.PCMiningModel_002EGetLastProcessed(global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe DateTime LastUpdated
	{
		get
		{
			//IL_0035: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			DateTime result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				PCMiningModel* intPtr = global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				result = DateTime.FromFileTime(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)intPtr + 240)))((nint)intPtr));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe MiningStructure Parent
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			MiningStructure result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				if (parentObject == null)
				{
					MiningStructure miningStructure = new MiningStructure();
					miningStructure.m_parentMS.SetObjectPtr((global::IUnknown*)global::_003CModule_003E.ASMiningModel_002EGetMiningStructure((ASMiningModel*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E))));
					parentObject = miningStructure;
				}
				result = parentObject;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe DateTime Created
	{
		get
		{
			//IL_0035: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			DateTime result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				PCMiningModel* intPtr = global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				result = DateTime.FromFileTime(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)intPtr + 224)))((nint)intPtr));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe bool IsProcessed
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//Discarded unreachable code: IL_005f
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			bool result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				bool value = false;
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = global::_003CModule_003E.ASMiningModel_002EIsProcessed((ASMiningModel*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), &value);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result = Convert.ToBoolean(value);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe string Algorithm
	{
		get
		{
			//Discarded unreachable code: IL_014d
			//IL_004a: Expected I, but got I8
			//IL_008a: Expected I, but got I8
			//IL_00c1: Expected I, but got I8
			//IL_00e2->IL00e7: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			string result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CIDMAlgorithmMetadata_003E pFComPtr_003CIDMAlgorithmMetadata_003E);
				global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bctor_007D(&pFComPtr_003CIDMAlgorithmMetadata_003E);
				try
				{
					_PFNoAddRefReleaseOnPFComPtr_003CASMiningModel_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E));
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMAlgorithmMetadata**, int>)(*(ulong*)(*(long*)ptr + 840)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_0026((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E)));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					MDContext* ptr2 = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr2);
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
						global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
						try
						{
							int num2 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr2))), null);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
							int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, long*, int>)(*(ulong*)(*(long*)ptr3 + 32)))((nint)ptr3, global::_003CModule_003E.PCToDMContextPtr(global::_003CModule_003E.MDContext_002EGetExecCtx(ptr2)), global::_003CModule_003E.PFToDMStringPtr(&pFString));
							if (num3 < 0)
							{
								throw new AdomdException(num3, revertToErrorCount);
							}
							result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString))));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
							throw;
						}
						global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D(&pFComPtr_003CIDMAlgorithmMetadata_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	public unsafe string Description
	{
		get
		{
			//IL_004c->IL0051: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			string result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E))))) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)))))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			string result;
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CASMiningModel_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E));
				ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference;
				if (0L != (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 144)))((nint)ptr)))
				{
					_PFNoAddRefReleaseOnPFComPtr_003CASMiningModel_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E));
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
			return result;
		}
	}

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalObject parentMM = m_parentMM;
			if (null != parentMM)
			{
				parentMM.Dispose(fDestruction: false);
				m_parentMM = null;
			}
			PropertyCollection propertyCollection = properties;
			if (null != propertyCollection)
			{
				propertyCollection.Dispose(fDestruction: false);
				properties = null;
			}
			MiningContentNodeCollection miningContentNodeCollection = content;
			if (null != miningContentNodeCollection)
			{
				miningContentNodeCollection.Dispose(fDestruction: false);
				content = null;
			}
			MiningModelColumnCollection miningModelColumnCollection = columns;
			if (null != miningModelColumnCollection)
			{
				miningModelColumnCollection.Dispose(fDestruction: false);
				columns = null;
			}
			InternalObject navHelper = m_NavHelper;
			if (null != navHelper)
			{
				navHelper.Dispose(fDestruction: false);
				m_NavHelper = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public unsafe MiningContentNode GetNodeFromUniqueName(string uniqueName)
	{
		//IL_003d: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
		global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
		MiningContentNode result;
		try
		{
			m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
			global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			try
			{
				m_NavHelper.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
				if (global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_003D_003D((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E), null))
				{
					InitializeNavigator();
					m_NavHelper.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
				}
				if (uniqueName == null)
				{
					goto IL_0097;
				}
				MiningContentNodeCollection miningContentNodeCollection = new MiningContentNodeCollection(this, global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002EPEAVDMNavigationHelper_0040_0040((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)), global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E))), uniqueName);
				if (miningContentNodeCollection.m_parent.Count <= 0)
				{
					goto IL_0097;
				}
				result = miningContentNodeCollection.m_parent.GetItem(0) as MiningContentNode;
				goto end_IL_0022;
				IL_0097:
				result = null;
				end_IL_0022:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
		return result;
	}

	public unsafe MiningAttributeCollection GetAttributes(MiningFeatureSelection filter)
	{
		//IL_0048: Expected I, but got I8
		//IL_0030: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
		global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
		MiningAttributeCollection result;
		try
		{
			m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
			if (filter == MiningFeatureSelection.All)
			{
				if (m_Attributes == null)
				{
					m_Attributes = new MiningAttributeCollection(this, (ASMiningModel*)(*(ulong*)(&pFComPtr_003CASMiningModel_003E)), MiningFeatureSelection.All);
				}
				result = m_Attributes;
			}
			else
			{
				result = new MiningAttributeCollection(this, (ASMiningModel*)(*(ulong*)(&pFComPtr_003CASMiningModel_003E)), filter);
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
		return result;
	}

	public unsafe MiningAttribute FindAttribute(int attributeIndex)
	{
		//Discarded unreachable code: IL_0161
		//IL_0028: Expected I, but got I8
		//IL_0076: Expected I, but got I8
		//IL_00a5: Expected I, but got I8
		MiningAttribute miningAttribute = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		if (attributeIndex != -1)
		{
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
			try
			{
				DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
				global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
				try
				{
					m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
					try
					{
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, ASMiningModel*, DMAttributesHelper**, int>)(*(ulong*)(*(long*)ptr2 + 56)))((nint)ptr2, global::_003CModule_003E.MDContext_002EGetExecCtx(ptr), global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002EPEAVASMiningModel_0040_0040((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						long num2 = 0L;
						_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
						int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int>)(*(ulong*)(*(long*)ptr3 + 504)))((nint)ptr3, &num2);
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						if (attributeIndex >= 0 && attributeIndex < num2)
						{
							miningAttribute = new MiningAttribute(attributeIndex);
							miningAttribute.m_parent.SetObjectPtr((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002EPEAVDMAttributesHelper_0040_0040((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
							miningAttribute.parentModel = this;
							goto IL_00f1;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
						throw;
					}
					goto end_IL_0032;
					IL_00f1:
					global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
					goto IL_0108;
					end_IL_0032:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
					throw;
				}
				goto end_IL_0018;
				IL_0108:
				global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
				goto IL_011f;
				end_IL_0018:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			try
			{
				try
				{
					try
					{
						throw new ArgumentException();
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
		}
		goto IL_015f;
		IL_011f:
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		goto IL_015f;
		IL_015f:
		return miningAttribute;
	}

	public AttributeStats GetAttributeSimpleStatistics(int attributeIndex)
	{
		return GetAttributeStatistics(attributeIndex, fIncludeStates: false);
	}

	public AttributeStats GetAttributeFullStatistics(int attributeIndex)
	{
		return GetAttributeStatistics(attributeIndex, fIncludeStates: true);
	}

	internal MiningModel()
	{
		m_parentMM = new InternalObject();
		m_NavHelper = new InternalObject();
		properties = new PropertyCollection();
		parentObject = null;
		columns = null;
	}

	internal unsafe void InitializeNavigator()
	{
		//IL_0041: Expected I, but got I8
		//IL_006d: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
		try
		{
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
			try
			{
				m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
				PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
				DMObjectUtils* ptr3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
				try
				{
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, ASMiningModel*, DMNavigationHelper**, int>)(*(ulong*)(*(long*)ptr3 + 48)))((nint)ptr3, ptr2, global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002EPEAVASMiningModel_0040_0040((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					m_NavHelper.SetObjectPtr((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002EPEAVDMNavigationHelper_0040_0040((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		try
		{
			try
			{
				try
				{
					return;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
	}

	private unsafe AttributeStats GetAttributeStatistics(int in_nAtt, [MarshalAs(UnmanagedType.U1)] bool fIncludeStates)
	{
		//Discarded unreachable code: IL_0513
		//IL_041e: Expected I, but got I8
		//IL_041e: Expected I, but got I8
		//IL_00a0: Expected I, but got I8
		//IL_00ec: Expected I, but got I8
		//IL_011e: Expected I, but got I8
		//IL_0171: Expected I, but got I8
		//IL_01e4: Expected I, but got I8
		//IL_01ad: Expected I, but got I8
		//IL_0457: Expected I, but got I8
		//IL_0457: Expected I, but got I8
		//IL_028b: Expected I, but got I8
		//IL_0314: Expected I, but got I8
		//IL_035a: Expected I, but got I8
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		AttributeStats result = new AttributeStats
		{
			Attribute = in_nAtt,
			Min = 0.0,
			Max = 0.0,
			ExistingSupport = 0.0,
			ExistingProbability = 0.0,
			ExistingAdjustedProbability = 0.0,
			States = 0,
			StateStatistics = null
		};
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		if (in_nAtt != -1)
		{
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMAttributesHelper_003E pFComPtr_003CDMAttributesHelper_003E);
			try
			{
				DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
				global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
				try
				{
					m_parentMM.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
					PCExecutionContext* ptr3 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
					global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMAttributesHelper_003E);
					try
					{
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, ASMiningModel*, DMAttributesHelper**, int>)(*(ulong*)(*(long*)ptr2 + 56)))((nint)ptr2, ptr3, global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002EPEAVASMiningModel_0040_0040((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_0026((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						long num2 = 0L;
						_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
						int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int>)(*(ulong*)(*(long*)ptr4 + 504)))((nint)ptr4, &num2);
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						if (in_nAtt >= 0 && in_nAtt < num2)
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMNavigationHelper_003E pFComPtr_003CDMNavigationHelper_003E);
							global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMNavigationHelper_003E);
							try
							{
								System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMDistributionHelper_003E pFComPtr_003CDMDistributionHelper_003E);
								global::_003CModule_003E.PFComPtr_003CDMDistributionHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMDistributionHelper_003E);
								try
								{
									if (fIncludeStates)
									{
										m_NavHelper.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
										if (global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_003D_003D((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E), null))
										{
											InitializeNavigator();
											m_NavHelper.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_0026((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E)));
										}
										_PFNoAddRefReleaseOnPFComPtr_003CDMNavigationHelper_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMNavigationHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMNavigationHelper_003E*)(&pFComPtr_003CDMNavigationHelper_003E));
										int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMDistributionHelper**, int>)(*(ulong*)(*(long*)ptr5 + 464)))((nint)ptr5, global::_003CModule_003E.PFComPtrWithParent_003CDMDistributionHelper_003E_002E_0026((PFComPtrWithParent_003CDMDistributionHelper_003E*)(&pFComPtr_003CDMDistributionHelper_003E)));
										if (num4 < 0)
										{
											throw new AdomdException(num4, revertToErrorCount);
										}
									}
									System.Runtime.CompilerServices.Unsafe.SkipInit(out __MIDL___MIDL_itf_dmalgo_0000_0000_0005 _MIDL___MIDL_itf_dmalgo_0000_0000_);
									System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 64)) = 0L;
									try
									{
										_PFNoAddRefReleaseOnPFComPtr_003CDMAttributesHelper_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CDMAttributesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMAttributesHelper_003E*)(&pFComPtr_003CDMAttributesHelper_003E));
										int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, __MIDL___MIDL_itf_dmalgo_0000_0000_0005*, int>)(*(ulong*)(*(long*)ptr6 + 544)))((nint)ptr6, in_nAtt, &_MIDL___MIDL_itf_dmalgo_0000_0000_);
										if (num5 < 0)
										{
											throw new AdomdException(num5, revertToErrorCount);
										}
										result.Min = System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 16));
										result.Max = System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 24));
										result.ExistingSupport = System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 32));
										result.ExistingProbability = System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 40));
										result.ExistingAdjustedProbability = System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, double>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 48));
										result.States = System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 56));
										if (fIncludeStates)
										{
											StateStats[] array = new StateStats[System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 56))];
											array.Initialize();
											StateStats[] array2 = array;
											System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
											global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
											try
											{
												for (uint num6 = 0u; num6 < (uint)System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 56)); num6++)
												{
													MiningValueType valueType = MiningValueType.Missing;
													long num7 = num6;
													__MIDL___MIDL_itf_dmalgo_0000_0000_0003* ptr7 = (__MIDL___MIDL_itf_dmalgo_0000_0000_0003*)(num7 * 56 + System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 64)));
													array2[num6].Value = null;
													array2[num6].Support = *(double*)((ulong)(nint)ptr7 + 8uL);
													array2[num6].Variance = *(double*)((ulong)(nint)ptr7 + 16uL);
													array2[num6].Probability = *(double*)((ulong)(nint)ptr7 + 24uL);
													array2[num6].AdjustedProbability = *(double*)((ulong)(nint)ptr7 + 32uL);
													array2[num6].ProbabilityVariance = *(double*)((ulong)(nint)ptr7 + 40uL);
													_PFNoAddRefReleaseOnPFComPtr_003CDMDistributionHelper_003E* ptr8 = global::_003CModule_003E.PFComPtrWithParent_003CDMDistributionHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMDistributionHelper_003E*)(&pFComPtr_003CDMDistributionHelper_003E));
													int num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, __MIDL___MIDL_itf_dmalgo_0000_0000_0005*, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr8 + 456)))((nint)ptr8, 5L, &_MIDL___MIDL_itf_dmalgo_0000_0000_, num7, &pFVariant);
													if (num8 < 0)
													{
														throw new AdomdException(num8, revertToErrorCount);
													}
													if (!global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)(&pFVariant)))
													{
														valueType = (MiningValueType)global::_003CModule_003E.PFVariantBase_002EGetI4((PFVariantBase*)(&pFVariant));
													}
													_PFNoAddRefReleaseOnPFComPtr_003CDMDistributionHelper_003E* ptr9 = global::_003CModule_003E.PFComPtrWithParent_003CDMDistributionHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMDistributionHelper_003E*)(&pFComPtr_003CDMDistributionHelper_003E));
													int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, __MIDL___MIDL_itf_dmalgo_0000_0000_0005*, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr9 + 456)))((nint)ptr9, 1L, &_MIDL___MIDL_itf_dmalgo_0000_0000_, num7, &pFVariant);
													if (num9 < 0)
													{
														throw new AdomdException(num9, revertToErrorCount);
													}
													if (!global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)(&pFVariant)))
													{
														MiningValue miningValue = new MiningValue();
														miningValue.m_value = PXMGDOMUtils.ConvertVariantToRuntime(ptr, &pFVariant);
														miningValue.m_index = uint.MaxValue;
														miningValue.m_valueType = valueType;
														DMStateValue* ptr10 = (DMStateValue*)ptr7;
														if (global::_003CModule_003E.DMStateValue_002EIsIndex((DMStateValue*)ptr7))
														{
															miningValue.m_index = global::_003CModule_003E.DMStateValue_002EIndexVal((DMStateValue*)ptr7);
														}
														else if (global::_003CModule_003E.DMStateValue_002EIsMissing((DMStateValue*)ptr7))
														{
															miningValue.m_index = 0u;
														}
														array2[num6].Value = miningValue;
													}
												}
												result.StateStatistics = array2;
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
												throw;
											}
											global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
										}
									}
									catch (Exception)
									{
										if (System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 64)) != 0L)
										{
											PFIAllocator* ptr11 = global::_003CModule_003E.PCExecutionContext_002EGetVectorAlloc(ptr3);
											((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, void>)(*(ulong*)(*(long*)ptr11 + 40)))((nint)ptr11, (void*)System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 64)));
											System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 64)) = 0L;
										}
										throw;
									}
									catch
									{
										throw;
									}
									if (System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 64)) != 0L)
									{
										PFIAllocator* ptr12 = global::_003CModule_003E.PCExecutionContext_002EGetVectorAlloc(ptr3);
										((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void*, void>)(*(ulong*)(*(long*)ptr12 + 40)))((nint)ptr12, (void*)System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, ulong>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 64)));
										System.Runtime.CompilerServices.Unsafe.As<__MIDL___MIDL_itf_dmalgo_0000_0000_0005, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref _MIDL___MIDL_itf_dmalgo_0000_0000_, 64)) = 0L;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDistributionHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDistributionHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDistributionHelper_003E);
									throw;
								}
								global::_003CModule_003E.PFComPtr_003CDMDistributionHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMDistributionHelper_003E);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMNavigationHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMNavigationHelper_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CDMNavigationHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMNavigationHelper_003E);
							goto IL_049d;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
						throw;
					}
					goto end_IL_00aa;
					IL_049d:
					global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMAttributesHelper_003E);
					goto IL_04b4;
					end_IL_00aa:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
					throw;
				}
				goto end_IL_008f;
				IL_04b4:
				global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
				goto IL_04cb;
				end_IL_008f:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			try
			{
				try
				{
					try
					{
						throw new ArgumentException();
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMAttributesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMAttributesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMAttributesHelper_003E);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
		}
		throw new ArgumentException();
		IL_04cb:
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		return result;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
