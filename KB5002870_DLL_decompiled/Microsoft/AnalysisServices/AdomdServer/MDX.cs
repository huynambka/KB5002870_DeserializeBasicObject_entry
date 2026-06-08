using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Naming", "CA1705:LongAcronymsShouldBePascalCased")]
public sealed class MDX
{
	[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
	public enum DrilldownMemberFlags
	{
		[SuppressMessage("Microsoft.Naming", "CA1705:LongAcronymsShouldBePascalCased")]
		RECURSIVE,
		INCLUDE_CALC_MEMBERS
	}

	[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix")]
	public enum GenerateFlags
	{
		[SuppressMessage("Microsoft.Naming", "CA1705:LongAcronymsShouldBePascalCased")]
		ALL
	}

	public unsafe static Set CrossJoin(Set set1, Set set2)
	{
		//Discarded unreachable code: IL_0101
		//IL_001f: Expected I, but got I8
		//IL_0086: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		Set result;
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E2);
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E2);
				try
				{
					set1.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
					set2.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E2)));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E3);
					global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E3);
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet*, MDSet*, MDSet**, int>)(*(ulong*)(*(long*)ptr2 + 32)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E2)), global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E3)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						result = new Set(global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E3)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E3);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E3);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E2);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E2);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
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

	public unsafe static Set Filter(Set set, Expression expression)
	{
		//Discarded unreachable code: IL_0101
		//IL_001f: Expected I, but got I8
		//IL_0086: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		Set result;
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
				global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
				try
				{
					set.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
					expression.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E2);
					global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E2);
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet*, MDFormula*, MDSet**, int>)(*(ulong*)(*(long*)ptr2 + 40)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E2)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						result = new Set(global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E2)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E2);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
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

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly")]
	public unsafe static Set StrToSet(string @string)
	{
		//Discarded unreachable code: IL_00a4
		//IL_001f: Expected I, but got I8
		//IL_0057: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		Set result;
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			ref byte reference = ref *(byte*)@string;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
				try
				{
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, ushort*, MDSet**, int>)(*(ulong*)(*(long*)ptr2 + 48)))((nint)ptr2, ptr, (ushort*)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					result = new Set(global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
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

	public unsafe static ValueType Aggregate(Set set, params Expression[] expression)
	{
		//Discarded unreachable code: IL_0129
		//IL_002a: Expected I, but got I8
		//IL_0098: Expected I, but got I8
		//IL_00b7: Expected I, but got I8
		if ((nint)expression.LongLength > 1)
		{
			throw new ArgumentException();
		}
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		ValueType result;
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
			try
			{
				set.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
				global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
				try
				{
					if ((nint)1 == (nint)expression.LongLength)
					{
						expression[0].m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)));
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E);
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E);
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet*, MDFormula*, MDScalar**, int>)(*(ulong*)(*(long*)ptr2 + 56)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						result = PXMGDOMUtils.ConvertScalarToRuntime(ptr, global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)) + 16uL)), global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002EPEAVMDScalar_0040_0040((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E))) as ValueType;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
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

	public unsafe static Set DrilldownMember(Set set1, Set set2, params object[] parameters)
	{
		//Discarded unreachable code: IL_01ce
		//IL_002a: Expected I, but got I8
		//IL_013c: Expected I, but got I8
		if ((nint)parameters.LongLength > 1)
		{
			throw new ArgumentException();
		}
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		Set result;
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
			try
			{
				set1.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E2);
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E2);
				try
				{
					set2.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E2)));
					bool flag = false;
					bool flag2 = false;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
					try
					{
						if ((nint)parameters.LongLength > 0)
						{
							if ((object)typeof(DrilldownMemberFlags) == parameters[0].GetType())
							{
								int num = (int)(DrilldownMemberFlags)(DrilldownMemberFlags)parameters[0];
								flag = num == 0;
								flag2 = num == 1;
							}
							else
							{
								PXMGDOMUtils.ConvertRuntimeToFormula(ptr, parameters[0], global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)));
							}
						}
						int num2 = parameters.Length;
						if (num2 > 1)
						{
							int num3 = (int)(DrilldownMemberFlags)(DrilldownMemberFlags)parameters[1];
							flag = num3 == 0;
							flag2 = num3 == 1;
						}
						if (num2 > 2)
						{
							int num4 = (int)(DrilldownMemberFlags)(DrilldownMemberFlags)parameters[2];
							flag = num4 == 0;
							flag2 = num4 == 1;
						}
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E3);
						global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E3);
						try
						{
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet*, MDSet*, MDFormula*, byte, byte, MDSet**, int>)(*(ulong*)(*(long*)ptr2 + 64)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E2)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)), flag ? ((byte)1) : ((byte)0), flag2 ? ((byte)1) : ((byte)0), global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E3)));
							if (num5 < 0)
							{
								throw new AdomdException(num5, revertToErrorCount);
							}
							result = new Set(global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E3)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E3);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E3);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E2);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E2);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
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

	public unsafe static MDXValue Generate(Set set, params object[] parameters)
	{
		//Discarded unreachable code: IL_018a
		//IL_0033: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		int num = parameters.Length;
		if (1 <= num && num <= 2)
		{
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			MDXValue result;
			try
			{
				MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
				global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
				try
				{
					PXMGDOMUtils.ConvertRuntimeToFormula(ptr, set, global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E2);
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E2);
					try
					{
						PXMGDOMUtils.ConvertRuntimeToFormula(ptr, parameters[0], global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E2)));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E3);
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E3);
						try
						{
							bool flag = false;
							if ((nint)parameters.LongLength == 2)
							{
								if ((object)typeof(GenerateFlags) == parameters[1].GetType())
								{
									_ = ref (GenerateFlags)(GenerateFlags)parameters[1];
									flag = true;
								}
								else
								{
									PXMGDOMUtils.ConvertRuntimeToFormula(ptr, parameters[1], global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E3)));
								}
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E4);
							global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E4);
							try
							{
								long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
								int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFormula*, MDFormula*, MDFormula*, byte, MDFormula**, int>)(*(ulong*)(*(long*)ptr2 + 72)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E2)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E3)), flag ? ((byte)1) : ((byte)0), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E4)));
								if (num2 < 0)
								{
									throw new AdomdException(num2, revertToErrorCount);
								}
								result = PXMGDOMUtils.ConvertFormulaToRuntime(ptr, typeof(MDXValue), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E4))) as MDXValue;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E4);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E4);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E3);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E3);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E2);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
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
		throw new ArgumentException();
	}

	public unsafe static Member ParallelPeriod(params object[] parameters)
	{
		//Discarded unreachable code: IL_016a
		//IL_0030: Expected I, but got I8
		//IL_00c1: Expected I, but got I8
		int num = parameters.Length;
		if (0 <= num && num <= 3)
		{
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			Member result;
			try
			{
				MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
				global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E2);
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E2);
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E3);
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E3);
						try
						{
							if (1 <= (nint)parameters.LongLength)
							{
								PXMGDOMUtils.ConvertRuntimeToFormula(ptr, parameters[0], global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)));
							}
							if (2 <= (nint)parameters.LongLength)
							{
								PXMGDOMUtils.ConvertRuntimeToFormula(ptr, parameters[1], global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E2)));
							}
							if (3 <= (nint)parameters.LongLength)
							{
								PXMGDOMUtils.ConvertRuntimeToFormula(ptr, parameters[2], global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E3)));
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E4);
							global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E4);
							try
							{
								long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
								int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFormula*, MDFormula*, MDFormula*, MDFormula**, int>)(*(ulong*)(*(long*)ptr2 + 80)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E2)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E3)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E4)));
								if (num2 < 0)
								{
									throw new AdomdException(num2, revertToErrorCount);
								}
								result = PXMGDOMUtils.ConvertFormulaToRuntime(ptr, typeof(Member), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E4))) as Member;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E4);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E4);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E3);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E3);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E2);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E2);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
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
		throw new ArgumentException();
	}

	internal unsafe static Set GetLevelMembersSet(Level in_mpLevel, [MarshalAs(UnmanagedType.U1)] bool fCalculatedMembers)
	{
		//Discarded unreachable code: IL_00d1
		//IL_0028: Expected I, but got I8
		//IL_006d: Expected I, but got I8
		if (in_mpLevel == null)
		{
			throw new ArgumentException();
		}
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		Set result;
		try
		{
			MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFLevel_003E pFComPtr_003CMDFLevel_003E);
			global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bctor_007D(&pFComPtr_003CMDFLevel_003E);
			try
			{
				in_mpLevel.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFLevel_003E_002E_0026((PFComPtrWithParent_003CMDFLevel_003E*)(&pFComPtr_003CMDFLevel_003E)));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
				try
				{
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFLevel*, byte, MDSet**, int>)(*(ulong*)(*(long*)ptr2 + 200)))((nint)ptr2, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDFLevel_003E_002E_002EPEAVMDFLevel_0040_0040((PFComPtrWithParent_003CMDFLevel_003E*)(&pFComPtr_003CMDFLevel_003E)), fCalculatedMembers ? ((byte)1) : ((byte)0), global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
					if (num < 0)
					{
						throw new AdomdException(num, revertToErrorCount);
					}
					result = new Set(global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFLevel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFLevel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFLevel_003E);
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

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
	private unsafe static MDXValue CalculateFormula(MDFormula* in_pFormula)
	{
		//Discarded unreachable code: IL_008a
		//IL_003f: Expected I, but got I8
		if (in_pFormula == null)
		{
			throw new ArgumentException();
		}
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		MDXValue result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDValue_003E pFComPtr_003CMDValue_003E);
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bctor_007D(&pFComPtr_003CMDValue_003E);
			try
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDValue**, int>)(*(ulong*)(*(long*)in_pFormula + 536)))((nint)in_pFormula, ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result = new MDXValue(global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002EPEAVMDValue_0040_0040((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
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

	private MDX()
	{
	}
}
