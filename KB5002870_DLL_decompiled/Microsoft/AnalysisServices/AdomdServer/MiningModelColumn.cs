using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningModelColumn : IDisposable, IMetadataObject
{
	internal PropertyCollection properties;

	internal MiningModelColumnCollection columns;

	internal string fullyQualifiedName;

	internal string flags;

	internal object parentObject;

	internal InternalObject m_parent;

	internal InternalObject m_parentMiningModel;

	internal MiningValueCollection m_values;

	public PropertyCollection Properties => properties;

	public unsafe string Filter
	{
		get
		{
			//IL_0039->IL003e: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			string result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				PFString* ptr = global::_003CModule_003E.PCMiningModelColumn_002EGetFilter((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return result;
		}
	}

	public string RelatedAttribute => null;

	public bool IsRelatedToKey
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return false;
		}
	}

	public bool IsTable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			bool flag = false;
			return Type == MiningColumnType.Table || flag;
		}
	}

	public bool IsProcessed
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			object obj = parentObject;
			if (obj != null)
			{
				do
				{
					if (!typeof(MiningModel).IsInstanceOfType(obj))
					{
						if (!typeof(MiningModelColumn).IsInstanceOfType(parentObject))
						{
							break;
						}
						this = parentObject as MiningModelColumn;
						obj = parentObject;
						continue;
					}
					return (parentObject as MiningModel).IsProcessed;
				}
				while (obj != null);
			}
			return false;
		}
	}

	public unsafe double PredictionScore
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMModelColumn_003E pFComPtr_003CDMModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CDMModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CDMModelColumn_003E);
			double result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMModelColumn_003E_002E_0026((PFComPtrWithParent_003CDMModelColumn_003E*)(&pFComPtr_003CDMModelColumn_003E)));
				result = global::_003CModule_003E.DMModelColumn_002EGetPredictionScore((DMModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CDMModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CDMModelColumn_003E*)(&pFComPtr_003CDMModelColumn_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CDMModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CDMModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CDMModelColumn_003E);
			return result;
		}
	}

	public unsafe MiningStructureColumn StructureColumn
	{
		get
		{
			//Discarded unreachable code: IL_0115
			//IL_0039: Expected I, but got I8
			//IL_0085: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMModelColumn_003E pFComPtr_003CDMModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CDMModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CDMModelColumn_003E);
			MiningStructureColumn miningStructureColumn;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMModelColumn_003E_002E_0026((PFComPtrWithParent_003CDMModelColumn_003E*)(&pFComPtr_003CDMModelColumn_003E)));
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
					global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
					try
					{
						m_parentMiningModel.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
						try
						{
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCMiningModelColumn*, ASMiningModel*, PCMiningStructColumn**, int>)(*(ulong*)(*(long*)ptr2 + 24)))((nint)ptr2, (PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CDMModelColumn_003E_002E_002EPEAVDMModelColumn_0040_0040((PFComPtrWithParent_003CDMModelColumn_003E*)(&pFComPtr_003CDMModelColumn_003E)), global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002A((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							miningStructureColumn = new MiningStructureColumn(global::_003CModule_003E.ASMiningModel_002EGetMiningStructure((ASMiningModel*)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002D_003E((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E))));
							miningStructureColumn.m_parent.SetObjectPtr((global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002EPEAVPCMiningStructColumn_0040_0040((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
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
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CDMModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CDMModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CDMModelColumn_003E);
			return miningStructureColumn;
		}
	}

	public unsafe MiningValueCollection Values
	{
		get
		{
			//Discarded unreachable code: IL_0329
			//IL_0082: Expected I, but got I8
			//IL_00db: Expected I, but got I8
			//IL_0102: Expected I, but got I8
			//IL_01a9: Expected I, but got I8
			//IL_0189: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			MiningValueCollection values;
			if (m_values == null)
			{
				m_values = new MiningValueCollection();
				global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
					if (global::_003CModule_003E.PCMiningModelColumn_002EIsTable((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E))))
					{
						values = m_values;
						goto IL_0058;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
					throw;
				}
				try
				{
					MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
					global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
					try
					{
						DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
						PCExecutionContext* ptr3 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
						global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
						try
						{
							m_parentMiningModel.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMDistinctColValuesHelper_003E pFComPtr_003CDMDistinctColValuesHelper_003E);
							global::_003CModule_003E.PFComPtr_003CDMDistinctColValuesHelper_003E_002E_007Bctor_007D(&pFComPtr_003CDMDistinctColValuesHelper_003E);
							try
							{
								int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, PCMiningModelColumn*, ASMiningModel*, DMDistinctColValuesHelper**, int>)(*(ulong*)(*(long*)ptr2 + 64)))((nint)ptr2, ptr3, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002EPEAVPCMiningModelColumn_0040_0040((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)), global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002EPEAVASMiningModel_0040_0040((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), global::_003CModule_003E.PFComPtrWithParent_003CDMDistinctColValuesHelper_003E_002E_0026((PFComPtrWithParent_003CDMDistinctColValuesHelper_003E*)(&pFComPtr_003CDMDistinctColValuesHelper_003E)));
								if (num < 0)
								{
									throw new AdomdException(num, revertToErrorCount);
								}
								_PFNoAddRefReleaseOnPFComPtr_003CDMDistinctColValuesHelper_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CDMDistinctColValuesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMDistinctColValuesHelper_003E*)(&pFComPtr_003CDMDistinctColValuesHelper_003E));
								int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
								if (num2 < 0)
								{
									throw new AdomdException(num2, revertToErrorCount);
								}
								System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
								global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
								try
								{
									System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant2);
									global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant2);
									try
									{
										System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant3);
										global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant3);
										try
										{
											int num3 = global::_003CModule_003E._003FGetColumnContent_0040PCMiningModelColumn_0040_0040_0024_0024FQEBA_003FAW4PC_MiningColumnContent_0040_0040XZ((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
											long num4 = -1L;
											long num5 = num3;
											while (true)
											{
												num4++;
												global::_003CModule_003E.PFVariantBase_002EInit((PFVariantBase*)(&pFVariant));
												int num6;
												if (num5 == 220)
												{
													global::_003CModule_003E.PFVariantBase_002EInit((PFVariantBase*)(&pFVariant2));
													global::_003CModule_003E.PFVariantBase_002EInit((PFVariantBase*)(&pFVariant3));
													_PFNoAddRefReleaseOnPFComPtr_003CDMDistinctColValuesHelper_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMDistinctColValuesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMDistinctColValuesHelper_003E*)(&pFComPtr_003CDMDistinctColValuesHelper_003E));
													num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFVariant*, PFVariant*, PFVariant*, int>)(*(ulong*)(*(long*)ptr4 + 448)))((nint)ptr4, &pFVariant, &pFVariant2, &pFVariant3);
												}
												else
												{
													_PFNoAddRefReleaseOnPFComPtr_003CDMDistinctColValuesHelper_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMDistinctColValuesHelper_003E_002E_002D_003E((PFComPtrWithParent_003CDMDistinctColValuesHelper_003E*)(&pFComPtr_003CDMDistinctColValuesHelper_003E));
													num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFVariant*, int>)(*(ulong*)(*(long*)ptr5 + 456)))((nint)ptr5, &pFVariant);
												}
												if (num6 >= 0)
												{
													if (num6 != 0)
													{
														break;
													}
													MiningValue miningValue = new MiningValue();
													miningValue.m_index = (uint)num4;
													miningValue.m_value = PXMGDOMUtils.ConvertVariantToRuntime(ptr, &pFVariant);
													if (num4 == 0L)
													{
														miningValue.m_valueType = MiningValueType.Missing;
													}
													else if (global::_003CModule_003E.PCMiningModelColumn_002EIsContinuous((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E))))
													{
														miningValue.m_valueType = MiningValueType.Continuous;
													}
													else if (num5 == 220)
													{
														miningValue.m_valueType = MiningValueType.Discretized;
														miningValue.m_discretizedMid = miningValue.m_value;
														miningValue.m_discretizedMin = PXMGDOMUtils.ConvertVariantToRuntime(ptr, &pFVariant2);
														miningValue.m_discretizedMax = PXMGDOMUtils.ConvertVariantToRuntime(ptr, &pFVariant3);
													}
													else
													{
														miningValue.m_valueType = MiningValueType.Discrete;
													}
													m_values.m_parent.GetInnerList().Add(miningValue);
													global::_003CModule_003E.PFVariantBase_002EReset((PFVariantBase*)(&pFVariant));
													if (num5 == 220)
													{
														global::_003CModule_003E.PFVariantBase_002EReset((PFVariantBase*)(&pFVariant2));
														global::_003CModule_003E.PFVariantBase_002EReset((PFVariantBase*)(&pFVariant3));
													}
													continue;
												}
												throw new AdomdException(num6, revertToErrorCount);
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant3);
											throw;
										}
										global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant3);
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant2);
										throw;
									}
									global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant2);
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
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDistinctColValuesHelper_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDistinctColValuesHelper_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDistinctColValuesHelper_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CDMDistinctColValuesHelper_003E_002E_007Bdtor_007D(&pFComPtr_003CDMDistinctColValuesHelper_003E);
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
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			}
			return m_values;
			IL_0058:
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return values;
		}
	}

	public unsafe MiningModelColumnCollection Columns
	{
		get
		{
			//IL_006e: Expected I, but got I8
			if (columns == null)
			{
				if (Type != MiningColumnType.Table)
				{
					columns = new MiningModelColumnCollection(this);
				}
				else
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
					global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
					try
					{
						m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
						global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
						try
						{
							m_parentMiningModel.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
							columns = new MiningModelColumnCollection(this, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002EPEAVPCMiningModelColumn_0040_0040((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)), (ASMiningModel*)(*(ulong*)(&pFComPtr_003CASMiningModel_003E)));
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
				}
			}
			return columns;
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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			DateTime result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFMetadataObjectRoot_003E pFComPtr_003CPFMetadataObjectRoot_003E);
				global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bctor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr + 408)))((nint)ptr));
				try
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr = ptr2;
					if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 192)))((nint)intPtr) != 100037)
					{
						_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr2;
						do
						{
							_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_003D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr3 + 408)))((nint)ptr3));
							ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							intPtr2 = ptr2;
						}
						while (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 192)))((nint)intPtr2) != 100037);
					}
					result = DateTime.FromFileTime(global::_003CModule_003E.PCMiningModel_002EGetLastProcessed((PCMiningModel*)(*(ulong*)(&pFComPtr_003CPFMetadataObjectRoot_003E))));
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			DateTime result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFMetadataObjectRoot_003E pFComPtr_003CPFMetadataObjectRoot_003E);
				global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bctor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr + 408)))((nint)ptr));
				try
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr = ptr2;
					if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 192)))((nint)intPtr) != 100037)
					{
						_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr2;
						do
						{
							_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_003D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr3 + 408)))((nint)ptr3));
							ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
							intPtr2 = ptr2;
						}
						while (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 192)))((nint)intPtr2) != 100037);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return result;
		}
	}

	public unsafe string Content
	{
		get
		{
			//Discarded unreachable code: IL_014e
			//IL_0039: Expected I, but got I8
			//IL_0085: Expected I, but got I8
			//IL_00c0: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			string result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
					global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
					try
					{
						m_parentMiningModel.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
						try
						{
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCMiningModelColumn*, ASMiningModel*, PCMiningStructColumn**, int>)(*(ulong*)(*(long*)ptr2 + 24)))((nint)ptr2, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002EPEAVPCMiningModelColumn_0040_0040((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)), global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002A((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							int num2 = global::_003CModule_003E._003FGetColumnContent_0040PCMiningStructColumn_0040_0040_0024_0024FQEBA_003FAW4PC_MiningColumnContent_0040_0040XZ((PCMiningStructColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
							global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
							try
							{
								int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, int, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 40)))((nint)ptr2, global::_003CModule_003E.MDContext_002EGetExecCtx(ptr), num2, &pFVariant);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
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
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return result;
		}
	}

	public unsafe bool IsPredictable
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMModelColumn_003E pFComPtr_003CDMModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CDMModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CDMModelColumn_003E);
			bool result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CDMModelColumn_003E_002E_0026((PFComPtrWithParent_003CDMModelColumn_003E*)(&pFComPtr_003CDMModelColumn_003E)));
				result = Convert.ToBoolean(global::_003CModule_003E.DMModelColumn_002EIsDMXPredictable((DMModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CDMModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CDMModelColumn_003E*)(&pFComPtr_003CDMModelColumn_003E))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CDMModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CDMModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CDMModelColumn_003E);
			return result;
		}
	}

	public unsafe bool IsInput
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			bool result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				result = Convert.ToBoolean(global::_003CModule_003E.PCMiningModelColumn_002EIsInput((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return result;
		}
	}

	public unsafe MiningColumnType Type
	{
		get
		{
			//Discarded unreachable code: IL_0100
			//IL_0039: Expected I, but got I8
			//IL_0085: Expected I, but got I8
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			MiningColumnType result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
					global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
					try
					{
						m_parentMiningModel.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
						try
						{
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCMiningModelColumn*, ASMiningModel*, PCMiningStructColumn**, int>)(*(ulong*)(*(long*)ptr2 + 24)))((nint)ptr2, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002EPEAVPCMiningModelColumn_0040_0040((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)), global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002A((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							result = (MiningColumnType)global::_003CModule_003E._003FGetColumnType_0040PCMiningStructColumn_0040_0040_0024_0024FQEBA_003FAW4PC_MiningColumnType_0040_0040XZ((PCMiningStructColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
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
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return result;
		}
	}

	public MiningModel ParentMiningModel
	{
		get
		{
			if (Parent == null)
			{
				return null;
			}
			if (typeof(MiningModel).IsInstanceOfType(parentObject))
			{
				return parentObject as MiningModel;
			}
			return (parentObject as MiningModelColumn).ParentMiningModel;
		}
	}

	public object Parent => parentObject;

	public unsafe string Flags
	{
		get
		{
			//Discarded unreachable code: IL_02b6
			//IL_0047: Expected I, but got I8
			//IL_00bb: Expected I, but got I8
			//IL_00d8: Expected I, but got I8
			//IL_012a: Expected I, but got I8
			//IL_0103: Expected I, but got I8
			//IL_0199: Expected I, but got I8
			//IL_0172: Expected I, but got I8
			//IL_0147: Expected I, but got I8
			//IL_0214: Expected I, but got I8
			//IL_0214: Expected I, but got I8
			//IL_01f7: Expected I, but got I8
			//IL_01b6: Expected I, but got I8
			if (flags == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
				global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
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
							uint num2 = global::_003CModule_003E.PCMiningModelColumn_002EGetColumnModeling((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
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
								flag = false;
							}
							PFVector_003CPFString_0020_002A_002CPFVectorSupport_003A_003ADefaultElemManip_003CPFString_0020_002A_003E_0020_003E* ptr5 = global::_003CModule_003E.PCMiningModelColumn_002EGetCustomModelingFlags((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
							long num12 = 0L;
							if (0 < global::_003CModule_003E.PFVectorBase_003CPFString_0020_002A_002CPFVectorSupport_003A_003ADefaultElemManip_003CPFString_0020_002A_003E_0020_003E_002ECount((PFVectorBase_003CPFString_0020_002A_002CPFVectorSupport_003A_003ADefaultElemManip_003CPFString_0020_002A_003E_0020_003E*)ptr5))
							{
								do
								{
									if (!flag)
									{
										int num13 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13DEFPDAGF_0040_003F_0024AA_003F0_003F_0024AA_003F_0024AA_0040), 1L, null);
										if (num13 < 0)
										{
											throw new AdomdException(num13, revertToErrorCount);
										}
									}
									PFString** ptr6 = global::_003CModule_003E.PFVectorBase_003CPFString_0020_002A_002CPFVectorSupport_003A_003ADefaultElemManip_003CPFString_0020_002A_003E_0020_003E_002E_005B_005D((PFVectorBase_003CPFString_0020_002A_002CPFVectorSupport_003A_003ADefaultElemManip_003CPFString_0020_002A_003E_0020_003E*)ptr5, num12);
									int num14 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), (PFBaseString*)(*(ulong*)ptr6), null);
									if (num14 >= 0)
									{
										flag = false;
										num12++;
										continue;
									}
									throw new AdomdException(num14, revertToErrorCount);
								}
								while (num12 < global::_003CModule_003E.PFVectorBase_003CPFString_0020_002A_002CPFVectorSupport_003A_003ADefaultElemManip_003CPFString_0020_002A_003E_0020_003E_002ECount((PFVectorBase_003CPFString_0020_002A_002CPFVectorSupport_003A_003ADefaultElemManip_003CPFString_0020_002A_003E_0020_003E*)ptr5));
							}
							ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString))) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
							flags = new string((char*)value);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			}
			return flags;
		}
	}

	public unsafe string FullyQualifiedName
	{
		get
		{
			//Discarded unreachable code: IL_019b
			//IL_00b1: Expected I, but got I8
			//IL_00b3: Expected I8, but got I
			//IL_00c6: Expected I, but got I8
			//IL_00c6: Expected I, but got I8
			//IL_00cd: Expected I, but got I8
			//IL_00eb: Expected I, but got I8
			//IL_0114: Expected I, but got I8
			//IL_011b: Expected I, but got I8
			if (fullyQualifiedName == null)
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
				global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
				try
				{
					m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
					if (global::_003CModule_003E.PCMiningModelColumn_002EIsCase((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E))))
					{
						fullyQualifiedName = Name;
					}
					else
					{
						MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
						global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
						try
						{
							PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
							global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
							try
							{
								int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)), global::_003CModule_003E.PFContext_002EGetCollation(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)));
								if (num < 0)
								{
									throw new AdomdException(num, revertToErrorCount);
								}
								_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
								long num2 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)intPtr + 408)))((nint)intPtr);
								int num3 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), (PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)num2 + 144)))((nint)num2), null);
								if (num3 < 0)
								{
									throw new AdomdException(num3, revertToErrorCount);
								}
								int num4 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13JOFGPIOO_0040_003F_0024AA_003F4_003F_0024AA_003F_0024AA_0040), null);
								if (num4 < 0)
								{
									throw new AdomdException(num4, revertToErrorCount);
								}
								_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
								int num5 = global::_003CModule_003E.PFBaseString_002EAppend((PFBaseString*)(&pFString), (PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr3 + 144)))((nint)ptr3), null);
								if (num5 < 0)
								{
									throw new AdomdException(num5, revertToErrorCount);
								}
								ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString))) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
								fullyQualifiedName = new string((char*)value);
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
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			}
			return fullyQualifiedName;
		}
	}

	public unsafe MiningColumnDistribution Distribution
	{
		get
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			MiningColumnDistribution result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				result = (MiningColumnDistribution)global::_003CModule_003E._003FGetColumnDistribution_0040PCMiningModelColumn_0040_0040_0024_0024FQEBA_003FAW4PC_MiningColumnDistribution_0040_0040XZ((PCMiningModelColumn*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return result;
		}
	}

	public unsafe string Description
	{
		get
		{
			//Discarded unreachable code: IL_0207
			//IL_009d: Expected I, but got I8
			//IL_00e9: Expected I, but got I8
			//IL_0057->IL005c: Incompatible stack types: I vs Ref
			//IL_0145->IL014a: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			string result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				if (!global::_003CModule_003E.PFBaseString_002EIsEmpty((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)))))
				{
					result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)))) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E))))));
					goto IL_0073;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CASMiningModel_003E pFComPtr_003CASMiningModel_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningStructColumn_003E pFComPtr_003CPCMiningStructColumn_003E);
			string result2;
			try
			{
				MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
				global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
				try
				{
					DMObjectUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, DMObjectUtils*>)(*(ulong*)(*(long*)ptr + 504)))((nint)ptr);
					global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bctor_007D(&pFComPtr_003CASMiningModel_003E);
					try
					{
						m_parentMiningModel.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_0026((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)));
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
						try
						{
							long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
							int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCMiningModelColumn*, ASMiningModel*, PCMiningStructColumn**, int>)(*(ulong*)(*(long*)ptr2 + 24)))((nint)ptr2, global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002EPEAVPCMiningModelColumn_0040_0040((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)), global::_003CModule_003E.PFComPtrWithParent_003CASMiningModel_003E_002E_002A((PFComPtrWithParent_003CASMiningModel_003E*)(&pFComPtr_003CASMiningModel_003E)), global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							if (global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002EPEAVPCMiningStructColumn_0040_0040((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)) != null && !global::_003CModule_003E.PFBaseString_002EIsEmpty((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)))))
							{
								result2 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E)))) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.PCMetadataObject_002EGetDescription((PCMetadataObject*)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningStructColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningStructColumn_003E*)(&pFComPtr_003CPCMiningStructColumn_003E))))));
								goto IL_0161;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningStructColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningStructColumn_003E);
							throw;
						}
						goto end_IL_00a6;
						IL_0161:
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
						goto IL_0178;
						end_IL_00a6:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CASMiningModel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D), &pFComPtr_003CASMiningModel_003E);
						throw;
					}
					goto end_IL_008d;
					IL_0178:
					global::_003CModule_003E.PFComPtr_003CASMiningModel_003E_002E_007Bdtor_007D(&pFComPtr_003CASMiningModel_003E);
					goto IL_018f;
					end_IL_008d:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
					throw;
				}
				goto end_IL_007e;
				IL_018f:
				global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
				goto IL_01a6;
				end_IL_007e:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			string empty;
			try
			{
				try
				{
					try
					{
						global::_003CModule_003E.PFComPtr_003CPCMiningStructColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningStructColumn_003E);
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
				empty = string.Empty;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return empty;
			IL_0073:
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return result;
			IL_01a6:
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return result2;
		}
	}

	public unsafe string ContainingColumn
	{
		get
		{
			//IL_0034: Expected I, but got I8
			//IL_0050: Expected I, but got I8
			//IL_0071: Expected I, but got I8
			//IL_008e: Expected I, but got I8
			//IL_0095->IL009a: Incompatible stack types: I vs Ref
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			string result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFMetadataObjectRoot_003E pFComPtr_003CPFMetadataObjectRoot_003E);
				global::_003CModule_003E.PFComPtr_003CPFMetadataObjectRoot_003E_002E_007Bctor_007D(&pFComPtr_003CPFMetadataObjectRoot_003E, ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFMetadataObjectRoot*>)(*(ulong*)(*(long*)ptr + 408)))((nint)ptr));
				try
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPFMetadataObjectRoot_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPFMetadataObjectRoot_003E_002E_002D_003E((PFComPtrWithParent_003CPFMetadataObjectRoot_003E*)(&pFComPtr_003CPFMetadataObjectRoot_003E));
					if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 192)))((nint)intPtr) == 100038)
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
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
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCMiningModelColumn_003E pFComPtr_003CPCMiningModelColumn_003E);
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bctor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			string result;
			try
			{
				m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_0026((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E)));
				_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
				ref _0024ArrayType_0024_0024_0024BY00_0024_0024CBG reference;
				if (0L != (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 144)))((nint)ptr)))
				{
					_PFNoAddRefReleaseOnPFComPtr_003CPCMiningModelColumn_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCMiningModelColumn_003E_002E_002D_003E((PFComPtrWithParent_003CPCMiningModelColumn_003E*)(&pFComPtr_003CPCMiningModelColumn_003E));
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCMiningModelColumn_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D), &pFComPtr_003CPCMiningModelColumn_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCMiningModelColumn_003E_002E_007Bdtor_007D(&pFComPtr_003CPCMiningModelColumn_003E);
			return result;
		}
	}

	public unsafe MiningModelColumn(ASMiningModel* in_pModel)
	{
		m_parent = new InternalObject();
		properties = new PropertyCollection();
		m_values = null;
		columns = null;
		(m_parentMiningModel = new InternalObject()).SetObjectPtr((global::IUnknown*)in_pModel);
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
			MiningModelColumnCollection miningModelColumnCollection = columns;
			if (null != miningModelColumnCollection)
			{
				miningModelColumnCollection.Dispose(fDestruction: false);
				columns = null;
			}
			parentObject = null;
			GC.SuppressFinalize(this);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2213:DisposableFieldsShouldBeDisposed")]
	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
