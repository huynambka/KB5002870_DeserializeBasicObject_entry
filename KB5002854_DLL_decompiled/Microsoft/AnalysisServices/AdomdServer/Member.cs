using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class Member : IDisposable, IMetadataObject
{
	internal Level m_mpParentLevel;

	internal Member m_mpParentMember;

	internal MemberCollection m_mpChildren;

	internal InternalObject m_MDMember;

	public unsafe Member Parent
	{
		get
		{
			//Discarded unreachable code: IL_0125
			//IL_002b: Expected I, but got I8
			//IL_00b9: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			Member result;
			if (null == m_mpParentMember)
			{
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				MDXUtils* ptr2;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
				try
				{
					ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
					global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
					try
					{
						m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
						if (global::_003CModule_003E.MDMember_002EIsNull((MDMember*)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002D_003E((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E))))
						{
							result = null;
							goto IL_0069;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
						throw;
					}
					goto end_IL_001b;
					IL_0069:
					global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
					goto IL_0080;
					end_IL_001b:;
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
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E2);
						global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E2);
						try
						{
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember*, MDMember**, int>)(*(ulong*)(*(long*)ptr2 + 248)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E2)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							m_mpParentMember = new Member(global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E2)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E2);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E2);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
					throw;
				}
				global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			}
			return m_mpParentMember;
			IL_0080:
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
			return result;
		}
	}

	public unsafe MemberTypeEnum Type
	{
		get
		{
			//Discarded unreachable code: IL_0255
			//IL_0063: Expected I, but got I8
			//IL_0097: Expected I, but got I8
			//IL_00bf: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
			try
			{
				m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
				if (!global::_003CModule_003E.MDMember_002EIsNull((MDMember*)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002D_003E((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E))))
				{
					goto IL_0044;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return MemberTypeEnum.Unknown;
			IL_01ae:
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDIMember_003E pFComPtr_003CMDIMember_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			try
			{
				try
				{
					global::_003CModule_003E.PFComPtr_003CMDIMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDIMember_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return MemberTypeEnum.All;
			IL_0044:
			try
			{
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					int num = 0;
					global::_003CModule_003E.PFComPtr_003CMDIMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDIMember_003E);
					try
					{
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember*, MDIMember**, int>)(*(ulong*)(*(long*)ptr2 + 352)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDIMember_003E_002E_0026((PFComPtrWithParent_003CMDIMember_003E*)(&pFComPtr_003CMDIMember_003E)));
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						_PFNoAddRefReleaseOnPFComPtr_003CMDIMember_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CMDIMember_003E_002E_002D_003E((PFComPtrWithParent_003CMDIMember_003E*)(&pFComPtr_003CMDIMember_003E));
						int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int*, int>)(*(ulong*)(*(long*)ptr3 + 64)))((nint)ptr3, &num);
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						switch (num)
						{
						case 0:
							break;
						default:
							goto IL_0106;
						case 4:
							goto IL_013e;
						case 3:
							goto IL_0176;
						case 2:
							goto IL_01ae;
						case 1:
							goto IL_01e6;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDIMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDIMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDIMember_003E);
						throw;
					}
					goto end_IL_0053;
					IL_0106:
					global::_003CModule_003E.PFComPtr_003CMDIMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDIMember_003E);
					goto IL_011d;
					end_IL_0053:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
					throw;
				}
				goto end_IL_0044;
				IL_011d:
				global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
				goto IL_0134;
				end_IL_0044:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			try
			{
				try
				{
					global::_003CModule_003E.PFComPtr_003CMDIMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDIMember_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return MemberTypeEnum.Unknown;
			IL_013e:
			try
			{
				try
				{
					global::_003CModule_003E.PFComPtr_003CMDIMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDIMember_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return MemberTypeEnum.Formula;
			IL_0134:
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return MemberTypeEnum.Unknown;
			IL_0176:
			try
			{
				try
				{
					global::_003CModule_003E.PFComPtr_003CMDIMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDIMember_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return MemberTypeEnum.Measure;
			IL_01e6:
			try
			{
				try
				{
					global::_003CModule_003E.PFComPtr_003CMDIMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDIMember_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return MemberTypeEnum.Regular;
		}
	}

	public int ChildCount => GetChildren().Count;

	public unsafe string LevelName
	{
		get
		{
			//Discarded unreachable code: IL_0124
			//IL_0067: Expected I, but got I8
			//IL_0086: Expected I, but got I8
			//IL_00af: Expected I, but got I8
			//IL_00d0->IL00d5: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
			string result;
			try
			{
				m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
				if (global::_003CModule_003E.MDMember_002EIsNull((MDMember*)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002D_003E((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E))))
				{
					result = null;
					goto IL_003d;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			string result2;
			try
			{
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
					try
					{
						int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(ptr), null);
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember*, PFString*, int>)(*(ulong*)(*(long*)ptr2 + 336)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), &pFString);
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						result2 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString)) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString))));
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return result2;
			IL_003d:
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return result;
		}
	}

	public unsafe int LevelDepth
	{
		get
		{
			//Discarded unreachable code: IL_00a3
			//IL_001f: Expected I, but got I8
			//IL_005f: Expected I, but got I8
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			int result;
			try
			{
				MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
				global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
				try
				{
					m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
					long num = 0L;
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember*, long*, int>)(*(ulong*)(*(long*)ptr2 + 344)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), &num);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
					result = (int)num;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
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

	public unsafe Level ParentLevel
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
			Level result;
			if (null == m_mpParentLevel)
			{
				global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
				try
				{
					m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
					if (global::_003CModule_003E.MDMember_002EIsNull((MDMember*)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002D_003E((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E))))
					{
						result = null;
						goto IL_0048;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
					throw;
				}
				try
				{
					CubeDef currentCube_Exception = Context.CurrentCube_Exception;
					m_mpParentLevel = currentCube_Exception.GetSchemaObject(SchemaObjectType.ObjectTypeLevel, LevelName) as Level;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			}
			return m_mpParentLevel;
			IL_0048:
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return result;
		}
	}

	public unsafe string Caption
	{
		get
		{
			//Discarded unreachable code: IL_00f6
			//IL_0039: Expected I, but got I8
			//IL_0058: Expected I, but got I8
			//IL_0081: Expected I, but got I8
			//IL_00a2->IL00a7: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
			string result;
			try
			{
				m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
					try
					{
						int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(ptr), null);
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember*, PFString*, int>)(*(ulong*)(*(long*)ptr2 + 328)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), &pFString);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return result;
		}
	}

	public string Description => null;

	public unsafe sealed override string UniqueName
	{
		get
		{
			//Discarded unreachable code: IL_00f7
			//IL_0039: Expected I, but got I8
			//IL_0058: Expected I, but got I8
			//IL_0082: Expected I, but got I8
			//IL_00a3->IL00a8: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
			string result;
			try
			{
				m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
					try
					{
						int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(ptr), null);
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember*, byte, PFString*, int>)(*(ulong*)(*(long*)ptr2 + 320)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), 1, &pFString);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return result;
		}
	}

	public unsafe sealed override string Name
	{
		get
		{
			//Discarded unreachable code: IL_00f7
			//IL_0039: Expected I, but got I8
			//IL_0058: Expected I, but got I8
			//IL_0082: Expected I, but got I8
			//IL_00a3->IL00a8: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
			string result;
			try
			{
				m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
					try
					{
						int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(ptr), null);
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember*, byte, PFString*, int>)(*(ulong*)(*(long*)ptr2 + 320)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), 0, &pFString);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			return result;
		}
	}

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	private void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			InternalObject mDMember = m_MDMember;
			if (null != mDMember)
			{
				mDMember.Dispose(fDestruction: false);
				m_MDMember = null;
			}
			m_mpParentLevel = null;
			m_mpParentMember = null;
			m_mpChildren = null;
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public MemberCollection GetChildren()
	{
		if (null == m_mpChildren)
		{
			m_mpChildren = new MemberCollection(this);
		}
		return m_mpChildren;
	}

	internal unsafe Member(Tuple mpTuple)
	{
		//IL_0048: Expected I, but got I8
		//IL_0076: Expected I, but got I8
		if (mpTuple == null)
		{
			throw new ArgumentException();
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E);
		global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
		try
		{
			mpTuple.m_MDFTuple.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)));
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			try
			{
				MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
				global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
				try
				{
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFTuple*, MDMember**, int>)(*(ulong*)(*(long*)ptr2 + 216)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_002EPEAVMDFTuple_0040_0040((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					if (global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0021((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)))
					{
						throw new ArgumentException();
					}
					m_MDMember = new InternalObject((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002A((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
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
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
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
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
			throw;
		}
	}

	internal unsafe Member(MDFTuple* in_pTuple)
	{
		//IL_002e: Expected I, but got I8
		//IL_0056: Expected I, but got I8
		if (in_pTuple == null)
		{
			throw new ArgumentException();
		}
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
			try
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFTuple*, MDMember**, int>)(*(ulong*)(*(long*)ptr2 + 216)))((nint)ptr2, ptr, in_pTuple, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				if (global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0021((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)))
				{
					throw new ArgumentException();
				}
				m_MDMember = new InternalObject((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002A((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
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
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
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

	internal unsafe Member(MDMember* in_pMember)
	{
		if (in_pMember == null)
		{
			throw new ArgumentException();
		}
		m_MDMember = new InternalObject((global::IUnknown*)in_pMember);
	}

	internal unsafe Member(Level mpParentLevel, MDMember* in_pMember)
	{
		if (mpParentLevel != null && in_pMember != null)
		{
			m_mpParentLevel = mpParentLevel;
			m_MDMember = new InternalObject((global::IUnknown*)in_pMember);
			return;
		}
		throw new ArgumentException();
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
