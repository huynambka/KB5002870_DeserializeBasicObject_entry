using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningStructureColumn : IDisposable, IMetadataObject
{
	internal PropertyCollection properties;

	internal InternalObject m_parent;

	internal object parentObject;

	internal string modelingFlags;

	internal InternalObject m_parentMiningStruct;

	public PropertyCollection Properties => properties;

	public string RelatedAttribute => null;

	public bool IsRelatedToKey
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return false;
		}
	}

	public unsafe MiningStructureColumnCollection Columns
	{
		get
		{
			//IL_0058: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
			global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
			MiningStructureColumnCollection result;
			try
			{
				m_parentMiningStruct.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
				if (Type != MiningColumnType.Table)
				{
					result = new MiningStructureColumnCollection();
				}
				else
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
					global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
					try
					{
						m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
						result = new MiningStructureColumnCollection(global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002EPEAVPCMiningStructColumn_0040_0040((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)), (ASMiningStructure*)(*(ulong*)(&pFComPtr_003CASMiningStructure_003E)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
				}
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

	public unsafe MiningColumnDistribution Distribution
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			MiningColumnDistribution result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
				result = (MiningColumnDistribution)global::_003CModule_003E._003FGetColumnDistribution_0040PCMiningStructColumn_0040_0040_0024_0024FQEBA_003FAW4PC_MiningColumnDistribution_0040_0040XZ((PCMiningStructColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			return result;
		}
	}

	public unsafe bool IsProcessed
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			//Discarded unreachable code: IL_00d6
			//IL_0039: Expected I, but got I8
			//IL_0077: Expected I, but got I8
			//IL_0077: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMStructColumn_003E pFComPtr_003CDMStructColumn_003E);
			global::_003CModule_003E.PFComPtr_003CDMStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CDMStructColumn_003E);
			bool result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMStructColumn_003E_002E_0026((PFComPtrWithParent_003CDMStructColumn_003E*)(&pFComPtr_003CDMStructColumn_003E)));
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
					global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
					try
					{
						m_parentMiningStruct.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
						bool value = false;
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, ASMiningStructure*, PCMiningStructColumn*, bool*, int>)(*(ulong*)(*(long*)ptr2 + 32)))((nint)ptr2, (ASMiningStructure*)(*(ulong*)(&pFComPtr_003CASMiningStructure_003E)), (PCMiningStructColumn*)global::_003CModule_003E.PFComPtrWithParent_003CDMStructColumn_003E_002E_002EPEAVDMStructColumn_0040_0040((PFComPtrWithParent_003CDMStructColumn_003E*)(&pFComPtr_003CDMStructColumn_003E)), &value);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CDMStructColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CDMStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CDMStructColumn_003E);
			return result;
		}
	}

	public unsafe string Flags
	{
		get
		{
			//Discarded unreachable code: IL_0239
			//IL_0047: Expected I, but got I8
			//IL_00bb: Expected I, but got I8
			//IL_00d7: Expected I, but got I8
			//IL_0129: Expected I, but got I8
			//IL_0102: Expected I, but got I8
			//IL_0197: Expected I, but got I8
			//IL_0170: Expected I, but got I8
			//IL_0145: Expected I, but got I8
			//IL_01b3: Expected I, but got I8
			if (modelingFlags == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
				global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
						PCExecutionContext* ptr3 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
						global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
						try
						{
							int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr3)), global::_003CModule_003E.PFContext_002EGetCollation(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr3)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							bool flag = true;
							uint num2 = global::_003CModule_003E.PCMiningStructColumn_002EGetColumnModeling((PCMiningStructColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
							System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort* ptr4);
							System.Runtime.CompilerServices.Unsafe.SkipInit(out long num4);
							if ((num2 & 1) != 0)
							{
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, ushort**, long*, int>)(*(ulong*)(*(long*)ptr2 + 72)))((nint)ptr2, 196L, &ptr4, &num4);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								int num5 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), ptr4, num4, null);
								if (num5 < 0)
								{
									throw new AdomdException(num5, revertToErrorCount);
								}
								flag = false;
							}
							if ((num2 & 2) != 0)
							{
								if (!flag)
								{
									int num6 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13DEFPDAGF_0040_003F_0024AA_003F0_003F_0024AA_003F_0024AA_0040), 1L, null);
									if (num6 < 0)
									{
										throw new AdomdException(num6, revertToErrorCount);
									}
								}
								int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, ushort**, long*, int>)(*(ulong*)(*(long*)ptr2 + 72)))((nint)ptr2, 197L, &ptr4, &num4);
								if (num7 < 0)
								{
									throw new AdomdException(num7, revertToErrorCount);
								}
								int num8 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), ptr4, num4, null);
								if (num8 < 0)
								{
									throw new AdomdException(num8, revertToErrorCount);
								}
								flag = false;
							}
							if ((num2 & 4) != 0)
							{
								if (!flag)
								{
									int num9 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13DEFPDAGF_0040_003F_0024AA_003F0_003F_0024AA_003F_0024AA_0040), 1L, null);
									if (num9 < 0)
									{
										throw new AdomdException(num9, revertToErrorCount);
									}
								}
								int num10 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, ushort**, long*, int>)(*(ulong*)(*(long*)ptr2 + 72)))((nint)ptr2, 268L, &ptr4, &num4);
								if (num10 < 0)
								{
									throw new AdomdException(num10, revertToErrorCount);
								}
								int num11 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), ptr4, num4, null);
								if (num11 < 0)
								{
									throw new AdomdException(num11, revertToErrorCount);
								}
							}
							ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString))) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
							modelingFlags = new string((char*)value);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			}
			return modelingFlags;
		}
	}

	public unsafe string Description
	{
		get
		{
			//IL_0042->IL0047: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			string result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
				result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)))) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E))))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			return result;
		}
	}

	public MiningStructure ParentMiningStructure
	{
		get
		{
			if (Parent == null)
			{
				return null;
			}
			if (typeof(MiningStructure).IsInstanceOfType(parentObject))
			{
				return parentObject as MiningStructure;
			}
			return (parentObject as MiningStructureColumn).ParentMiningStructure;
		}
	}

	public unsafe object Parent
	{
		get
		{
			//IL_003f: Expected I, but got I8
			//IL_005b: Expected I, but got I8
			//IL_00d0: Expected I, but got I8
			//IL_0084: Expected I, but got I8
			//IL_0107: Expected I, but got I8
			if (parentObject == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
				global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
					_PFNoAddRefReleaseOnPFComPtr_003CPCMiningStructColumn_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFMetadataObjectRoot_003E pFComPtr_003CPFMetadataObjectRoot_003E);
					global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bctor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr + 408)))((nint)ptr));
					try
					{
						_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
						if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 192)))((nint)intPtr) != 100033)
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E);
							global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E);
							try
							{
								m_parentMiningStruct.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E)));
								MiningStructureColumn miningStructureColumn = new MiningStructureColumn((ASMiningStructure*)(*(ulong*)(&pFComPtr_003CASMiningStructure_003E)));
								miningStructureColumn.m_parent.SetObjectPtr((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002EPEAVPFMetadataObjectRoot_0040_0040((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E)));
								parentObject = miningStructureColumn;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E);
						}
						else
						{
							_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 192)))((nint)intPtr2) != 100032)
							{
								System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningStructure_003E pFComPtr_003CASMiningStructure_003E2);
								global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningStructure_003E2);
								try
								{
									m_parentMiningStruct.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningStructure_003E_002E_0026((PFComPtrWithParent_003CASMiningStructure_003E*)(&pFComPtr_003CASMiningStructure_003E2)));
									MiningStructure miningStructure = new MiningStructure();
									miningStructure.m_parentMS.SetObjectPtr((global::IUnknown*)(*(ulong*)(&pFComPtr_003CASMiningStructure_003E2)));
									parentObject = miningStructure;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningStructure_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningStructure_003E2);
									throw;
								}
								global::_003CModule_003E.PFComPtr_003CASMiningStructure_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningStructure_003E2);
							}
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFMetadataObjectRoot_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bdtor_007D), &pFComPtr_003CPFMetadataObjectRoot_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bdtor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			}
			return parentObject;
		}
	}

	public unsafe DateTime LastProcessed
	{
		get
		{
			//IL_0034: Expected I, but got I8
			//IL_0052: Expected I, but got I8
			//IL_00a0: Expected I, but got I8
			//IL_0073: Expected I, but got I8
			//IL_0091: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			DateTime result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CPCMiningStructColumn_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFMetadataObjectRoot_003E pFComPtr_003CPFMetadataObjectRoot_003E);
				global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bctor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr + 408)))((nint)ptr));
				try
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr = ptr2;
					if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 192)))((nint)intPtr) != 100032)
					{
						_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr2;
						do
						{
							_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_003D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr3 + 408)))((nint)ptr3));
							ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							intPtr2 = ptr2;
						}
						while (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 192)))((nint)intPtr2) != 100032);
					}
					result = DateTime.FromFileTime(global::_003CModule_003E.PCMiningStructure_002EGetLastProcessed((PCMiningStructure*)(*(ulong*)(&pFComPtr_003CPFMetadataObjectRoot_003E))));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFMetadataObjectRoot_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bdtor_007D), &pFComPtr_003CPFMetadataObjectRoot_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bdtor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			return result;
		}
	}

	public unsafe DateTime LastUpdated
	{
		get
		{
			//IL_0034: Expected I, but got I8
			//IL_0052: Expected I, but got I8
			//IL_00ac: Expected I, but got I8
			//IL_00ac: Expected I, but got I8
			//IL_0073: Expected I, but got I8
			//IL_0091: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			DateTime result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CPCMiningStructColumn_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFMetadataObjectRoot_003E pFComPtr_003CPFMetadataObjectRoot_003E);
				global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bctor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr + 408)))((nint)ptr));
				try
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr = ptr2;
					if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 192)))((nint)intPtr) != 100032)
					{
						_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr2;
						do
						{
							_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_003D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr3 + 408)))((nint)ptr3));
							ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							intPtr2 = ptr2;
						}
						while (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 192)))((nint)intPtr2) != 100032);
					}
					result = DateTime.FromFileTime(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)(*(ulong*)(&pFComPtr_003CPFMetadataObjectRoot_003E)) + 240)))((nint)(*(long*)(&pFComPtr_003CPFMetadataObjectRoot_003E))));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFMetadataObjectRoot_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bdtor_007D), &pFComPtr_003CPFMetadataObjectRoot_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bdtor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			return result;
		}
	}

	public unsafe string Content
	{
		get
		{
			//Discarded unreachable code: IL_00ce
			//IL_001f: Expected I, but got I8
			//IL_006e: Expected I, but got I8
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			string result;
			try
			{
				DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
				global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
					int num = global::_003CModule_003E._003FGetColumnContent_0040PCMiningStructColumn_0040_0040_0024_0024FQEBA_003FAW4PC_MiningColumnContent_0040_0040XZ((PCMiningStructColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, int, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 40)))((nint)ptr2, global::_003CModule_003E.MDContext_002EGetExecCtx(ptr), num, &pFVariant);
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						result = PXMGDOMUtils.VarToString(ptr, &pFVariant);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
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

	public unsafe MiningColumnType Type
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			MiningColumnType result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
				result = (MiningColumnType)global::_003CModule_003E._003FGetColumnType_0040PCMiningStructColumn_0040_0040_0024_0024FQEBA_003FAW4PC_MiningColumnType_0040_0040XZ((PCMiningStructColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			return result;
		}
	}

	public unsafe string FullyQualifiedName => (ContainingColumn != null) ? string.Format(args: new object[2] { ContainingColumn, Name }, provider: CultureInfo.InvariantCulture, format: new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BI_0040GHGOEIMC_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024HL_003F_0024AA0_003F_0024AA_003F_0024HN_003F_0024AA_003F_0024FN_003F_0024AA_003F4_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024HL_003F_0024AA1_003F_0024AA_003F_0024HN_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024AA_0040))) : string.Format(args: new object[1] { Name }, provider: CultureInfo.InvariantCulture, format: new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040MMHMCDOA_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024HL_003F_0024AA0_003F_0024AA_003F_0024HN_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024AA_0040)));

	public unsafe string ContainingColumn
	{
		get
		{
			//IL_0034: Expected I, but got I8
			//IL_0050: Expected I, but got I8
			//IL_0071: Expected I, but got I8
			//IL_008e: Expected I, but got I8
			//IL_0095->IL009a: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			string result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CPCMiningStructColumn_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFMetadataObjectRoot_003E pFComPtr_003CPFMetadataObjectRoot_003E);
				global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bctor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr + 408)))((nint)ptr));
				try
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
					if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 192)))((nint)intPtr) == 100033)
					{
						_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
						ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference;
						if (0L != (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr2 + 144)))((nint)ptr2)))
						{
							_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							reference = ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)intPtr2 + 144)))((nint)intPtr2));
						}
						else
						{
							reference = ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040;
						}
						result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference));
					}
					else
					{
						result = null;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFMetadataObjectRoot_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bdtor_007D), &pFComPtr_003CPFMetadataObjectRoot_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bdtor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
			string result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CPCMiningStructColumn_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E));
				ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference;
				if (0L != (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 144)))((nint)ptr)))
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPCMiningStructColumn_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E));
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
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
			InternalObject parent = m_parent;
			if (null != parent)
			{
				parent.Dispose(fDestruction: false);
				m_parent = null;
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

	internal unsafe MiningStructureColumn(ASMiningStructure* in_pMS)
	{
		m_parent = new InternalObject();
		properties = new PropertyCollection();
		parentObject = null;
		modelingFlags = null;
		(m_parentMiningStruct = new InternalObject()).SetObjectPtr((global::IUnknown*)in_pMS);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
