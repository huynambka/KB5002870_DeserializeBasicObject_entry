using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningParameterCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningParameter Current => m_mpInternalEnumerator.Current as MiningParameter;

		protected sealed void Finalize()
		{
		}

		public sealed void Reset()
		{
			m_mpInternalEnumerator.Reset();
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public sealed bool MoveNext()
		{
			return m_mpInternalEnumerator.MoveNext();
		}

		internal Enumerator(IEnumerator mpInternalEnumerator)
		{
			m_mpInternalEnumerator = mpInternalEnumerator;
		}

		[SpecialName]
		object IEnumerator.get_Current()
		{
			return m_mpInternalEnumerator.Current;
		}

		public void _007Bdtor_007D()
		{
			GC.SuppressFinalize(this);
			Finalize();
		}
	}

	internal PXMGDOMCollection m_parent;

	public sealed override object SyncRoot => ((ICollection)m_parent).SyncRoot;

	public sealed override bool IsSynchronized
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return ((ICollection)m_parent).IsSynchronized;
		}
	}

	public sealed override int Count => m_parent.Count;

	public MiningParameter this[string name] => m_parent.GetItemIgnoreCase(name) as MiningParameter;

	public MiningParameter this[int index] => m_parent.GetItem(index) as MiningParameter;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public MiningParameter Find(string name)
	{
		return m_parent.GetItemIgnoreCase(name) as MiningParameter;
	}

	internal void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			PXMGDOMCollection parent = m_parent;
			if (null != parent)
			{
				parent.Dispose(fDestruction: false);
				m_parent = null;
			}
			GC.SuppressFinalize(this);
		}
	}

	public sealed void Dispose()
	{
		Dispose(fDestruction: false);
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(m_parent.GetEnumerator());
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(m_parent.GetEnumerator());
	}

	public void CopyTo(MiningParameter[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	internal unsafe MiningParameterCollection(ASMiningModel* in_pASModel)
	{
		//IL_006b: Expected I, but got I8
		//IL_0092: Expected I, but got I8
		//IL_00cf: Expected I, but got I8
		//IL_0112: Expected I, but got I8
		//IL_01a9: Expected I, but got I8
		//IL_01db: Expected I, but got I8
		m_parent = new PXMGDOMCollection();
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CIDMAlgorithm_003E pFComPtr_003CIDMAlgorithm_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CIDMAlgorithmMetadata_003E pFComPtr_003CIDMAlgorithmMetadata_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		try
		{
			bool flag = false;
			global::_003CModule_003E.ASMiningModel_002EIsProcessed(in_pASModel, &flag);
			if (flag)
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
				global::_003CModule_003E.PFComPtr_003CIDMAlgorithm_003E_002E_007Bctor_007D(&pFComPtr_003CIDMAlgorithm_003E);
				try
				{
					global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bctor_007D(&pFComPtr_003CIDMAlgorithmMetadata_003E);
					try
					{
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCExecutionContext*, IDMAlgorithm**, int>)(*(ulong*)(*(long*)in_pASModel + 832)))((nint)in_pASModel, ptr2, global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithm_003E_002E_0026((PFComPtrWithParent_003CIDMAlgorithm_003E*)(&pFComPtr_003CIDMAlgorithm_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMAlgorithmMetadata**, int>)(*(ulong*)(*(long*)in_pASModel + 840)))((nint)in_pASModel, global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_0026((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E)));
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						global::_003CModule_003E.ASTxnObject_003CPCMiningModel_003E_002EGetMajorObject((ASTxnObject_003CPCMiningModel_003E*)in_pASModel);
						uint num3 = 0u;
						_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
						int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint*, int>)(*(ulong*)(*(long*)ptr3 + 200)))((nint)ptr3, global::_003CModule_003E.PCToDMContextPtr(ptr2), &num3);
						if (num4 < 0)
						{
							throw new AdomdException(num4, revertToErrorCount);
						}
						uint num5 = 0u;
						if (0 < num3)
						{
							do
							{
								int num6 = 0;
								_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
								int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint, int*, int>)(*(ulong*)(*(long*)ptr4 + 232)))((nint)ptr4, global::_003CModule_003E.PCToDMContextPtr(ptr2), num5, &num6);
								int num9;
								int num10;
								int num11;
								int num12;
								if (num7 >= 0)
								{
									if (num6 != 0)
									{
										global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
										int num8;
										try
										{
											global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
											try
											{
												global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
												try
												{
													num8 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PCExecutionContext_002EGetStringAlloc(ptr2), global::_003CModule_003E.PCExecutionContext_002EGetCollation(ptr2));
													if (num8 >= 0)
													{
														num9 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.PCExecutionContext_002EGetStringAlloc(ptr2), global::_003CModule_003E.PCExecutionContext_002EGetCollation(ptr2));
														if (num9 < 0)
														{
															goto IL_02d7;
														}
														global::_003CModule_003E.PFVariantBase_002EInit((PFVariantBase*)(&pFVariant));
														_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
														num10 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint, long*, int>)(*(ulong*)(*(long*)ptr5 + 208)))((nint)ptr5, global::_003CModule_003E.PCToDMContextPtr(ptr2), num5, global::_003CModule_003E.PFToDMStringPtr(&pFString));
														if (num10 < 0)
														{
															goto IL_0311;
														}
														_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithm_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithm_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithm_003E*)(&pFComPtr_003CIDMAlgorithm_003E));
														num11 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint, long, int>)(*(ulong*)(*(long*)ptr6 + 72)))((nint)ptr6, global::_003CModule_003E.PCToDMContextPtr(ptr2), num5, global::_003CModule_003E.PFToDMVariantPtr(&pFVariant));
														if (num11 < 0)
														{
															goto IL_034b;
														}
														num12 = global::_003CModule_003E.PFVariantBase_002EGetAsString((PFVariantBase*)(&pFVariant), &pFString2, global::_003CModule_003E.PFGetBinaryCollation());
														if (num12 < 0)
														{
															goto IL_0385;
														}
														MiningParameter value = new MiningParameter
														{
															name = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString))),
															value = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString2)))
														};
														m_parent.GetInnerList().Add(value);
														goto IL_024d;
													}
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
													throw;
												}
												goto end_IL_0133;
												IL_024d:
												global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
												goto IL_0264;
												end_IL_0133:;
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
												throw;
											}
											goto end_IL_012b;
											IL_0264:
											global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString2);
											goto IL_027b;
											end_IL_012b:;
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
											throw;
										}
										try
										{
											try
											{
												try
												{
													throw new AdomdException(num8, revertToErrorCount);
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
													throw;
												}
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
												throw;
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
											throw;
										}
									}
									goto IL_0282;
								}
								throw new AdomdException(num7, revertToErrorCount);
								IL_0311:
								try
								{
									try
									{
										try
										{
											throw new AdomdException(num10, revertToErrorCount);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
											throw;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
										throw;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
									throw;
								}
								IL_0282:
								num5++;
								continue;
								IL_02d7:
								try
								{
									try
									{
										try
										{
											throw new AdomdException(num9, revertToErrorCount);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
											throw;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
										throw;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
									throw;
								}
								IL_027b:
								global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
								goto IL_0282;
								IL_0385:
								try
								{
									try
									{
										try
										{
											throw new AdomdException(num12, revertToErrorCount);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
											throw;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
										throw;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
									throw;
								}
								IL_034b:
								try
								{
									try
									{
										try
										{
											throw new AdomdException(num11, revertToErrorCount);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
											throw;
										}
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
										throw;
									}
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
									throw;
								}
							}
							while (num5 < num3);
						}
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithm_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithm_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithm_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CIDMAlgorithm_003E_002E_007Bdtor_007D(&pFComPtr_003CIDMAlgorithm_003E);
			}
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
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithm_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithm_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithm_003E);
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

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)m_parent).CopyTo(array, index);
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
