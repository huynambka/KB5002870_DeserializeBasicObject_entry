using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

public sealed class MiningDistributionCollection : IDisposable, IEnumerable, ICollection
{
	public sealed class Enumerator : IEnumerator
	{
		internal IEnumerator m_mpInternalEnumerator;

		public MiningDistribution Current => m_mpInternalEnumerator.Current as MiningDistribution;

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

	internal MiningModel parentModel;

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

	public MiningDistribution this[int index] => m_parent.GetItem(index) as MiningDistribution;

	protected sealed void Finalize()
	{
		Dispose(fDestruction: true);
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
			parentModel = null;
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

	public void CopyTo(MiningDistribution[] array, int index)
	{
		((ICollection)m_parent).CopyTo((Array)array, index);
	}

	internal MiningDistributionCollection(MiningModel parentModel)
	{
		m_parent = new PXMGDOMCollection();
		this.parentModel = parentModel;
	}

	internal unsafe void BuildCollection(DMDistributionHelper* in_pDistHelper, MiningContentNode in_parentNode)
	{
		//IL_0028: Expected I, but got I8
		//IL_003a: Expected I, but got I8
		//IL_02e7: Expected I, but got I8
		//IL_009f: Expected I, but got I8
		//IL_00df: Expected I, but got I8
		//IL_0115: Expected I, but got I8
		//IL_014b: Expected I, but got I8
		//IL_0181: Expected I, but got I8
		//IL_01b7: Expected I, but got I8
		//IL_0208: Expected I, but got I8
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
		global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		try
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			long num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long>)(*(ulong*)(*(long*)in_pDistHelper + 448)))((nint)in_pDistHelper);
			__MIDL___MIDL_itf_dmalgo_0000_0000_0005* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, __MIDL___MIDL_itf_dmalgo_0000_0000_0005*>)(*(ulong*)(*(long*)in_pDistHelper + 440)))((nint)in_pDistHelper);
			global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
			try
			{
				long num2 = 0L;
				if (0 < num)
				{
					__MIDL___MIDL_itf_dmalgo_0000_0000_0005* ptr3 = ptr2;
					do
					{
						long num3 = 0L;
						if (0u < (uint)(*(int*)((ulong)(nint)ptr3 + 56uL)))
						{
							long num4 = 0L;
							do
							{
								MiningDistribution miningDistribution = new MiningDistribution(parentModel);
								miningDistribution.m_parent.SetObjectPtr((global::IUnknown*)in_pDistHelper);
								miningDistribution.dmAttribute = *(int*)ptr3;
								miningDistribution.parentNode = in_parentNode;
								PFString* ptr4 = global::_003CModule_003E.DMToPFStringPtr((long*)(*(ulong*)((long)(nint)ptr3 + 56L - 48)));
								if (ptr4 != null && !global::_003CModule_003E.PFBaseString_002EIsNull((PFBaseString*)ptr4) && !global::_003CModule_003E.PFBaseString_002EIsEmpty((PFBaseString*)ptr4))
								{
									miningDistribution.dmNodeId = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr4));
								}
								int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, __MIDL___MIDL_itf_dmalgo_0000_0000_0005*, long, PFVariant*, int>)(*(ulong*)(*(long*)in_pDistHelper + 456)))((nint)in_pDistHelper, 2L, ptr3, num3, &pFVariant);
								if (num5 >= 0)
								{
									if (!global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)(&pFVariant)))
									{
										miningDistribution.support = global::_003CModule_003E.PFVariantBase_002EGetR8((PFVariantBase*)(&pFVariant));
									}
									int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, __MIDL___MIDL_itf_dmalgo_0000_0000_0005*, long, PFVariant*, int>)(*(ulong*)(*(long*)in_pDistHelper + 456)))((nint)in_pDistHelper, 3L, ptr3, num3, &pFVariant);
									if (num6 >= 0)
									{
										if (!global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)(&pFVariant)))
										{
											miningDistribution.probability = global::_003CModule_003E.PFVariantBase_002EGetR8((PFVariantBase*)(&pFVariant));
										}
										int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, __MIDL___MIDL_itf_dmalgo_0000_0000_0005*, long, PFVariant*, int>)(*(ulong*)(*(long*)in_pDistHelper + 456)))((nint)in_pDistHelper, 4L, ptr3, num3, &pFVariant);
										if (num7 >= 0)
										{
											if (!global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)(&pFVariant)))
											{
												miningDistribution.variance = global::_003CModule_003E.PFVariantBase_002EGetR8((PFVariantBase*)(&pFVariant));
											}
											int num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, __MIDL___MIDL_itf_dmalgo_0000_0000_0005*, long, PFVariant*, int>)(*(ulong*)(*(long*)in_pDistHelper + 456)))((nint)in_pDistHelper, 5L, ptr3, num3, &pFVariant);
											if (num8 >= 0)
											{
												if (!global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)(&pFVariant)))
												{
													miningDistribution.valueType = (MiningValueType)global::_003CModule_003E.PFVariantBase_002EGetI4((PFVariantBase*)(&pFVariant));
												}
												int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, __MIDL___MIDL_itf_dmalgo_0000_0000_0005*, long, PFVariant*, int>)(*(ulong*)(*(long*)in_pDistHelper + 456)))((nint)in_pDistHelper, 1L, ptr3, num3, &pFVariant);
												if (num9 >= 0)
												{
													if (!global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)(&pFVariant)))
													{
														MiningValue miningValue = new MiningValue();
														miningValue.m_value = PXMGDOMUtils.ConvertVariantToRuntime(ptr, &pFVariant);
														miningValue.m_index = uint.MaxValue;
														miningValue.m_valueType = miningDistribution.valueType;
														DMStateValue* ptr5 = (DMStateValue*)(*(long*)((long)(nint)ptr3 + 56L - 48 + 56) + num4);
														if (global::_003CModule_003E.DMStateValue_002EIsIndex(ptr5))
														{
															miningValue.m_index = global::_003CModule_003E.DMStateValue_002EIndexVal(ptr5);
															if (miningDistribution.valueType == MiningValueType.Discretized)
															{
																MiningModelColumn valueColumn = miningDistribution.Attribute.ValueColumn;
																int index = (int)miningValue.m_index;
																MiningValue miningValue2 = valueColumn.Values.m_parent.GetItem(index) as MiningValue;
																object value = miningValue2.m_value;
																miningValue.m_discretizedMid = value;
																miningValue.m_discretizedMin = miningValue2.DiscretizedMin;
																miningValue.m_discretizedMax = miningValue2.DiscretizedMax;
															}
														}
														else if (global::_003CModule_003E.DMStateValue_002EIsMissing(ptr5))
														{
															miningValue.m_index = 0u;
														}
														miningDistribution.value = miningValue;
													}
													if (miningDistribution.name == null)
													{
														miningDistribution.name = new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_00CNPNBAHC_0040_003F_0024AA_0040));
													}
													m_parent.GetInnerList().Add(miningDistribution);
													num3++;
													num4 += 56;
													continue;
												}
												throw new AdomdException(num9, revertToErrorCount);
											}
											throw new AdomdException(num8, revertToErrorCount);
										}
										throw new AdomdException(num7, revertToErrorCount);
									}
									throw new AdomdException(num6, revertToErrorCount);
								}
								throw new AdomdException(num5, revertToErrorCount);
							}
							while (num3 < (uint)(*(int*)((ulong)(nint)ptr3 + 56uL)));
						}
						num2++;
						ptr3 = (__MIDL___MIDL_itf_dmalgo_0000_0000_0005*)((ulong)(nint)ptr3 + 72uL);
					}
					while (num2 < num);
				}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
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
