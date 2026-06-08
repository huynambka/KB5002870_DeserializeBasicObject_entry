using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningServiceParameterCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningServiceParameter Current => m_mpInternalEnumerator.Current as MiningServiceParameter;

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

	public MiningServiceParameter this[string name] => m_parent.GetItemIgnoreCase(name) as MiningServiceParameter;

	public MiningServiceParameter this[int index] => m_parent.GetItem(index) as MiningServiceParameter;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
	}

	public MiningServiceParameter Find(string name)
	{
		return m_parent.GetItemIgnoreCase(name) as MiningServiceParameter;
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

	public void CopyTo(MiningServiceParameter[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	internal unsafe MiningServiceParameterCollection(string parent)
	{
		//IL_007f: Expected I, but got I8
		//IL_00c2: Expected I, but got I8
		//IL_00f7: Expected I, but got I8
		//IL_013c: Expected I, but got I8
		//IL_016a: Expected I, but got I8
		//IL_01a3: Expected I, but got I8
		//IL_01ca: Expected I, but got I8
		//IL_0200: Expected I, but got I8
		//IL_0227: Expected I, but got I8
		//IL_025c: Expected I, but got I8
		//IL_0283: Expected I, but got I8
		//IL_02b8: Expected I, but got I8
		//IL_02df: Expected I, but got I8
		//IL_0314: Expected I, but got I8
		//IL_0359: Expected I, but got I8
		//IL_0381: Expected I, but got I8
		//IL_03b2: Expected I, but got I8
		//IL_042a: Expected I, but got I8
		m_parent = new PXMGDOMCollection();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
		long revertToErrorCount;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CDMDiscoverSvcBase_003E pFComPtr_003CDMDiscoverSvcBase_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CIDMAlgorithmMetadata_003E pFComPtr_003CIDMAlgorithmMetadata_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		int num6;
		int num8;
		int num9;
		int num10;
		int num11;
		int num12;
		int num13;
		int num14;
		int num15;
		int num16;
		int num18;
		int num19;
		int num20;
		if (parent != null)
		{
			MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
			int num5;
			try
			{
				PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
				global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
				try
				{
					PXMGDOMUtils.CreateRestrictionsObject(ptr, 20, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
					revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					try
					{
						PXMGDOMUtils.StringToVar(ptr, parent, &pFVariant);
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, 0L, &pFVariant);
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bctor_007D(&pFComPtr_003CDMDiscoverSvcBase_003E);
						try
						{
							PXMGDOMUtils.CreateDiscoverRowset(ptr, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002EPEAVPCXMLARestrictions_0040_0040((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)), (PCDiscoverRowset**)global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_0026((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E)));
							_PFNoAddRefReleaseOnPFComPtr_003CDMDiscoverSvcBase_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_002D_003E((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E));
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							long num3 = -1L;
							_PFNoAddRefReleaseOnPFComPtr_003CDMDiscoverSvcBase_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_002D_003E((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E));
							_PFNoAddRefReleaseOnPFComPtr_003CDMDiscoverSvcBase_003E* intPtr2 = ptr4;
							int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
							if (num4 < 0)
							{
								goto IL_0434;
							}
							while (0 == num4)
							{
								num3++;
								global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bctor_007D(&pFComPtr_003CIDMAlgorithmMetadata_003E);
								try
								{
									_PFNoAddRefReleaseOnPFComPtr_003CDMDiscoverSvcBase_003E* ptr5 = global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_002D_003E((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E));
									num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMAlgorithmMetadata**, int>)(*(ulong*)(*(long*)ptr5 + 704)))((nint)ptr5, global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_0026((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E)));
									if (num5 >= 0)
									{
										MiningServiceParameter miningServiceParameter = new MiningServiceParameter();
										global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
										try
										{
											num6 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2)), null);
											if (num6 >= 0)
											{
												_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr6 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
												uint num7 = (uint)num3;
												num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint, long*, int>)(*(ulong*)(*(long*)ptr6 + 208)))((nint)ptr6, global::_003CModule_003E.PCToDMContextPtr(ptr2), num7, global::_003CModule_003E.PFToDMStringPtr(&pFString));
												if (num8 < 0)
												{
													goto IL_0563;
												}
												miningServiceParameter.name = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
												num9 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
												if (num9 < 0)
												{
													goto IL_05cd;
												}
												_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr7 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
												num10 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint, uint, long*, int>)(*(ulong*)(*(long*)ptr7 + 248)))((nint)ptr7, global::_003CModule_003E.PCToDMContextPtr(ptr2), num7, 0u, global::_003CModule_003E.PFToDMStringPtr(&pFString));
												if (num10 < 0)
												{
													goto IL_0637;
												}
												miningServiceParameter.description = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
												num11 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
												if (num11 < 0)
												{
													goto IL_06a1;
												}
												_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr8 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
												num12 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint, long*, int>)(*(ulong*)(*(long*)ptr8 + 216)))((nint)ptr8, global::_003CModule_003E.PCToDMContextPtr(ptr2), num7, global::_003CModule_003E.PFToDMStringPtr(&pFString));
												if (num12 < 0)
												{
													goto IL_070b;
												}
												miningServiceParameter.parameterType = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
												num13 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
												if (num13 < 0)
												{
													goto IL_0775;
												}
												_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr9 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
												num14 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint, long*, int>)(*(ulong*)(*(long*)ptr9 + 256)))((nint)ptr9, global::_003CModule_003E.PCToDMContextPtr(ptr2), num7, global::_003CModule_003E.PFToDMStringPtr(&pFString));
												if (num14 < 0)
												{
													goto IL_07df;
												}
												miningServiceParameter.defaultValue = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
												num15 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
												if (num15 < 0)
												{
													goto IL_0849;
												}
												_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr10 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
												num16 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint, long*, int>)(*(ulong*)(*(long*)ptr10 + 264)))((nint)ptr10, global::_003CModule_003E.PCToDMContextPtr(ptr2), num7, global::_003CModule_003E.PFToDMStringPtr(&pFString));
												if (num16 < 0)
												{
													goto IL_08b3;
												}
												miningServiceParameter.valueEnumeration = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
												int num17 = 0;
												_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr11 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
												num18 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, uint, int*, int>)(*(ulong*)(*(long*)ptr11 + 224)))((nint)ptr11, global::_003CModule_003E.PCToDMContextPtr(ptr2), num7, &num17);
												if (num18 < 0)
												{
													goto IL_091d;
												}
												int fIsRequired = ((num17 != 0) ? 1 : 0);
												miningServiceParameter.fIsRequired = (byte)fIsRequired != 0;
												num19 = global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
												if (num19 < 0)
												{
													goto IL_0987;
												}
												_PFNoAddRefReleaseOnPFComPtr_003CIDMAlgorithmMetadata_003E* ptr12 = global::_003CModule_003E.PFComPtrWithParent_003CIDMAlgorithmMetadata_003E_002E_002D_003E((PFComPtrWithParent_003CIDMAlgorithmMetadata_003E*)(&pFComPtr_003CIDMAlgorithmMetadata_003E));
												num20 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDMContextServices*, long*, int>)(*(ulong*)(*(long*)ptr12 + 32)))((nint)ptr12, global::_003CModule_003E.PCToDMContextPtr(ptr2), global::_003CModule_003E.PFToDMStringPtr(&pFString));
												if (num20 < 0)
												{
													goto IL_09f1;
												}
												miningServiceParameter.serviceName = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
												m_parent.GetInnerList().Add(miningServiceParameter);
												goto IL_03f2;
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
											throw;
										}
										goto IL_04f9;
									}
									goto end_IL_011a;
									IL_03f2:
									global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
									goto IL_0409;
									end_IL_011a:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CIDMAlgorithmMetadata_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D), &pFComPtr_003CIDMAlgorithmMetadata_003E);
									throw;
								}
								goto end_IL_0056;
								IL_0409:
								global::_003CModule_003E.PFComPtr_003CIDMAlgorithmMetadata_003E_002E_007Bdtor_007D(&pFComPtr_003CIDMAlgorithmMetadata_003E);
								ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CDMDiscoverSvcBase_003E_002E_002D_003E((PFComPtrWithParent_003CDMDiscoverSvcBase_003E*)(&pFComPtr_003CDMDiscoverSvcBase_003E));
								_PFNoAddRefReleaseOnPFComPtr_003CDMDiscoverSvcBase_003E* intPtr3 = ptr4;
								num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr3 + 448)))((nint)intPtr3);
								if (num4 >= 0)
								{
									continue;
								}
								goto IL_0434;
							}
							goto end_IL_0097;
							IL_0434:
							throw new AdomdException(num4, revertToErrorCount);
							end_IL_0097:;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D(&pFComPtr_003CDMDiscoverSvcBase_003E);
						goto IL_0464;
						end_IL_0056:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
						throw;
					}
					goto end_IL_0038;
					IL_0464:
					global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
					goto IL_047b;
					end_IL_0038:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
					throw;
				}
				goto end_IL_0028;
				IL_047b:
				global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
				goto IL_0492;
				end_IL_0028:;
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
						try
						{
							try
							{
								throw new AdomdException(num5, revertToErrorCount);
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
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
							throw;
						}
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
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
		goto IL_0a5b;
		IL_0492:
		global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		goto IL_0a5b;
		IL_09f1:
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
								throw new AdomdException(num20, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_0987:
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
								throw new AdomdException(num19, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_091d:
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
								throw new AdomdException(num18, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_08b3:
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
								throw new AdomdException(num16, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_0849:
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
								throw new AdomdException(num15, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_07df:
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
								throw new AdomdException(num14, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_0775:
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
								throw new AdomdException(num13, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_070b:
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
								throw new AdomdException(num12, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_06a1:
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
								throw new AdomdException(num11, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_0637:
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
								throw new AdomdException(num10, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_05cd:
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
								throw new AdomdException(num9, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_0563:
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
								throw new AdomdException(num8, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_04f9:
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
								throw new AdomdException(num6, revertToErrorCount);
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
			throw;
		}
		IL_0a5b:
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
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CDMDiscoverSvcBase_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CDMDiscoverSvcBase_003E_002E_007Bdtor_007D), &pFComPtr_003CDMDiscoverSvcBase_003E);
						throw;
					}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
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
